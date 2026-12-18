namespace Disqord;

public static class LocalCollapsibleItemExtensions
{
    public static TCollapsibleItem WithLabel<TCollapsibleItem>(this TCollapsibleItem item, string label)
        where TCollapsibleItem : LocalCollapsibleItem
    {
        item.Label = label;
        return item;
    }

    public static TCollapsibleItem WithDescription<TCollapsibleItem>(this TCollapsibleItem item, string description)
        where TCollapsibleItem : LocalCollapsibleItem
    {
        item.Description = description;
        return item;
    }

    public static TCollapsibleItem WithIsExpanded<TCollapsibleItem>(this TCollapsibleItem item, bool isExpanded = true)
        where TCollapsibleItem : LocalCollapsibleItem
    {
        item.IsExpanded = isExpanded;
        return item;
    }
}
