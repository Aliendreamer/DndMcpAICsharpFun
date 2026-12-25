# <a id="DndMcpAICsharpFun_CompanionUI_Live_CoinText"></a> Class CoinText

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What a number box of coins holds after something was typed in it.

```csharp
public static class CoinText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CoinText](DndMcpAICsharpFun.CompanionUI.Live.CoinText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_CoinText_Read_System_String_System_Int32_"></a> Read\(string?, int\)

A number is brought into range (a part of a coin is cut off); anything else keeps the old one.

```csharp
public static int Read(string? typed, int old)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`old` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

