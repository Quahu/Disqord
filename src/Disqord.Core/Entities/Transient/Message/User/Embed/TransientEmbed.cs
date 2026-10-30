using System;
using System.Collections.Generic;
using Disqord.Models;
using Qommon;
using Qommon.Collections.ReadOnly;

namespace Disqord;

/// <summary>
///     Represents a transient message embed.
/// </summary>
public class TransientEmbed(EmbedJsonModel model)
    : TransientEntity<EmbedJsonModel>(model), IEmbed
{
    /// <inheritdoc/>
    public string? Title => Model.Title.GetValueOrDefault();

    /// <inheritdoc/>
    public string? Type => Model.Type.GetValueOrDefault();

    /// <inheritdoc/>
    public string? Description => Model.Description.GetValueOrDefault();

    /// <inheritdoc/>
    public string? Url => Model.Url.GetValueOrDefault();

    /// <inheritdoc/>
    public DateTimeOffset? Timestamp => Model.Timestamp.GetValueOrNullable();

    /// <inheritdoc/>
    public Color? Color => Model.Color.GetValueOrNullable();

    /// <inheritdoc/>
    public IEmbedImage? Image
    {
        get
        {
            if (!Model.Image.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedImage(Model.Image.Value);
        }
    }

    /// <inheritdoc/>
    public IEmbedThumbnail? Thumbnail
    {
        get
        {
            if (!Model.Thumbnail.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedThumbnail(Model.Thumbnail.Value);
        }
    }

    /// <inheritdoc/>
    public IEmbedVideo? Video
    {
        get
        {
            if (!Model.Video.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedVideo(Model.Video.Value);
        }
    }

    /// <inheritdoc/>
    public IEmbedProvider? Provider
    {
        get
        {
            if (!Model.Provider.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedProvider(Model.Provider.Value);
        }
    }

    /// <inheritdoc/>
    public IEmbedFooter? Footer
    {
        get
        {
            if (!Model.Footer.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedFooter(Model.Footer.Value);
        }
    }

    /// <inheritdoc/>
    public IEmbedAuthor? Author
    {
        get
        {
            if (!Model.Author.HasValue)
            {
                return null;
            }

            return field ??= new TransientEmbedAuthor(Model.Author.Value);
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<IEmbedField> Fields
    {
        get
        {
            if (!Model.Fields.HasValue || Model.Fields.Value.Length == 0)
            {
                return ReadOnlyList<IEmbedField>.Empty;
            }

            return field ??= Model.Fields.Value.ToReadOnlyList(static model => new TransientEmbedField(model));
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<IComponent> Components
    {
        get
        {
            if (!Model.Components.HasValue || Model.Components.Value.Count == 0)
            {
                return ReadOnlyList<IComponent>.Empty;
            }

            return field ??= Model.Components.Value.ToReadOnlyList(static node => TransientComponent.Create(node!.ToType<BaseComponentJsonModel>()!));
        }
    }

    /// <inheritdoc/>
    public EmbedFlags Flags => Model.Flags.GetValueOrDefault();
}
