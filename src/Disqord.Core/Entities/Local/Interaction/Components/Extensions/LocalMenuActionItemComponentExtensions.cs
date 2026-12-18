using System.ComponentModel;

namespace Disqord;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class LocalMenuActionItemComponentExtensions
{
    public static TComponent WithStyle<TComponent>(this TComponent component, LocalMenuActionItemComponentStyle style)
        where TComponent : LocalMenuActionItemComponent
    {
        component.Style = style;
        return component;
    }
}
