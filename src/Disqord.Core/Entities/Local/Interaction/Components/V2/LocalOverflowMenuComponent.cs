using System.Collections.Generic;
using System.Linq;
using Qommon;

namespace Disqord;

public class LocalOverflowMenuComponent : LocalComponent, ILocalConstruct<LocalOverflowMenuComponent>
{
    /// <summary>
    ///     Gets or sets the groups of this overflow menu.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<IList<LocalOverflowMenuGroup>> Groups { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalOverflowMenuComponent"/>.
    /// </summary>
    public LocalOverflowMenuComponent()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalOverflowMenuComponent"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalOverflowMenuComponent(LocalOverflowMenuComponent other)
        : base(other)
    {
        Groups = other.Groups.DeepClone();
    }

    /// <inheritdoc/>
    public override LocalOverflowMenuComponent Clone()
    {
        return new(this);
    }

    /// <summary>
    ///     Converts the specified overflow menu component to a <see cref="LocalOverflowMenuComponent"/>.
    /// </summary>
    /// <param name="overflowMenuComponent"> The overflow menu component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalOverflowMenuComponent"/>.
    /// </returns>
    public static LocalOverflowMenuComponent CreateFrom(IOverflowMenuComponent overflowMenuComponent)
    {
        return new LocalOverflowMenuComponent
        {
            Id = overflowMenuComponent.Id,
            Groups = overflowMenuComponent.Groups.Select(LocalOverflowMenuGroup.CreateFrom).ToArray(),
        };
    }
}
