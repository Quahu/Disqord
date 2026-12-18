using Qommon;

namespace Disqord;

public class LocalLinkMenuActionItemComponent : LocalMenuActionItemComponentBase, ILocalConstruct<LocalLinkMenuActionItemComponent>
{
    /// <summary>
    ///     Gets or sets the URL of this link menu action item.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<string> Url { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalLinkMenuActionItemComponent"/>.
    /// </summary>
    public LocalLinkMenuActionItemComponent()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalLinkMenuActionItemComponent"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalLinkMenuActionItemComponent(LocalLinkMenuActionItemComponent other)
        : base(other)
    {
        Url = other.Url;
    }

    /// <inheritdoc/>
    public override LocalLinkMenuActionItemComponent Clone()
    {
        return new(this);
    }

    /// <summary>
    ///     Converts the specified menu action item component to a <see cref="LocalLinkMenuActionItemComponent"/>.
    /// </summary>
    /// <remarks>
    ///     The menu action item component must be a link item.
    /// </remarks>
    /// <param name="menuActionItemComponent"> The menu action item component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalLinkMenuActionItemComponent"/>.
    /// </returns>
    public new static LocalLinkMenuActionItemComponent CreateFrom(IMenuActionItemComponent menuActionItemComponent)
    {
        Guard.IsTrue(menuActionItemComponent.Style == MenuActionItemComponentStyle.Link);

        var localMenuActionItemComponent = new LocalLinkMenuActionItemComponent
        {
            Url = menuActionItemComponent.Url!,
        };

        PopulateFrom(localMenuActionItemComponent, menuActionItemComponent);
        return localMenuActionItemComponent;
    }
}
