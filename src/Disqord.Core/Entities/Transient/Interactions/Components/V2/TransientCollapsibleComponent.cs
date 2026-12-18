using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Disqord.Models;
using Qommon.Collections.ReadOnly;

namespace Disqord;

/// <inheritdoc cref="ICollapsibleComponent"/>
public class TransientCollapsibleComponent(CollapsibleComponentJsonModel model)
    : TransientBaseComponent<CollapsibleComponentJsonModel>(model), ICollapsibleComponent
{
    /// <inheritdoc/>
    [field: MaybeNull]
    public IReadOnlyList<ICollapsibleItem> Items => field ??= Model.Items.ToReadOnlyList(static model => new TransientCollapsibleItem(model));
}
