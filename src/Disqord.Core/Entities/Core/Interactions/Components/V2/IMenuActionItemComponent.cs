namespace Disqord;

/// <summary>
///     Represents a menu action item component of an overflow menu.
/// </summary>
public interface IMenuActionItemComponent : IComponent, ICustomIdentifiableEntity
{
    /// <summary>
    ///     Gets the style of this menu action item.
    /// </summary>
    MenuActionItemComponentStyle Style { get; }

    /// <summary>
    ///     Gets the label of this menu action item.
    /// </summary>
    string Label { get; }

    /// <summary>
    ///     Gets the description of this menu action item.
    ///     Returns <see langword="null"/> if the item has no description.
    /// </summary>
    string? Description { get; }

    /// <summary>
    ///     Gets the emoji of this menu action item.
    ///     Returns <see langword="null"/> if the item has no emoji.
    /// </summary>
    IEmoji? Emoji { get; }

    /// <summary>
    ///     Gets the URL of this menu action item.
    ///     Returns <see langword="null"/> if the item is not a <see cref="MenuActionItemComponentStyle.Link"/>.
    /// </summary>
    string? Url { get; }

    /// <summary>
    ///     Gets whether this menu action item is disabled.
    /// </summary>
    bool IsDisabled { get; }
}
