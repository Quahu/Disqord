using Disqord.Serialization.Json;
using Qommon;

namespace Disqord.Models;

public class CollapsibleItemJsonModel : JsonModel
{
    [JsonProperty("label")]
    public string Label = null!;

    [JsonProperty("description")]
    public Optional<string> Description;

    [JsonProperty("components")]
    public BaseComponentJsonModel[] Components = null!;

    [JsonProperty("expanded")]
    public Optional<bool> Expanded;
}
