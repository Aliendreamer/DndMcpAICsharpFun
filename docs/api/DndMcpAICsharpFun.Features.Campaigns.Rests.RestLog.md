# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog"></a> Class RestLog

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

Reading, writing and the words of a rest's log entry.

```csharp
public static class RestLog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestLog](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog_Detail_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero__"></a> Detail\(IReadOnlyList<RestLogHero\>\)

"Alda +9 HP, 2 warlock slots · Bren".

```csharp
public static string Detail(IReadOnlyList<RestLogHero> heroes)
```

#### Parameters

`heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RestLogHero](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogHero.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog_Read_System_String_"></a> Read\(string\)

Throws on JSON that is no payload, as the other log payloads do.

```csharp
public static RestLogPayload? Read(string json)
```

#### Parameters

`json` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [RestLogPayload](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogPayload.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog_Title_DndMcpAICsharpFun_Features_Campaigns_Rests_RestKind_"></a> Title\(RestKind\)

```csharp
public static string Title(RestKind kind)
```

#### Parameters

`kind` [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog_Write_DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogPayload_"></a> Write\(RestLogPayload\)

```csharp
public static string Write(RestLogPayload payload)
```

#### Parameters

`payload` [RestLogPayload](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogPayload.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLog_Write_DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_"></a> Write\(RestLine\)

```csharp
public static string Write(RestLine line)
```

#### Parameters

`line` [RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

