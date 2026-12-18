using System.Collections.Generic;
using System.Linq;
using Disqord.Models;
using Qommon;

namespace Disqord;

public class LocalCollapsibleItem : ILocalComponentContainer, ILocalConstruct<LocalCollapsibleItem>, IJsonConvertible<CollapsibleItemJsonModel>
{
    /// <summary>
    ///     Gets or sets the label of this item.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<string> Label { get; set; }

    /// <summary>
    ///     Gets or sets the description of this item.
    /// </summary>
    public Optional<string> Description { get; set; }

    /// <summary>
    ///     Gets or sets the components shown when this item is expanded.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<IList<LocalComponent>> Components { get; set; }

    /// <summary>
    ///     Gets or sets whether this item is expanded.
    /// </summary>
    public Optional<bool> IsExpanded { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalCollapsibleItem"/>.
    /// </summary>
    public LocalCollapsibleItem()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalCollapsibleItem"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalCollapsibleItem(LocalCollapsibleItem other)
    {
        Label = other.Label;
        Description = other.Description;
        Components = other.Components.DeepClone();
        IsExpanded = other.IsExpanded;
    }

    /// <inheritdoc/>
    public virtual LocalCollapsibleItem Clone()
    {
        return new(this);
    }

    /// <inheritdoc/>
    public virtual CollapsibleItemJsonModel ToModel()
    {
        OptionalGuard.HasValue(Label);

        return new CollapsibleItemJsonModel
        {
            Label = Label.Value,
            Description = Description,
            Components = Optional.ConvertOrDefault(Components, static components => components.Select(static component => component.ToModel()).ToArray()) ?? [],
            Expanded = IsExpanded,
        };
    }

    /// <summary>
    ///     Converts the specified collapsible item to a <see cref="LocalCollapsibleItem"/>.
    /// </summary>
    /// <param name="collapsibleItem"> The collapsible item to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalCollapsibleItem"/>.
    /// </returns>
    public static LocalCollapsibleItem CreateFrom(ICollapsibleItem collapsibleItem)
    {
        return new LocalCollapsibleItem
        {
            Label = collapsibleItem.Label,
            Description = Optional.FromNullable(collapsibleItem.Description),
            Components = collapsibleItem.Components.Select(LocalComponent.CreateFrom).ToArray(),
            IsExpanded = collapsibleItem.IsExpanded,
        };
    }
}
