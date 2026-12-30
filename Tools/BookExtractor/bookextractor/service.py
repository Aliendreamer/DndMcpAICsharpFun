"""HTTP service: one extraction job at a time, state in memory (the OCR cache makes a re-submit cheap)."""
from __future__ import annotations

import os
import threading
import time
import traceback
import uuid
from pathlib import Path

from fastapi import FastAPI, HTTPException, Query, Response
from pydantic import BaseModel

from .assemble import ALL_TYPES, extract_book
from .blocks import build_blocks
from .cosmere.reading import read_book
from .reader import JPEG_WIDTHS, BookReader
from .systems import Game


class JobRequest(BaseModel):
    pdfPath: str
    bookSlug: str
    game: str  # required: there is no default game and no fallback from one to the other
    types: list[str] | None = None
    kind: str = "entities"


class RenderRequest(BaseModel):
    pdfPaths: list[str]


class _Job:
    def __init__(self) -> None:
        self.status = "queued"
        self.pages_done = 0
        self.pages_total = 0
        self.error: str | None = None
        self.result: dict | None = None


def create_app(books_dir: Path | None = None, cache_dir: Path | None = None,
               threads: int | None = None, processes: int | None = None) -> FastAPI:
    books = Path(books_dir or os.environ.get("BOOKS_DIR", "/books")).resolve()
    cache = Path(cache_dir or os.environ.get("CACHE_DIR", "/cache"))
    n_threads = threads or int(os.environ.get("OCR_THREADS", "4"))
    n_procs = processes or int(os.environ.get("OCR_PROCESSES", "2"))
    n_render = int(os.environ.get("RENDER_PROCESSES", "0")) or max(1, (os.cpu_count() or 3) - 2)
    app = FastAPI(title="BookExtractor")
    jobs: dict[str, _Job] = {}
    lock = threading.Lock()

    def resolve_pdf(rel: str) -> Path:
        path = (books / rel).resolve()
        if not path.is_relative_to(books) or not path.is_file():
            raise HTTPException(400, "pdfPath must be an existing file under the books directory")
        return path

    def run(job: _Job, pdf: Path, slug: str, types: set[str], kind: str, game: Game) -> None:
        def progress(done: int, total: int) -> None:
            job.pages_done, job.pages_total = done, total

        try:
            job.status = "running"
            if game == Game.COSMERE:
                job.result = read_book(pdf, slug, progress)
                job.status = "done"
                return
            pages = BookReader(pdf, cache, threads=n_threads, processes=n_procs).read(progress)
            if kind == "blocks":
                job.result = {"items": build_blocks(pages, slug)}
            else:
                res = extract_book(pages, slug, types)
                job.result = {"entities": res.entities, "report": res.report}
            job.status = "done"
        except Exception as e:  # noqa: BLE001 - surfaced to the caller as the job error
            job.error = f"{type(e).__name__}: {e}"
            if game == Game.COSMERE:
                # The place, never the message: it can quote the book, and the app logs what it is told here.
                at = traceback.extract_tb(e.__traceback__)[-1]
                job.error = f"{type(e).__name__} at {Path(at.filename).name}:{at.lineno}"
            job.status = "failed"

    render: dict = {"running": False, "booksDone": 0, "booksTotal": 0, "currentBook": None, "rendered": 0,
                    "skipped": 0, "failed": 0, "errors": {}, "startedAt": None, "finishedAt": None}

    def add_counts(r: dict) -> None:
        # Called per finished chunk, so the status shows live page counts while a big book renders.
        for k in ("rendered", "skipped", "failed"):
            render[k] += r[k]

    def end_render() -> None:
        render.update(currentBook=None, finishedAt=time.time(), running=False)

    def run_render(queue: list[str]) -> None:
        """Renders `queue` in order; `render_pages` appends to it while this runs."""
        try:
            while True:
                with lock:  # an append and the end of the job cannot cross
                    if render["booksDone"] == len(queue):
                        end_render()
                        return
                    rel = render["currentBook"] = queue[render["booksDone"]]
                try:
                    pdf = resolve_pdf(rel)
                    res = BookReader(pdf, cache).render_all_jpegs(n_render, on_chunk=add_counts)
                    if res["error"]:
                        render["errors"][rel] = res["error"]
                except HTTPException as e:
                    render["errors"][rel] = str(e.detail)
                except Exception as e:  # noqa: BLE001 - reported per book, the job goes on
                    render["errors"][rel] = f"{type(e).__name__}: {e}"
                render["booksDone"] += 1
        except BaseException:
            with lock:
                end_render()
            raise

    render_queue: list[str] = []  # the books of the latest job, in order

    @app.post("/render-pages", status_code=202)
    def render_pages(req: RenderRequest) -> dict:
        nonlocal render_queue
        with lock:
            if render["running"]:  # one job: books it does not have yet join it
                render_queue += [p for p in dict.fromkeys(req.pdfPaths) if p not in render_queue]
                render["booksTotal"] = len(render_queue)
            else:
                render_queue = list(dict.fromkeys(req.pdfPaths))
                render.update(running=True, booksDone=0, booksTotal=len(render_queue), currentBook=None,
                              rendered=0, skipped=0, failed=0, errors={}, startedAt=time.time(), finishedAt=None)
                threading.Thread(target=run_render, args=(render_queue,), daemon=True).start()
            return dict(render)

    @app.get("/render-pages/status")
    def render_pages_status() -> dict:
        return dict(render)

    @app.get("/health")
    def health() -> dict:
        return {"status": "ok"}

    @app.post("/jobs", status_code=202)
    def submit(req: JobRequest) -> dict:
        if req.game not in list(Game):
            raise HTTPException(400, f"unknown game: {req.game}")
        game = Game(req.game)
        kinds = ("reading",) if game == Game.COSMERE else ("entities", "blocks")
        if req.kind not in kinds:
            raise HTTPException(400, f"unknown kind: {req.kind}")
        if game == Game.COSMERE and req.types is not None:
            raise HTTPException(400, "a Cosmere job takes no types")
        pdf = resolve_pdf(req.pdfPath)
        types = set(req.types) if req.types else set(ALL_TYPES)
        if types - set(ALL_TYPES):
            raise HTTPException(400, f"unknown types: {sorted(types - set(ALL_TYPES))}")
        with lock:
            if any(j.status in ("queued", "running") for j in jobs.values()):
                raise HTTPException(409, "a job is already running")
            job_id = uuid.uuid4().hex
            job = jobs[job_id] = _Job()
        threading.Thread(target=run, args=(job, pdf, req.bookSlug, types, req.kind, game), daemon=True).start()
        return {"jobId": job_id}

    def get_job(job_id: str) -> _Job:
        job = jobs.get(job_id)
        if job is None:
            raise HTTPException(404, "unknown job")
        return job

    @app.get("/jobs/{job_id}")
    def status(job_id: str) -> dict:
        j = get_job(job_id)
        body = {"status": j.status, "pagesDone": j.pages_done, "pagesTotal": j.pages_total}
        if j.error:
            body["error"] = j.error
        return body

    @app.get("/jobs/{job_id}/result")
    def result(job_id: str) -> dict:
        j = get_job(job_id)
        if j.status != "done" or j.result is None:
            raise HTTPException(404, "result not ready")
        return j.result

    @app.get("/page-image")
    def page_image(pdfPath: str = Query(...), page: int = Query(..., ge=1),
                   size: str | None = Query(None)) -> Response:
        if size is not None and size not in JPEG_WIDTHS:
            raise HTTPException(400, f"size must be one of {sorted(JPEG_WIDTHS)}")
        pdf = resolve_pdf(pdfPath)
        try:
            if size is None:
                return Response(content=BookReader(pdf, cache).render_png(page), media_type="image/png")
            return Response(content=BookReader(pdf, cache).render_jpeg(page, size), media_type="image/jpeg")
        except (IndexError, ValueError):
            raise HTTPException(400, "page out of range") from None

    @app.get("/page-count")
    def page_count(pdfPath: str = Query(...)) -> dict:
        return {"pages": BookReader(resolve_pdf(pdfPath), cache).page_count()}

    return app


# Run with: uvicorn --factory bookextractor.service:create_app --host 0.0.0.0 --port 8000
