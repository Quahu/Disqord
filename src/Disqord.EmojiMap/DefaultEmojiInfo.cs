using System.Collections.Generic;
using Qommon.Collections.ReadOnly;

namespace Disqord.EmojiMap;

/// <summary>
///     Represents a default emoji available in Discord clients.
/// </summary>
/// <seealso cref="DefaultEmojiMap"/>
public sealed class DefaultEmojiInfo
{
    /// <summary>
    ///     Gets the emoji, e.g. <c>🤔</c>.
    /// </summary>
    public string Emoji { get; }

    /// <summary>
    ///     Gets the names of this emoji, e.g. <c>thinking</c> and <c>thinking_face</c>.
    ///     The first name is the primary one.
    /// </summary>
    public IReadOnlyList<string> Names { get; }

    /// <summary>
    ///     Gets the names of this emoji in Discord's skin-tone form, e.g. <c>thumbsup::skin-tone-1</c>.
    /// </summary>
    public IReadOnlyList<string> SkinToneNames { get; }

    /// <summary>
    ///     Gets the shortcuts of this emoji, emoticons Discord's client can convert to it, e.g. <c>:D</c>.
    /// </summary>
    public IReadOnlyList<string> Shortcuts { get; }

    /// <summary>
    ///     Gets the category of this emoji in Discord's emoji picker.
    ///     <see langword="null"/> for the five skin-tone modifiers.
    /// </summary>
    public DefaultEmojiCategory? Category { get; }

    /// <summary>
    ///     Gets the URL of this emoji's SVG image on Discord.
    /// </summary>
    /// <remarks>
    ///     Discord does not display SVG images in embeds; convert the image to a raster format to show it in an embed.
    /// </remarks>
    public string SvgUrl { get; }

    /// <summary>
    ///     Gets the skin tones of this emoji.
    /// </summary>
    /// <remarks>
    ///     Empty if this emoji is not a skin-tone variant.
    ///     Holds one tone for single-tone variants and two for multi-tone variants, e.g. a handshake.
    /// </remarks>
    public IReadOnlyList<DefaultEmojiSkinTone> SkinTones { get; }

    /// <summary>
    ///     Gets the emoji this emoji is a skin-tone variant of.
    ///     <see langword="null"/> if this emoji is not a skin-tone variant.
    /// </summary>
    public DefaultEmojiInfo? SkinToneParent => _skinToneParent;

    /// <summary>
    ///     Gets the skin-tone variants of this emoji.
    /// </summary>
    public IReadOnlyList<DefaultEmojiInfo> SkinToneVariants => _skinToneVariants;

    private DefaultEmojiInfo? _skinToneParent;
    private IReadOnlyList<DefaultEmojiInfo> _skinToneVariants = ReadOnlyList<DefaultEmojiInfo>.Empty;

    internal DefaultEmojiInfo(string emoji, string[] names, string[] skinToneNames, string[] shortcuts, DefaultEmojiCategory? category, string svgUrl, DefaultEmojiSkinTone[] skinTones)
    {
        Emoji = emoji;
        Names = names.ReadOnly();
        SkinToneNames = skinToneNames.ReadOnly();
        Shortcuts = shortcuts.ReadOnly();
        Category = category;
        SvgUrl = svgUrl;
        SkinTones = skinTones.ReadOnly();
    }

    internal void SetSkinToneVariants(DefaultEmojiInfo[] variants)
    {
        _skinToneVariants = variants.ReadOnly();
        foreach (var variant in variants)
        {
            variant._skinToneParent = this;
        }
    }
}
