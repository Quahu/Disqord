using System.Collections.Generic;

namespace Disqord;

/// <summary>
///     Represents an item of a collapsible component.
/// </summary>
public interface ICollapsibleItem
{
    /// <summary>
    ///     Gets the label of this item.
    /// </summary>
    string Label { get; }

    /// <summary>
    ///     Gets the description of this item.
    ///     Returns <see langword="null"/> if the item has no description.
    /// </summary>
    string? Description { get; }

    /// <summary>
    ///     Gets the components shown when this item is expanded.
    /// </summary>
    IReadOnlyList<IComponent> Components { get; }

    /// <summary>
    ///     Gets whether this item is expanded.
    /// </summary>
    bool IsExpanded { get; }
}
