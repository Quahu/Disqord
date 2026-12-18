using Disqord.Serialization.Json;
using Qommon;

namespace Disqord.Models;

public class OverflowMenuGroupJsonModel : JsonModel
{
    [JsonProperty("label")]
    public Optional<string> Label;

    [JsonProperty("components")]
    public MenuActionItemComponentJsonModel[] Components = null!;
}
