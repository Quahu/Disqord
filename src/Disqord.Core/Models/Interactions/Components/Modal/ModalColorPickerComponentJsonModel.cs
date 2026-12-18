using Disqord.Serialization.Json;

namespace Disqord.Models;

public class ModalColorPickerComponentJsonModel : ModalBaseComponentJsonModel
{
    [JsonProperty("custom_id")]
    public string CustomId = null!;

    [JsonProperty("value")]
    public int? Value;

    public ModalColorPickerComponentJsonModel()
    {
        Type = ComponentType.ColorPicker;
    }
}
