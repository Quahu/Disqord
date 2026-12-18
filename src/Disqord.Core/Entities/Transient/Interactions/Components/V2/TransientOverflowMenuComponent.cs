using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Disqord.Models;
using Qommon.Collections.ReadOnly;

namespace Disqord;

/// <inheritdoc cref="IOverflowMenuComponent"/>
public class TransientOverflowMenuComponent(OverflowMenuComponentJsonModel model)
    : TransientBaseComponent<OverflowMenuComponentJsonModel>(model), IOverflowMenuComponent
{
    /// <inheritdoc/>
    [field: MaybeNull]
    public IReadOnlyList<IOverflowMenuGroup> Groups => field ??= Model.Groups.ToReadOnlyList(static model => new TransientOverflowMenuGroup(model));
}
