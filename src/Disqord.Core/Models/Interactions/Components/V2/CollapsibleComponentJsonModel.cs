using Disqord.Serialization.Json;

namespace Disqord.Models;

public class CollapsibleComponentJsonModel : BaseComponentJsonModel
{
    [JsonProperty("items")]
    public CollapsibleItemJsonModel[] Items = null!;

    public CollapsibleComponentJsonModel()
    {
        Type = ComponentType.Collapsible;
    }
}
