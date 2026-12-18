namespace Disqord;

public static class LocalColorPickerComponentExtensions
{
    public static TColorPickerComponent WithIsRequired<TColorPickerComponent>(this TColorPickerComponent colorPickerComponent, bool isRequired = true)
        where TColorPickerComponent : LocalColorPickerComponent
    {
        colorPickerComponent.IsRequired = isRequired;
        return colorPickerComponent;
    }

    public static TColorPickerComponent WithDefaultColor<TColorPickerComponent>(this TColorPickerComponent colorPickerComponent, Color defaultColor)
        where TColorPickerComponent : LocalColorPickerComponent
    {
        colorPickerComponent.DefaultColor = defaultColor;
        return colorPickerComponent;
    }
}
