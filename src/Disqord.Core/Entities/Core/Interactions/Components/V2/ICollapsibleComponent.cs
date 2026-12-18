using System.Collections.Generic;

namespace Disqord;

/// <summary>
///     Represents a collapsible component whose items can be clicked to toggle showing the components inside them.
/// </summary>
public interface ICollapsibleComponent : IComponent
{
    /// <summary>
    ///     Gets the items of this collapsible.
    /// </summary>
    IReadOnlyList<ICollapsibleItem> Items { get; }
}
