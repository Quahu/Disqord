using Disqord.Serialization.Json;
using Qommon;

namespace Disqord.Models;

public class ColorPickerComponentJsonModel : BaseComponentJsonModel
{
    [JsonProperty("custom_id")]
    public string CustomId = null!;

    [JsonProperty("required")]
    public Optional<bool> Required;

    [JsonProperty("default")]
    public Optional<int> Default;

    public ColorPickerComponentJsonModel()
    {
        Type = ComponentType.ColorPicker;
    }
}
