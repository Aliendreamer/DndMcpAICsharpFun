import subprocess
import sys
import threading
import time
from pathlib import Path

import pymupdf
import pytest
from fastapi.testclient import TestClient

from bookextractor import service
from bookextractor.model import load_ocr_page

FIX = Path(__file__).parent / "fixtures" / "ocr" / "mm"


class FakeReader:
    gate = None

    def __init__(self, pdf, cache, threads=4, processes=2, **_):
        self.pdf, self.cache = pdf, cache

    def read(self, progress=None):
        if FakeReader.gate:
            FakeReader.gate.wait(5)
        pages = [load_ocr_page(FIX / "167.json", 167)] if (FIX / "167.json").exists() else []
        if progress:
            progress(len(pages), len(pages))
        return pages

    def render_png(self, page):
        return BookReaderReal(self.pdf, self.cache).render_png(page)

    def render_jpeg(self, page, size):
        return BookReaderReal(self.pdf, self.cache).render_jpeg(page, size)

    def page_count(self):
        return BookReaderReal(self.pdf, self.cache).page_count()


BookReaderReal = service.BookReader


@pytest.fixture
def client(tmp_path, monkeypatch):
    books = tmp_path / "books"
    books.mkdir()
    doc = pymupdf.open()
    doc.new_page(width=200, height=200)
    doc.save(books / "a.pdf")
    monkeypatch.setattr(service, "BookReader", FakeReader)
    FakeReader.gate = None
    return TestClient(service.create_app(books, tmp_path / "cache"))


def wait_done(c, job_id):
    for _ in range(100):
        s = c.get(f"/jobs/{job_id}").json()
        if s["status"] in ("done", "failed"):
            return s
        time.sleep(0.05)
    raise AssertionError("job did not finish")


def test_health(client):
    assert client.get("/health").status_code == 200


def test_job_lifecycle(client):
    r = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd", "types": ["Monster"]})
    assert r.status_code == 202
    job = r.json()["jobId"]
    s = wait_done(client, job)
    assert s["status"] == "done" and s["pagesDone"] == s["pagesTotal"]
    body = client.get(f"/jobs/{job}/result").json()
    assert set(body) == {"entities", "report"}
    assert any(e["id"] == "mm14.monster.goblin" for e in body["entities"])


def test_result_404_until_done(client):
    FakeReader.gate = threading.Event()
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"}).json()["jobId"]
    assert client.get(f"/jobs/{job}/result").status_code == 404
    FakeReader.gate.set()
    wait_done(client, job)
    assert client.get("/jobs/nope").status_code == 404


def test_path_traversal_rejected(client):
    for p in ("../etc/passwd", "/etc/passwd", "missing.pdf"):
        assert client.post("/jobs", json={"pdfPath": p, "bookSlug": "x", "game": "dnd"}).status_code == 400
    assert client.get("/page-image", params={"pdfPath": "../etc/passwd", "page": 1}).status_code == 400


def test_second_job_conflict(client):
    import threading
    FakeReader.gate = threading.Event()
    first = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"})
    assert first.status_code == 202
    assert client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"}).status_code == 409
    FakeReader.gate.set()
    wait_done(client, first.json()["jobId"])
    assert client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"}).status_code == 202


def test_failed_job_reports_error(client, monkeypatch):
    def boom(self, progress=None):
        raise RuntimeError("bad pdf")
    monkeypatch.setattr(FakeReader, "read", boom)
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "x", "game": "dnd"}).json()["jobId"]
    s = wait_done(client, job)
    assert s["status"] == "failed" and "bad pdf" in s["error"]


def test_failed_cosmere_job_names_the_place_and_not_the_book_text(client, monkeypatch):
    def boom(pdf, slug, progress=None):
        raise ValueError("words of the book")
    monkeypatch.setattr(service, "read_book", boom)
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "x", "game": "cosmere", "kind": "reading"}).json()["jobId"]
    s = wait_done(client, job)
    assert s["status"] == "failed" and "words of the book" not in s["error"]
    assert s["error"].startswith("ValueError at test_service.py:")


