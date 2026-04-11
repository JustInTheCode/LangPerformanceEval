using System.Text.Json.Serialization;
using DotNetWorkload;

[JsonSourceGenerationOptions(WriteIndented = false)]
[JsonSerializable(typeof(PersonObject))]
[JsonSerializable(typeof(PersonStruct))]
[JsonSerializable(typeof(ExecutionResult))]
public partial class SourceGenerationContext : JsonSerializerContext { }