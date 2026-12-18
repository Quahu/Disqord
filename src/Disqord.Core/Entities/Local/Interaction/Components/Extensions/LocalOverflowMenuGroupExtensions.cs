using System.Collections.Generic;
using Qommon;

namespace Disqord;

public static class LocalOverflowMenuGroupExtensions
{
    public static TOverflowMenuGroup WithLabel<TOverflowMenuGroup>(this TOverflowMenuGroup group, string label)
        where TOverflowMenuGroup : LocalOverflowMenuGroup
    {
        group.Label = label;
        return group;
    }

    public static TOverflowMenuGroup AddComponent<TOverflowMenuGroup>(this TOverflowMenuGroup group, LocalMenuActionItemComponentBase component)
        where TOverflowMenuGroup : LocalOverflowMenuGroup
    {
        if (group.Components.Add(component, out var list))
        {
            group.Components = new(list);
        }

        return group;
    }

    public static TOverflowMenuGroup WithComponents<TOverflowMenuGroup>(this TOverflowMenuGroup group, IEnumerable<LocalMenuActionItemComponentBase> components)
        where TOverflowMenuGroup : LocalOverflowMenuGroup
    {
        Guard.IsNotNull(components);

        if (group.Components.With(components, out var list))
        {
            group.Components = new(list);
        }

        return group;
    }

    public static TOverflowMenuGroup WithComponents<TOverflowMenuGroup>(this TOverflowMenuGroup group, params LocalMenuActionItemComponentBase[] components)
        where TOverflowMenuGroup : LocalOverflowMenuGroup
    {
        return group.WithComponents((IEnumerable<LocalMenuActionItemComponentBase>) components);
    }
}