def test_page_image_png(client):
    r = client.get("/page-image", params={"pdfPath": "a.pdf", "page": 1})
    assert r.status_code == 200 and r.headers["content-type"] == "image/png"
    assert r.content[:4] == b"\x89PNG"
    assert client.get("/page-image", params={"pdfPath": "a.pdf", "page": 9}).status_code == 400


def test_page_image_jpeg_sizes(client):
    for size, width in (("page", 1400), ("cover", 320)):
        r = client.get("/page-image", params={"pdfPath": "a.pdf", "page": 1, "size": size})
        assert r.status_code == 200 and r.headers["content-type"] == "image/jpeg"
        assert pymupdf.Pixmap(r.content).width == width


def test_page_image_unknown_size(client):
    r = client.get("/page-image", params={"pdfPath": "a.pdf", "page": 1, "size": "huge"})
    assert r.status_code == 400


def test_page_image_jpeg_out_of_range(client, tmp_path):
    r = client.get("/page-image", params={"pdfPath": "a.pdf", "page": 9999, "size": "page"})
    assert r.status_code == 400
    assert not list((tmp_path / "cache").rglob("*.jpg"))


def test_page_image_jpeg_cached(client, tmp_path):
    params = {"pdfPath": "a.pdf", "page": 1, "size": "page"}
    first = client.get("/page-image", params=params)
    files = list((tmp_path / "cache").rglob("jpg/001-page.jpg"))
    assert len(files) == 1
    assert client.get("/page-image", params=params).content == first.content


def test_page_count(client):
    r = client.get("/page-count", params={"pdfPath": "a.pdf"})
    assert r.status_code == 200 and r.json() == {"pages": 1}
    assert client.get("/page-count", params={"pdfPath": "../etc/passwd"}).status_code == 400


def test_service_never_imports_score():
    out = subprocess.run([sys.executable, "-c",
                          "import sys, bookextractor.service; print('bookextractor.score' in sys.modules)"],
                         capture_output=True, text=True, check=True)
    assert out.stdout.strip() == "False"


def test_default_types_include_character_types():
    for t in ("Class", "Subclass", "Race", "Subrace", "Feat", "Background"):
        assert t in service.ALL_TYPES


def test_default_types_include_equipment_and_hazard_types():
    for t in ("Weapon", "Armor", "Item", "VehicleMount", "Object", "Trap", "DiseasePoison", "Condition"):
        assert t in service.ALL_TYPES


# --- /render-pages -----------------------------------------------------------------------------------

def _render_client(tmp_path, monkeypatch, pages=3):
    books = tmp_path / "rbooks"
    books.mkdir()
    doc = pymupdf.open()
    for _ in range(pages):
        doc.new_page(width=200, height=300)
    doc.save(books / "r.pdf")
    monkeypatch.setenv("RENDER_PROCESSES", "2")
    return TestClient(service.create_app(books, tmp_path / "rcache")), tmp_path / "rcache"


def _wait_render(c):
    for _ in range(400):
        s = c.get("/render-pages/status").json()
        if not s["running"]:
            return s
        time.sleep(0.05)
    raise AssertionError("render job did not finish")


def test_render_pages_renders_missing_then_skips(tmp_path, monkeypatch):
    c, cache = _render_client(tmp_path, monkeypatch)
    assert c.post("/render-pages", json={"pdfPaths": ["r.pdf", "missing.pdf"]}).status_code == 202
    s = _wait_render(c)
    assert s["booksDone"] == 2 and s["booksTotal"] == 2
    assert s["rendered"] == 4 and s["failed"] == 0  # 3 pages + the cover
    assert "missing.pdf" in s["errors"] and "r.pdf" not in s["errors"]
    assert len(list(cache.rglob("*-page.jpg"))) == 3 and len(list(cache.rglob("001-cover.jpg"))) == 1
    c.post("/render-pages", json={"pdfPaths": ["r.pdf"]})
    s = _wait_render(c)
    assert s["rendered"] == 0 and s["skipped"] == 4 and s["finishedAt"] is not None


