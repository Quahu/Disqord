using System.ComponentModel;

namespace Disqord;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class LocalMenuActionItemComponentBaseExtensions
{
    public static TComponent WithLabel<TComponent>(this TComponent component, string label)
        where TComponent : LocalMenuActionItemComponentBase
    {
        component.Label = label;
        return component;
    }

    public static TComponent WithDescription<TComponent>(this TComponent component, string description)
        where TComponent : LocalMenuActionItemComponentBase
    {
        component.Description = description;
        return component;
    }

    public static TComponent WithEmoji<TComponent>(this TComponent component, LocalEmoji emoji)
        where TComponent : LocalMenuActionItemComponentBase
    {
        component.Emoji = emoji;
        return component;
    }

    public static TComponent WithIsDisabled<TComponent>(this TComponent component, bool isDisabled = true)
        where TComponent : LocalMenuActionItemComponentBase
    {
        component.IsDisabled = isDisabled;
        return component;
    }
}
