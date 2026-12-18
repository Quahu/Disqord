using Disqord.Models;

namespace Disqord;

public class TransientModalColorPickerComponent(ModalColorPickerComponentJsonModel model)
    : TransientModalComponent<ModalColorPickerComponentJsonModel>(model), IModalColorPickerComponent
{
    public string CustomId => Model.CustomId;

    public Color? Value => Model.Value;
}
