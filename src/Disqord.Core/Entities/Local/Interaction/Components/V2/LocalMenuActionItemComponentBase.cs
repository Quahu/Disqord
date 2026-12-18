using Qommon;

namespace Disqord;

public abstract class LocalMenuActionItemComponentBase : LocalComponent, ILocalConstruct<LocalMenuActionItemComponentBase>
{
    /// <summary>
    ///     Gets or sets the label of this menu action item.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public new Optional<string> Label { get; set; }

    /// <summary>
    ///     Gets or sets the description of this menu action item.
    /// </summary>
    public Optional<string> Description { get; set; }

    /// <summary>
    ///     Gets or sets the emoji of this menu action item.
    /// </summary>
    public Optional<LocalEmoji> Emoji { get; set; }

    /// <summary>
    ///     Gets or sets whether this menu action item is disabled.
    /// </summary>
    public Optional<bool> IsDisabled { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalMenuActionItemComponentBase"/>.
    /// </summary>
    protected LocalMenuActionItemComponentBase()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalMenuActionItemComponentBase"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalMenuActionItemComponentBase(LocalMenuActionItemComponentBase other)
        : base(other)
    {
        Label = other.Label;
        Description = other.Description;
        Emoji = other.Emoji;
        IsDisabled = other.IsDisabled;
    }

    /// <inheritdoc/>
    public abstract override LocalMenuActionItemComponentBase Clone();

    /// <summary>
    ///     Converts the specified menu action item component to a <see cref="LocalMenuActionItemComponentBase"/>.
    /// </summary>
    /// <param name="menuActionItemComponent"> The menu action item component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalMenuActionItemComponentBase"/>.
    /// </returns>
    public static LocalMenuActionItemComponentBase CreateFrom(IMenuActionItemComponent menuActionItemComponent)
    {
        return menuActionItemComponent.Style == MenuActionItemComponentStyle.Link
            ? LocalLinkMenuActionItemComponent.CreateFrom(menuActionItemComponent)
            : LocalMenuActionItemComponent.CreateFrom(menuActionItemComponent);
    }

    protected static void PopulateFrom(LocalMenuActionItemComponentBase localMenuActionItemComponent, IMenuActionItemComponent menuActionItemComponent)
    {
        localMenuActionItemComponent.Id = menuActionItemComponent.Id;
        localMenuActionItemComponent.Label = menuActionItemComponent.Label;
        localMenuActionItemComponent.Description = Optional.FromNullable(menuActionItemComponent.Description);
        localMenuActionItemComponent.Emoji = Optional.Conditional(menuActionItemComponent.Emoji != null, LocalEmoji.FromEmoji, menuActionItemComponent.Emoji)!;
        localMenuActionItemComponent.IsDisabled = menuActionItemComponent.IsDisabled;
    }
}
