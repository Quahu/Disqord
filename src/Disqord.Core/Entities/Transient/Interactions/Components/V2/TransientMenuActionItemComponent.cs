using Disqord.Models;
using Qommon;

namespace Disqord;

/// <inheritdoc cref="IMenuActionItemComponent"/>
public class TransientMenuActionItemComponent(MenuActionItemComponentJsonModel model)
    : TransientBaseComponent<MenuActionItemComponentJsonModel>(model), IMenuActionItemComponent
{
    /// <inheritdoc/>
    public string CustomId => Model.CustomId.Value;

    /// <inheritdoc/>
    public MenuActionItemComponentStyle Style => Model.Style.GetValueOrDefault(MenuActionItemComponentStyle.Default);

    /// <inheritdoc/>
    public string Label => Model.Label;

    /// <inheritdoc/>
    public string? Description => Model.Description.GetValueOrDefault();

    /// <inheritdoc/>
    public IEmoji? Emoji => Optional.ConvertOrDefault(Model.Emoji, TransientEmoji.Create);

    /// <inheritdoc/>
    public string? Url => Model.Url.GetValueOrDefault();

    /// <inheritdoc/>
    public bool IsDisabled => Model.Disabled.GetValueOrDefault();
}
