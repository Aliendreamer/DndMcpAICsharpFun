# <a id="DndMcpAICsharpFun_Features_Admin_Books"></a> Namespace DndMcpAICsharpFun.Features.Admin.Books

### Classes

 [BookActionMap](DndMcpAICsharpFun.Features.Admin.Books.BookActionMap.md)

 [BookActionResult](DndMcpAICsharpFun.Features.Admin.Books.BookActionResult.md)

The outcome of an admin action as the UI shows it: a flag and a one-line message.

 [BookAdminService](DndMcpAICsharpFun.Features.Admin.Books.BookAdminService.md)

The Books tab's actions, calling the same services as the <code>/admin/books</code> routes. Every action holds a job in
`BookJobTracker`: inline actions end it themselves, queued ones are ended by their queue worker (and by
this service when the enqueue is refused or throws).

 [BookJobProgressReporter](DndMcpAICsharpFun.Features.Admin.Books.BookJobProgressReporter.md)

Forwards a job's progress to `BookJobTracker` synchronously (not <code>Progress&lt;T&gt;</code>, which posts).

 [BookJobState](DndMcpAICsharpFun.Features.Admin.Books.BookJobState.md)

Immutable view of one running book job. <code>Total</code> is 0 while unknown.

 [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

Live per-book job state (singleton, thread-safe: called from background workers and Blazor circuits) plus
persistence of each book's last outcome. Complete/Fail always persist, even when no job is held here
(a queue job started by an HTTP route); they also clear the running state if there is one.

 [BookListCache](DndMcpAICsharpFun.Features.Admin.Books.BookListCache.md)

The Books tab's pages of records, cached for a minute per search/edition/page. Everything cached here is
dropped when a book job ends (its outcome changed a record) or `Invalidate` is called (a book was
registered). Live job state is not cached here.

 [BookMaintenanceOperations](DndMcpAICsharpFun.Features.Admin.Books.BookMaintenanceOperations.md)

The per-book canonical-file operations behind both the <code>/admin/books</code> routes and the Books tab, so the slug and
path build, the lock ordering and the work itself live in one place.

 [BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)

One line of the Books tab: the book, its counts, its live job and its last outcome.

 [BookRowPage](DndMcpAICsharpFun.Features.Admin.Books.BookRowPage.md)

One page of the Books tab: its rows, the total matching the filters, and the 1-based page shown.

 [CanonicalOutcome<T\>](DndMcpAICsharpFun.Features.Admin.Books.CanonicalOutcome\-1.md)

The canonical file of a book and the outcome of an operation on it; <code>Value</code> is null when the file is missing.

 [RenderAllOutcome](DndMcpAICsharpFun.Features.Admin.Books.RenderAllOutcome.md)

How the last app-wide "render all pages" job ended.

 [RenderAllState](DndMcpAICsharpFun.Features.Admin.Books.RenderAllState.md)

Immutable view of the app-wide "render all pages" job. <code>CurrentBook</code> is null until the first book starts.

### Structs

 [ProjectionCounts](DndMcpAICsharpFun.Features.Admin.Books.ProjectionCounts.md)

Counts from projecting a book's canonical file into the structured rule tables.

