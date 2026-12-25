# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer"></a> Class FightSerializer

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Writes the journal's events and snapshots as JSON. Bound only to the persisted types (`FightStarted`,
`FightChanged`, `FightState`), enums by name. The manifest carries a version; one this code
does not know throws, and the fight actor then falls back to the rows.

```csharp
public sealed class FightSerializer : SerializerWithStringManifest
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
Serializer ← 
SerializerWithStringManifest ← 
[FightSerializer](DndMcpAICsharpFun.Features.Combat.Live.FightSerializer.md)

#### Inherited Members

SerializerWithStringManifest.FromBinary\(byte\[\], Type\), 
SerializerWithStringManifest.FromBinary\(byte\[\], string\), 
SerializerWithStringManifest.Manifest\(object\), 
SerializerWithStringManifest.IncludeManifest, 
Serializer.ToBinary\(object\), 
Serializer.ToBinaryWithAddress\(Address, object\), 
Serializer.FromBinary\(byte\[\], Type\), 
Serializer.FromBinary<T\>\(byte\[\]\), 
Serializer.Identifier, 
Serializer.IncludeManifest, 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer__ctor_Akka_Actor_ExtendedActorSystem_"></a> FightSerializer\(ExtendedActorSystem\)

Writes the journal's events and snapshots as JSON. Bound only to the persisted types (`FightStarted`,
`FightChanged`, `FightState`), enums by name. The manifest carries a version; one this code
does not know throws, and the fight actor then falls back to the rows.

```csharp
public FightSerializer(ExtendedActorSystem system)
```

#### Parameters

`system` ExtendedActorSystem

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_ChangedManifest"></a> ChangedManifest

```csharp
public const string ChangedManifest = "fight.changed.v1"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_SerializerId"></a> SerializerId

```csharp
public const int SerializerId = 7101
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_SerializerName"></a> SerializerName

```csharp
public const string SerializerName = "dnd-fight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_StartedManifest"></a> StartedManifest

```csharp
public const string StartedManifest = "fight.started.v1"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_StateManifest"></a> StateManifest

```csharp
public const string StateManifest = "fight.state.v1"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_BoundTypes"></a> BoundTypes

The types this serializer is bound to.

```csharp
public static IReadOnlyList<Type> BoundTypes { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Type](https://learn.microsoft.com/dotnet/api/system.type)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_Identifier"></a> Identifier

Completely unique value to identify this implementation of Serializer, used to optimize network traffic
Values from 0 to 16 is reserved for Akka internal usage

```csharp
public override int Identifier { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_FromBinary_System_Byte___System_String_"></a> FromBinary\(byte\[\], string\)

Deserializes a byte array into an object using an optional <code class="paramref">manifest</code> (type hint).

It's recommended to throw `SerializationException` in `FromBinary`
if the manifest is unknown.This makes it possible to introduce new message
types and send them to nodes that don't know about them. This is typically
needed when performing rolling upgrades, i.e.running a cluster with mixed
versions for while. `SerializationException` is treated as a transient
problem in the TCP based remoting layer.The problem will be logged
and message is dropped.Other exceptions will tear down the TCP connection
because it can be an indication of corrupt bytes from the underlying transport.

```csharp
public override object FromBinary(byte[] bytes, string manifest)
```

#### Parameters

`bytes` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

The array containing the serialized object

`manifest` [string](https://learn.microsoft.com/dotnet/api/system.string)

The type hint used to deserialize the object contained in the array.

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

The object contained in the array

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_Manifest_System_Object_"></a> Manifest\(object\)

Returns the manifest (type hint) that will be provided in the `FromBinary` method.

<div class="NOTE"><h5>note</h5><p>
This method returns `Empty` if a manifest is not needed.
</p></div>

```csharp
public override string Manifest(object o)
```

#### Parameters

`o` [object](https://learn.microsoft.com/dotnet/api/system.object)

The object for which the manifest is needed.

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The manifest needed for the deserialization of the specified <code class="paramref">o</code>.

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSerializer_ToBinary_System_Object_"></a> ToBinary\(object\)

Serializes the given object into a byte array

```csharp
public override byte[] ToBinary(object obj)
```

#### Parameters

`obj` [object](https://learn.microsoft.com/dotnet/api/system.object)

The object to serialize

#### Returns

 [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

A byte array containing the serialized object

