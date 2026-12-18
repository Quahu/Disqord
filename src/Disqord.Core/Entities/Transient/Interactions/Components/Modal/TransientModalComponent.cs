using Disqord.Models;
using Qommon;

namespace Disqord;

public static class TransientModalComponent
{
    public static IModalComponent Create(ModalBaseComponentJsonModel model)
    {
        return model.Type switch
        {
            ComponentType.Row => new TransientModalRowComponent(Guard.IsOfType<ModalRowComponentJsonModel>(model)),
            ComponentType.StringSelection or (>= ComponentType.UserSelection and <= ComponentType.ChannelSelection) => new TransientModalSelectionComponent(Guard.IsOfType<ModalSelectionComponentJsonModel>(model)),
            ComponentType.TextInput => new TransientModalTextInputComponent(Guard.IsOfType<ModalTextInputComponentJsonModel>(model)),
            ComponentType.TextDisplay => new TransientModalTextDisplayComponent(Guard.IsOfType<ModalTextDisplayComponentJsonModel>(model)),
            ComponentType.Label => new TransientModalLabelComponent(Guard.IsOfType<ModalLabelComponentJsonModel>(model)),
            ComponentType.FileUpload => new TransientModalFileUploadComponent(Guard.IsOfType<ModalFileUploadComponentJsonModel>(model)),
            ComponentType.RadioGroup => new TransientModalRadioGroupComponent(Guard.IsOfType<ModalRadioGroupComponentJsonModel>(model)),
            ComponentType.CheckboxGroup => new TransientModalCheckboxGroupComponent(Guard.IsOfType<ModalCheckboxGroupComponentJsonModel>(model)),
            ComponentType.Checkbox => new TransientModalCheckboxComponent(Guard.IsOfType<ModalCheckboxComponentJsonModel>(model)),
            ComponentType.ColorPicker => new TransientModalColorPickerComponent(Guard.IsOfType<ModalColorPickerComponentJsonModel>(model)),
            _ => new TransientModalComponent<ModalBaseComponentJsonModel>(model),
        };
    }
}
