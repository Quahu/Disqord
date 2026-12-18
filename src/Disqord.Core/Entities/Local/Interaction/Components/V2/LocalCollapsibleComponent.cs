using System.Collections.Generic;
using System.Linq;
using Qommon;

namespace Disqord;

public class LocalCollapsibleComponent : LocalComponent, ILocalConstruct<LocalCollapsibleComponent>
{
    /// <summary>
    ///     Gets or sets the items of this collapsible.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<IList<LocalCollapsibleItem>> Items { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalCollapsibleComponent"/>.
    /// </summary>
    public LocalCollapsibleComponent()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalCollapsibleComponent"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalCollapsibleComponent(LocalCollapsibleComponent other)
        : base(other)
    {
        Items = other.Items.DeepClone();
    }

    /// <inheritdoc/>
    public override LocalCollapsibleComponent Clone()
    {
        return new(this);
    }

    /// <summary>
    ///     Converts the specified collapsible component to a <see cref="LocalCollapsibleComponent"/>.
    /// </summary>
    /// <param name="collapsibleComponent"> The collapsible component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalCollapsibleComponent"/>.
    /// </returns>
    public static LocalCollapsibleComponent CreateFrom(ICollapsibleComponent collapsibleComponent)
    {
        return new LocalCollapsibleComponent
        {
            Id = collapsibleComponent.Id,
            Items = collapsibleComponent.Items.Select(LocalCollapsibleItem.CreateFrom).ToArray(),
        };
    }
}
