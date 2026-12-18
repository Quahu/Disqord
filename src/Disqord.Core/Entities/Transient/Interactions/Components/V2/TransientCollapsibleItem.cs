using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Disqord.Models;
using Qommon;
using Qommon.Collections.ReadOnly;

namespace Disqord;

/// <inheritdoc cref="ICollapsibleItem"/>
public class TransientCollapsibleItem(CollapsibleItemJsonModel model)
    : TransientEntity<CollapsibleItemJsonModel>(model), ICollapsibleItem
{
    /// <inheritdoc/>
    public string Label => Model.Label;

    /// <inheritdoc/>
    public string? Description => Model.Description.GetValueOrDefault();

    /// <inheritdoc/>
    [field: MaybeNull]
    public IReadOnlyList<IComponent> Components => field ??= Model.Components.ToReadOnlyList(TransientComponent.Create);

    /// <inheritdoc/>
    public bool IsExpanded => Model.Expanded.GetValueOrDefault();
}
