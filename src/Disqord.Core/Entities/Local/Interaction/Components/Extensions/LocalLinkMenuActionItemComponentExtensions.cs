using System.ComponentModel;

namespace Disqord;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class LocalLinkMenuActionItemComponentExtensions
{
    public static TComponent WithUrl<TComponent>(this TComponent component, string url)
        where TComponent : LocalLinkMenuActionItemComponent
    {
        component.Url = url;
        return component;
    }
}
