using System.Collections.Generic;
using Qommon;

namespace Disqord;

public static class LocalOverflowMenuComponentExtensions
{
    public static TOverflowMenuComponent AddGroup<TOverflowMenuComponent>(this TOverflowMenuComponent component, LocalOverflowMenuGroup group)
        where TOverflowMenuComponent : LocalOverflowMenuComponent
    {
        if (component.Groups.Add(group, out var list))
        {
            component.Groups = new(list);
        }

        return component;
    }

    public static TOverflowMenuComponent WithGroups<TOverflowMenuComponent>(this TOverflowMenuComponent component, IEnumerable<LocalOverflowMenuGroup> groups)
        where TOverflowMenuComponent : LocalOverflowMenuComponent
    {
        Guard.IsNotNull(groups);

        if (component.Groups.With(groups, out var list))
        {
            component.Groups = new(list);
        }

        return component;
    }

    public static TOverflowMenuComponent WithGroups<TOverflowMenuComponent>(this TOverflowMenuComponent component, params LocalOverflowMenuGroup[] groups)
        where TOverflowMenuComponent : LocalOverflowMenuComponent
    {
        return component.WithGroups((IEnumerable<LocalOverflowMenuGroup>) groups);
    }
}
