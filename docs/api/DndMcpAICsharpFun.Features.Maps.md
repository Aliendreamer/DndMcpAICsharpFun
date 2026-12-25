# <a id="DndMcpAICsharpFun_Features_Maps"></a> Namespace DndMcpAICsharpFun.Features.Maps

### Namespaces

 [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)

### Classes

 [CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)

A map as a campaign has it: the link and what it shows of the library map.

 [LibraryMapView](DndMcpAICsharpFun.Features.Maps.LibraryMapView.md)

 [LibraryPage](DndMcpAICsharpFun.Features.Maps.LibraryPage.md)

One page of a library, newest first; <code class="paramref">HasOlder</code> says another page follows.

 [MapEndpoints](DndMcpAICsharpFun.Features.Maps.MapEndpoints.md)

The signed-in routes behind every map picture: a map in the caller's own library, and a map a campaign has.

 [MapImageCleanupWorker](DndMcpAICsharpFun.Features.Maps.MapImageCleanupWorker.md)

Daily job: removes stored pictures older than seven days that no map names, such as those of a deleted map. When
the store or the rows cannot be read, it removes nothing.

 [MapImages](DndMcpAICsharpFun.Features.Maps.MapImages.md)

Turns an uploaded file into a `MapPicture`. Only the pixels survive: no metadata, no other content.

 [MapLibraryRepository](DndMcpAICsharpFun.Features.Maps.MapLibraryRepository.md)

The rows of a user's own maps. Row-level security lets others read a map that a campaign shows them, so every query
here also asks for the owner. A rename or a deletion is told to every campaign that uses the map.

 [MapOptions](DndMcpAICsharpFun.Features.Maps.MapOptions.md)

Everything maps need from appsettings: where their pictures are kept (empty: maps are not available) and the image
server that draws them (empty: the page offers uploading only).

 [MapPage](DndMcpAICsharpFun.Features.Maps.MapPage.md)

One page of a campaign's maps, newest link first; <code class="paramref">HasOlder</code> says another page follows.

 [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

An accepted picture, written again as WebP: the full size and the thumbnail.

 [MapRefused](DndMcpAICsharpFun.Features.Maps.MapRefused.md)

The map was not added; a null <code class="paramref">Reason</code> means the user may not add one there.

 [MapRepository](DndMcpAICsharpFun.Features.Maps.MapRepository.md)

The library maps linked to a campaign; every <code>mapId</code> is the library map's id. Row-level security decides who
reads and writes (a hidden map only reaches the Owner and Co-DMs); a refusal returns false/null and announces nothing.

 [MapService](DndMcpAICsharpFun.Features.Maps.MapService.md)

 [MapStoreUnavailableException](DndMcpAICsharpFun.Features.Maps.MapStoreUnavailableException.md)

The picture store is not set up, cannot be reached or refused the request.

 [MapUse](DndMcpAICsharpFun.Features.Maps.MapUse.md)

A campaign that uses a library map.

 [NewMap](DndMcpAICsharpFun.Features.Maps.NewMap.md)

A map about to be added; its pictures are already in the store under <code class="paramref">ImageKey</code>.

 [PictureRefused](DndMcpAICsharpFun.Features.Maps.PictureRefused.md)

 [S3MapImageStore](DndMcpAICsharpFun.Features.Maps.S3MapImageStore.md)

Map pictures in an S3-compatible store (SeaweedFS), as <code>{userId}/{imageKey}/full.webp</code> and <code>thumb.webp</code>.

 [StoredMapImage](DndMcpAICsharpFun.Features.Maps.StoredMapImage.md)

### Structs

 [AddMapResult](DndMcpAICsharpFun.Features.Maps.AddMapResult.md)

 [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

The two stored pictures of one map, under its owner's id.

 [PictureResult](DndMcpAICsharpFun.Features.Maps.PictureResult.md)

### Interfaces

 [IMapImageStore](DndMcpAICsharpFun.Features.Maps.IMapImageStore.md)

Keeps map pictures. Every call but `IsConfigured` can throw `MapStoreUnavailableException`.

 [IMapService](DndMcpAICsharpFun.Features.Maps.IMapService.md)

What the pages do to a user's library beyond the rows: everything that also touches the picture store.

### Enums

 [LinkMapResult](DndMcpAICsharpFun.Features.Maps.LinkMapResult.md)

 [MapImageSize](DndMcpAICsharpFun.Features.Maps.MapImageSize.md)

