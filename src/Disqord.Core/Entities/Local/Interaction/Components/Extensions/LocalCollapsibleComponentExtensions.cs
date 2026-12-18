using System.Collections.Generic;
using Qommon;

namespace Disqord;

public static class LocalCollapsibleComponentExtensions
{
    public static TCollapsibleComponent AddItem<TCollapsibleComponent>(this TCollapsibleComponent component, LocalCollapsibleItem item)
        where TCollapsibleComponent : LocalCollapsibleComponent
    {
        if (component.Items.Add(item, out var list))
        {
            component.Items = new(list);
        }

        return component;
    }

    public static TCollapsibleComponent WithItems<TCollapsibleComponent>(this TCollapsibleComponent component, IEnumerable<LocalCollapsibleItem> items)
        where TCollapsibleComponent : LocalCollapsibleComponent
    {
        Guard.IsNotNull(items);

        if (component.Items.With(items, out var list))
        {
            component.Items = new(list);
        }

        return component;
    }

    public static TCollapsibleComponent WithItems<TCollapsibleComponent>(this TCollapsibleComponent component, params LocalCollapsibleItem[] items)
        where TCollapsibleComponent : LocalCollapsibleComponent
    {
        return component.WithItems((IEnumerable<LocalCollapsibleItem>) items);
    }
}
