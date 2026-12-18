using Qommon;

namespace Disqord;

public class LocalMenuActionItemComponent : LocalMenuActionItemComponentBase, ILocalCustomIdentifiableEntity, ILocalConstruct<LocalMenuActionItemComponent>
{
    /// <summary>
    ///     Gets or sets the style of this menu action item.
    /// </summary>
    public Optional<LocalMenuActionItemComponentStyle> Style { get; set; }

    /// <inheritdoc/>
    public Optional<string> CustomId { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalMenuActionItemComponent"/>.
    /// </summary>
    public LocalMenuActionItemComponent()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalMenuActionItemComponent"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalMenuActionItemComponent(LocalMenuActionItemComponent other)
        : base(other)
    {
        Style = other.Style;
        CustomId = other.CustomId;
    }

    /// <inheritdoc/>
    public override LocalMenuActionItemComponent Clone()
    {
        return new(this);
    }

    /// <summary>
    ///     Converts the specified menu action item component to a <see cref="LocalMenuActionItemComponent"/>.
    /// </summary>
    /// <remarks>
    ///     The menu action item component must not be a link item.
    /// </remarks>
    /// <param name="menuActionItemComponent"> The menu action item component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalMenuActionItemComponent"/>.
    /// </returns>
    public new static LocalMenuActionItemComponent CreateFrom(IMenuActionItemComponent menuActionItemComponent)
    {
        Guard.IsTrue(menuActionItemComponent.Style != MenuActionItemComponentStyle.Link);

        var localMenuActionItemComponent = new LocalMenuActionItemComponent
        {
            Style = (LocalMenuActionItemComponentStyle) menuActionItemComponent.Style,
            CustomId = menuActionItemComponent.CustomId,
        };

        PopulateFrom(localMenuActionItemComponent, menuActionItemComponent);
        return localMenuActionItemComponent;
    }
}
