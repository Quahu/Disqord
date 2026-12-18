using Disqord.Serialization.Json;
using Qommon;

namespace Disqord.Models;

public class MenuActionItemComponentJsonModel : BaseComponentJsonModel
{
    [JsonProperty("custom_id")]
    public Optional<string> CustomId;

    [JsonProperty("label")]
    public string Label = null!;

    [JsonProperty("style")]
    public Optional<MenuActionItemComponentStyle> Style;

    [JsonProperty("description")]
    public Optional<string> Description;

    [JsonProperty("url")]
    public Optional<string> Url;

    [JsonProperty("emoji")]
    public Optional<EmojiJsonModel> Emoji;

    [JsonProperty("disabled")]
    public Optional<bool> Disabled;

    public MenuActionItemComponentJsonModel()
    {
        Type = ComponentType.MenuActionItem;
    }
}
