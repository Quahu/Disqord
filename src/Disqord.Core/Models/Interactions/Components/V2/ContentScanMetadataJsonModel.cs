using Disqord.Serialization.Json;

namespace Disqord.Models;

public class ContentScanMetadataJsonModel : JsonModel
{
    [JsonProperty("flags")]
    public ContentScanMetadataFlags Flags;
}
