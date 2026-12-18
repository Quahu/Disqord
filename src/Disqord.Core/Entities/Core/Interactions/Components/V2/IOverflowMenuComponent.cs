using System.Collections.Generic;

namespace Disqord;

/// <summary>
///     Represents an overflow menu component which shows grouped menu action items when clicked.
/// </summary>
public interface IOverflowMenuComponent : IComponent
{
    /// <summary>
    ///     Gets the groups of this overflow menu.
    /// </summary>
    IReadOnlyList<IOverflowMenuGroup> Groups { get; }
}
