# <a id="DndMcpAICsharpFun_Features_Library"></a> Namespace DndMcpAICsharpFun.Features.Library

### Classes

 [BookChapter](DndMcpAICsharpFun.Features.Library.BookChapter.md)

 [BookEntry](DndMcpAICsharpFun.Features.Library.BookEntry.md)

 [BookEntryText](DndMcpAICsharpFun.Features.Library.BookEntryText.md)

Text shown for a book entry in the reader's search results.

 [BookLibrary](DndMcpAICsharpFun.Features.Library.BookLibrary.md)

 [BookSpread](DndMcpAICsharpFun.Features.Library.BookSpread.md)

Page arithmetic for the reader: which PDF pages share a screen and where a turn lands.
Page 1 (the cover) is alone; otherwise the left page is the one whose printed number
(<code>pdfPage - offset</code>) is even, as in a printed book.

 [LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)

 [LibraryExtensions](DndMcpAICsharpFun.Features.Library.LibraryExtensions.md)

 [LibraryListInvalidator](DndMcpAICsharpFun.Features.Library.LibraryListInvalidator.md)

Drops the Library page's cached book list so a registered, deleted or re-ingested book shows at once.
It also clears the list whenever a book job ends (a record changed).

 [LibraryListInvalidatorStarter](DndMcpAICsharpFun.Features.Library.LibraryListInvalidatorStarter.md)

Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.

 [ReaderStart](DndMcpAICsharpFun.Features.Library.ReaderStart.md)

Picks the PDF page the reader opens on.

 [ReadingPositionRepository](DndMcpAICsharpFun.Features.Library.ReadingPositionRepository.md)

 [ReadingPositionSaver](DndMcpAICsharpFun.Features.Library.ReadingPositionSaver.md)

Writes one reader's positions one at a time, in the order asked, so a slow save of an older page cannot
land after a newer one. Each open reader owns its own instance. A write that fails or times out does not hold up
the next one, and its exception reaches only its own caller. While <code class="paramref">isReadOnly</code> says the session is
look-only (an admin viewing), nothing is written.

### Interfaces

 [IBookLibrary](DndMcpAICsharpFun.Features.Library.IBookLibrary.md)

 [IReadingPositionRepository](DndMcpAICsharpFun.Features.Library.IReadingPositionRepository.md)

### Enums

 [LibraryGroup](DndMcpAICsharpFun.Features.Library.LibraryGroup.md)

