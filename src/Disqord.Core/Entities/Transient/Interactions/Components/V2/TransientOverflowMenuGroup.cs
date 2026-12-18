using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Disqord.Models;
using Qommon;
using Qommon.Collections.ReadOnly;

namespace Disqord;

/// <inheritdoc cref="IOverflowMenuGroup"/>
public class TransientOverflowMenuGroup(OverflowMenuGroupJsonModel model)
    : TransientEntity<OverflowMenuGroupJsonModel>(model), IOverflowMenuGroup
{
    /// <inheritdoc/>
    public string? Label => Model.Label.GetValueOrDefault();

    /// <inheritdoc/>
    [field: MaybeNull]
    public IReadOnlyList<IMenuActionItemComponent> Components => field ??= Model.Components.ToReadOnlyList(static model => new TransientMenuActionItemComponent(model));
}
