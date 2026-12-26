# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore in a layer keyed only on the project + central build files, so a source-only change does
# not invalidate the (slow) restore cache (COR-11). The BuildKit cache mount persists the NuGet
# package cache across builds, so a flaky-network restore resumes instead of starting over.
COPY DndMcpAICsharpFun.csproj .
COPY Directory.Build.props Directory.Build.targets Directory.Packages.props ./
COPY Build/ Build/
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore DndMcpAICsharpFun.csproj -r linux-x64

COPY . .
# NOT --no-restore: the csproj-only restore above evaluates the project before wwwroot/
# and the Razor components exist, leaving obj/ static-web-asset caches that describe an empty
# project. `publish --no-restore` would trust those and silently drop the FRAMEWORK static web
# assets (notably _framework/blazor.web.js — Blazor interactivity dies with a 404). Letting
# publish re-restore regenerates the manifest with all files present; it's cache-mount-fast so
# the earlier restore layer still pays off (warm NuGet cache, no re-download).
# One platform only: without it the image carries the native libraries of every platform (about 800 MB).
# The schema files are committed; generating them here would restore the project again without the platform.
# The commit for the version line: the build context has no .git. Declared here so that a new commit
# does not spoil the restore cache above.
ARG GIT_REV=
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish DndMcpAICsharpFun.csproj -c Release -r linux-x64 --no-self-contained \
        -p:SkipCanonicalSchemaGen=true ${GIT_REV:+-p:SourceRevisionId=$GIT_REV} -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app

# curl is used by the container HEALTHCHECK below.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Run unprivileged (COR-12): the aspnet image ships a non-root 'app' user. Give it ownership of the
# writable paths so ingestion and model caches can be written. The copy sets the owner itself: a chown
# afterwards would store every file a second time.
RUN mkdir -p /books /data /dp-keys && chown app:app /app /books /data /dp-keys

COPY --from=build --chown=app:app /app/publish .
USER app

EXPOSE 5101

# Probe the app's readiness endpoint rather than a bare TCP connect (COR-12).
HEALTHCHECK --interval=15s --timeout=5s --start-period=30s --retries=5 \
    CMD curl -fsS http://localhost:5101/ready || exit 1

ENTRYPOINT ["dotnet", "DndMcpAICsharpFun.dll"]