def test_render_pages_start_while_running_queues_only_new_books_on_the_same_job(tmp_path, monkeypatch):
    import shutil
    import threading
    c, _ = _render_client(tmp_path, monkeypatch)
    shutil.copy(tmp_path / "rbooks" / "r.pdf", tmp_path / "rbooks" / "s.pdf")
    gate = threading.Event()
    drawn = []

    class Slow:
        def __init__(self, pdf, *a, **k):
            self.pdf = pdf

        def render_all_jpegs(self, processes, on_chunk=None):
            gate.wait(5)
            drawn.append(self.pdf.name)
            r = {"rendered": 1, "skipped": 0, "failed": 0, "error": None}
            if on_chunk:
                on_chunk(r)
            return r

    monkeypatch.setattr(service, "BookReader", Slow)
    first = c.post("/render-pages", json={"pdfPaths": ["r.pdf"]}).json()
    second = c.post("/render-pages", json={"pdfPaths": ["r.pdf", "s.pdf"]}).json()
    again = c.post("/render-pages", json={"pdfPaths": ["s.pdf", "r.pdf"]}).json()
    assert second["running"] and second["startedAt"] == first["startedAt"]
    assert second["booksTotal"] == again["booksTotal"] == 2
    gate.set()
    s = _wait_render(c)
    assert drawn == ["r.pdf", "s.pdf"] and s["booksDone"] == 2 and s["rendered"] == 2


def test_blocks_job_returns_items(client, monkeypatch):
    items = [{"type": "section_header", "text": "Goblin", "page": 3, "level": 1},
             {"type": "text", "text": "Small humanoid.", "page": 3, "level": None}]
    monkeypatch.setattr(service, "build_blocks", lambda pages, slug: items)
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd", "kind": "blocks"}).json()["jobId"]
    assert wait_done(client, job)["status"] == "done"
    body = client.get(f"/jobs/{job}/result").json()
    assert body == {"items": items}
    assert all(set(i) == {"type", "text", "page", "level"} for i in body["items"])


def test_default_kind_is_entities(client):
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"}).json()["jobId"]
    wait_done(client, job)
    assert set(client.get(f"/jobs/{job}/result").json()) == {"entities", "report"}


def test_unknown_kind_400(client):
    r = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd", "kind": "chunks"})
    assert r.status_code == 400 and r.json()["detail"] == "unknown kind: chunks"


def test_blocks_job_respects_busy_guard(client):
    FakeReader.gate = threading.Event()
    try:
        first = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd"})
        assert first.status_code == 202
        r = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd", "kind": "blocks"})
        assert r.status_code == 409
    finally:
        FakeReader.gate.set()
        FakeReader.gate = None
    wait_done(client, first.json()["jobId"])


def test_blocks_job_reports_pages(client, monkeypatch):
    class Counting(FakeReader):
        def read(self, progress=None):
            progress(3, 5)
            return []

    monkeypatch.setattr(service, "BookReader", Counting)
    job = client.post("/jobs", json={"pdfPath": "a.pdf", "bookSlug": "mm14", "game": "dnd", "kind": "blocks"}).json()["jobId"]
    s = wait_done(client, job)
    assert (s["pagesDone"], s["pagesTotal"]) == (3, 5)


# --- the game of a job -------------------------------------------------------------------------------

def test_the_job_names_its_game_and_each_game_has_its_own_kinds(client):
    base = {"pdfPath": "a.pdf", "bookSlug": "some-book"}
    assert client.post("/jobs", json=base).status_code == 422
    for body in ({"game": "chess"}, {"game": "cosmere", "kind": "entities"}, {"game": "cosmere", "kind": "blocks"},
                 {"game": "cosmere", "kind": "reading", "types": ["Monster"]}, {"game": "dnd", "kind": "reading"}):
        assert client.post("/jobs", json=base | body).status_code == 400, body
    job = client.post("/jobs", json=base | {"game": "cosmere", "kind": "reading"}).json()["jobId"]
    assert wait_done(client, job)["status"] == "done"
    body = client.get(f"/jobs/{job}/result").json()
    assert (body["game"], body["book"], body["blocks"], body["report"]["pages"]) == ("cosmere", "some-book", [], 1)
