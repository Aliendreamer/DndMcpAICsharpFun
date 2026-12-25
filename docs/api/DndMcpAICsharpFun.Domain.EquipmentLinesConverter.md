# <a id="DndMcpAICsharpFun_Domain_EquipmentLinesConverter"></a> Class EquipmentLinesConverter

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads equipment saved as plain names (equal names become one line) or as lines, and writes a line that says no
more than its name as that name. A broken value inside a line is mended or the line dropped, never thrown on: a sheet
that throws is unreadable.

```csharp
public sealed class EquipmentLinesConverter : JsonConverter<List<EquipmentLine>>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[JsonConverter](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter) ← 
[JsonConverter<List<EquipmentLine\>\>](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1) ← 
[EquipmentLinesConverter](DndMcpAICsharpFun.Domain.EquipmentLinesConverter.md)

#### Inherited Members

[JsonConverter<List<EquipmentLine\>\>.CanConvert\(Type\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.canconvert), 
[JsonConverter<List<EquipmentLine\>\>.Read\(ref Utf8JsonReader, Type, JsonSerializerOptions\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.read), 
[JsonConverter<List<EquipmentLine\>\>.ReadAsPropertyName\(ref Utf8JsonReader, Type, JsonSerializerOptions\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.readaspropertyname), 
[JsonConverter<List<EquipmentLine\>\>.Write\(Utf8JsonWriter, List<EquipmentLine\>, JsonSerializerOptions\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.write), 
[JsonConverter<List<EquipmentLine\>\>.WriteAsPropertyName\(Utf8JsonWriter, List<EquipmentLine\>, JsonSerializerOptions\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.writeaspropertyname), 
[JsonConverter<List<EquipmentLine\>\>.HandleNull](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.handlenull), 
[JsonConverter<List<EquipmentLine\>\>.Type](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter\-1.type), 
[JsonConverter.CanConvert\(Type\)](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter.canconvert), 
[JsonConverter.Type](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter.type), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_EquipmentLinesConverter_HandleNull"></a> HandleNull

Gets a value that indicates whether <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a> should be passed to the converter on serialization, and whether `Null` should be passed on deserialization.

```csharp
public override bool HandleNull { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Domain_EquipmentLinesConverter_Read_System_Text_Json_Utf8JsonReader__System_Type_System_Text_Json_JsonSerializerOptions_"></a> Read\(ref Utf8JsonReader, Type, JsonSerializerOptions\)

Reads and converts the JSON to type `EquipmentLine}`.

```csharp
public override List<EquipmentLine> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
```

#### Parameters

`reader` [Utf8JsonReader](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonreader)

The reader.

`typeToConvert` [Type](https://learn.microsoft.com/dotnet/api/system.type)

The type to convert.

`options` [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)

An object that specifies serialization options to use.

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

The converted value.

### <a id="DndMcpAICsharpFun_Domain_EquipmentLinesConverter_Write_System_Text_Json_Utf8JsonWriter_System_Collections_Generic_List_DndMcpAICsharpFun_Domain_EquipmentLine__System_Text_Json_JsonSerializerOptions_"></a> Write\(Utf8JsonWriter, List<EquipmentLine\>, JsonSerializerOptions\)

Writes a specified value as JSON.

```csharp
public override void Write(Utf8JsonWriter writer, List<EquipmentLine> value, JsonSerializerOptions options)
```

#### Parameters

`writer` [Utf8JsonWriter](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonwriter)

The writer to write to.

`value` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

The value to convert to JSON.

`options` [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)

An object that specifies serialization options to use.

