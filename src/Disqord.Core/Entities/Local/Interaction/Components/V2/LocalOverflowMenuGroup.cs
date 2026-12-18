using System.Collections.Generic;
using System.Linq;
using Disqord.Models;
using Qommon;

namespace Disqord;

public class LocalOverflowMenuGroup : ILocalConstruct<LocalOverflowMenuGroup>, IJsonConvertible<OverflowMenuGroupJsonModel>
{
    /// <summary>
    ///     Gets or sets the label of this group.
    /// </summary>
    public Optional<string> Label { get; set; }

    /// <summary>
    ///     Gets or sets the menu action items of this group.
    /// </summary>
    /// <remarks>
    ///     This property is required.
    /// </remarks>
    public Optional<IList<LocalMenuActionItemComponentBase>> Components { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalOverflowMenuGroup"/>.
    /// </summary>
    public LocalOverflowMenuGroup()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalOverflowMenuGroup"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalOverflowMenuGroup(LocalOverflowMenuGroup other)
    {
        Label = other.Label;
        Components = other.Components.DeepClone();
    }

    /// <inheritdoc/>
    public virtual LocalOverflowMenuGroup Clone()
    {
        return new(this);
    }

    /// <inheritdoc/>
    public virtual OverflowMenuGroupJsonModel ToModel()
    {
        return new OverflowMenuGroupJsonModel
        {
            Label = Label,
            Components = Optional.ConvertOrDefault(Components, static components => components.Select(static component => (MenuActionItemComponentJsonModel) component.ToModel()).ToArray()) ?? [],
        };
    }

    /// <summary>
    ///     Converts the specified overflow menu group to a <see cref="LocalOverflowMenuGroup"/>.
    /// </summary>
    /// <param name="overflowMenuGroup"> The overflow menu group to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalOverflowMenuGroup"/>.
    /// </returns>
    public static LocalOverflowMenuGroup CreateFrom(IOverflowMenuGroup overflowMenuGroup)
    {
        return new LocalOverflowMenuGroup
        {
            Label = Optional.FromNullable(overflowMenuGroup.Label),
            Components = overflowMenuGroup.Components.Select(LocalMenuActionItemComponentBase.CreateFrom).ToArray(),
        };
    }
}
