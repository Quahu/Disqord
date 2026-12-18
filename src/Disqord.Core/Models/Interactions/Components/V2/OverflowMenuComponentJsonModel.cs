using Disqord.Serialization.Json;

namespace Disqord.Models;

public class OverflowMenuComponentJsonModel : BaseComponentJsonModel
{
    [JsonProperty("groups")]
    public OverflowMenuGroupJsonModel[] Groups = null!;

    public OverflowMenuComponentJsonModel()
    {
        Type = ComponentType.OverflowMenu;
    }
}
