using System.Collections.Generic;

namespace Disqord;

/// <summary>
///     Represents a group of menu action items within an overflow menu.
/// </summary>
public interface IOverflowMenuGroup
{
    /// <summary>
    ///     Gets the label of this group.
    ///     Returns <see langword="null"/> if the group has no label.
    /// </summary>
    string? Label { get; }

    /// <summary>
    ///     Gets the menu action items of this group.
    /// </summary>
    IReadOnlyList<IMenuActionItemComponent> Components { get; }
}
