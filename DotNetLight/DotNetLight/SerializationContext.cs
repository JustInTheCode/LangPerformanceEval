using System.Text.Json.Serialization;

namespace DotNetLight
{
    [JsonSourceGenerationOptions(WriteIndented = false)]
    [JsonSerializable(typeof(ExecutionResult))]
    public partial class SourceGenerationContext : JsonSerializerContext
    {
    }
}