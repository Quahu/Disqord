using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using Qommon.Collections.ReadOnly;

namespace Disqord.EmojiMap;

/// <summary>
///     Provides mappings for Discord's default emoji.
/// </summary>
/// <remarks>
///     The data is taken from Discord's web client and is current as of <see cref="DiscordBuildNumber"/> and/or <see cref="GeneratedAt"/>.
/// </remarks>
public static class DefaultEmojiMap
{
    /// <summary>
    ///     Gets the number of the Discord web client build the data was taken from.
    /// </summary>
    public static int DiscordBuildNumber { get; }

    /// <summary>
    ///     Gets when the data was taken from Discord's web client.
    /// </summary>
    public static DateTimeOffset GeneratedAt { get; }

    /// <summary>
    ///     Gets the version of Twemoji the Discord web client used at <see cref="DiscordBuildNumber"/>.
    /// </summary>
    public static string TwemojiVersion { get; }

    /// <summary>
    ///     Gets all default emoji in Discord's order:
    ///     the emoji shown in Discord's emoji picker, in picker order, followed by the skin-tone variants and the five skin-tone modifiers.
    /// </summary>
    public static IReadOnlyList<DefaultEmojiInfo> Emojis { get; }

    private const string ResourceName = "Disqord.EmojiMap.emoji-map.json.gz";
    private const string SvgUrlFormat = "https://discord.com/assets/{0}.svg";
    private const char VariationSelector16 = '\uFE0F';
    private static readonly Dictionary<string, DefaultEmojiInfo> EmojisByName;
    private static readonly Dictionary<string, DefaultEmojiInfo> EmojisByVariationlessEmoji;
    private static readonly int MaxVariationlessEmojiLength;
    private static readonly Dictionary<string, DefaultEmojiInfo> EmojisByShortcut;

    static DefaultEmojiMap()
    {
        var model = ReadModel();

        DiscordBuildNumber = model.DiscordBuildNumber;
        GeneratedAt = model.GeneratedAt;
        TwemojiVersion = model.TwemojiVersion;

        var shortcutsByEmojiIndex = GetShortcutsByEmojiIndex(model.Shortcuts);
        var emojis = new DefaultEmojiInfo[model.Emojis.Length];
        EmojisByName = new Dictionary<string, DefaultEmojiInfo>(StringComparer.OrdinalIgnoreCase);
        EmojisByVariationlessEmoji = new Dictionary<string, DefaultEmojiInfo>(model.Emojis.Length, StringComparer.Ordinal);
        for (var index = 0; index < emojis.Length; index++)
        {
            var emojiModel = model.Emojis[index];
            string[] shortcuts = shortcutsByEmojiIndex.TryGetValue(index, out var emojiShortcuts)
                ? emojiShortcuts.ToArray()
                : [];

            var emoji = CreateEmoji(emojiModel, shortcuts);
            emojis[index] = emoji;

            var variationlessEmoji = RemoveVariationSelectors(emoji.Emoji);
            EmojisByVariationlessEmoji.Add(variationlessEmoji, emoji);
            MaxVariationlessEmojiLength = Math.Max(MaxVariationlessEmojiLength, variationlessEmoji.Length);

            foreach (var name in emojiModel.Names)
            {
                EmojisByName.Add(name, emoji);
            }

            foreach (var skinToneName in emojiModel.SkinToneNames)
            {
                EmojisByName.Add(skinToneName, emoji);
            }
        }

        for (var index = 0; index < emojis.Length; index++)
        {
            var variantIndices = model.Emojis[index].Variants;
            if (variantIndices.Length == 0)
            {
                continue;
            }

            var variants = new DefaultEmojiInfo[variantIndices.Length];
            for (var variantIndex = 0; variantIndex < variants.Length; variantIndex++)
            {
                variants[variantIndex] = emojis[variantIndices[variantIndex]];
            }

            emojis[index].SetSkinToneVariants(variants);
        }

        EmojisByShortcut = new Dictionary<string, DefaultEmojiInfo>(model.Shortcuts.Length, StringComparer.Ordinal);
        foreach (var shortcut in model.Shortcuts)
        {
            EmojisByShortcut.Add(shortcut.Shortcut, emojis[shortcut.Emoji]);
        }

        Emojis = emojis.ReadOnly();
    }

    /// <summary>
    ///     Gets the emoji with the specified name.
    /// </summary>
    /// <param name="name">
    ///     The name, with or without surrounding colons, e.g. <c>:thinking:</c> or <c>thinking</c>.
    ///     Discord's skin-tone form is accepted, e.g. <c>:thumbsup::skin-tone-2:</c>.
    /// </param>
    /// <param name="emoji"> The emoji, if found. </param>
    /// <returns>
    ///     <see langword="true"/> if an emoji with the name exists.
    /// </returns>
    public static bool TryGetByName(ReadOnlySpan<char> name, [MaybeNullWhen(false)] out DefaultEmojiInfo emoji)
    {
        name = name.Trim();

        var bareName = IsColonWrapped(name)
            ? name[1..^1]
            : name;

        return TryGetValue(EmojisByName, bareName, out emoji);
    }

    /// <summary>
    ///     Gets the emoji matching the specified emoji.
    /// </summary>
    /// <param name="value">
    ///     The emoji, e.g. <c>🤔</c>. Variation selector 16 (U+FE0F) is ignored,
    ///     so U+00A9 U+FE0F matches Discord's U+00A9.
    /// </param>
    /// <param name="emoji"> The emoji, if found. </param>
    /// <returns>
    ///     <see langword="true"/> if the value is one of Discord's default emoji.
    /// </returns>
    public static bool TryGetByEmoji(ReadOnlySpan<char> value, [MaybeNullWhen(false)] out DefaultEmojiInfo emoji)
    {
        Span<char> variationlessEmoji = stackalloc char[MaxVariationlessEmojiLength];
        if (!TryRemoveVariationSelectors(value.Trim(), variationlessEmoji, out var variationlessLength))
        {
            emoji = null;
            return false;
        }

        return TryGetValue(EmojisByVariationlessEmoji, variationlessEmoji[..variationlessLength], out emoji);
    }

    /// <summary>
    ///     Gets the emoji for the specified shortcut, an emoticon Discord's client can convert to an emoji.
    /// </summary>
    /// <param name="shortcut">
    ///     The emoticon shortcut, e.g. <c>:D</c>. Matched case-sensitively against the shortcuts Discord's client converts.
    /// </param>
    /// <param name="emoji"> The emoji, if found. </param>
    /// <returns>
    ///     <see langword="true"/> if the shortcut is one of Discord's emoticon shortcuts.
    /// </returns>
    public static bool TryGetByShortcut(ReadOnlySpan<char> shortcut, [MaybeNullWhen(false)] out DefaultEmojiInfo emoji)
    {
        return TryGetValue(EmojisByShortcut, shortcut.Trim(), out emoji);
    }

    /// <summary>
    ///     Attempts to parse the specified value into a <see cref="DefaultEmojiInfo"/>.
    /// </summary>
    /// <remarks>
    ///     Supports the following inputs, in order:
    ///     <list type="number">
    ///         <item>
    ///             <term> Emoji </term>
    ///             <description> A default emoji, e.g. <c>🤔</c>. </description>
    ///         </item>
    ///         <item>
    ///             <term> Name </term>
    ///             <description>
    ///                 The name of a default emoji, with or without colons, e.g. <c>:thinking:</c>, <c>thinking</c> or <c>:thumbsup::skin-tone-2:</c>.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term> Shortcut </term>
    ///             <description> An emoticon Discord's client can convert to an emoji, e.g. <c>:D</c>. This is case-sensitive. </description>
    ///         </item>
    ///     </list>
    /// </remarks>
    /// <param name="value"> The value to parse. </param>
    /// <param name="emoji"> The emoji, if parsed. </param>
    /// <returns>
    ///     <see langword="true"/> if the value was parsed.
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> value, [MaybeNullWhen(false)] out DefaultEmojiInfo emoji)
    {
        return TryGetByEmoji(value, out emoji)
            || TryGetByName(value, out emoji)
            || TryGetByShortcut(value, out emoji);
    }

    /// <summary>
    ///     Parses the specified value into a <see cref="DefaultEmojiInfo"/>.
    /// </summary>
    /// <inheritdoc cref="TryParse(ReadOnlySpan{char}, out DefaultEmojiInfo)" path="/remarks"/>
    /// <param name="value"> The value to parse. </param>
    /// <returns>
    ///     The parsed emoji.
    /// </returns>
    /// <exception cref="FormatException">
    ///     The value is not a default emoji, emoji name, or emoticon shortcut.
    /// </exception>
    public static DefaultEmojiInfo Parse(ReadOnlySpan<char> value)
    {
        if (!TryParse(value, out var emoji))
        {
            throw new FormatException("The value is not a default emoji, emoji name, or emoticon shortcut.");
        }

        return emoji;
    }

    private static EmojiMapJsonModel ReadModel()
    {
        using var resource = typeof(DefaultEmojiMap).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"The embedded resource {ResourceName} is missing.");

        using var decompressor = new GZipStream(resource, CompressionMode.Decompress);
        return JsonSerializer.Deserialize(decompressor, EmojiMapJsonContext.Default.EmojiMapJsonModel)
            ?? throw new InvalidDataException($"The embedded resource {ResourceName} is empty.");
    }

    private static Dictionary<int, List<string>> GetShortcutsByEmojiIndex(EmojiShortcutJsonModel[] shortcuts)
    {
        var shortcutsByEmojiIndex = new Dictionary<int, List<string>>();
        foreach (var shortcut in shortcuts)
        {
            if (!shortcutsByEmojiIndex.TryGetValue(shortcut.Emoji, out var emojiShortcuts))
            {
                emojiShortcuts = [];
                shortcutsByEmojiIndex.Add(shortcut.Emoji, emojiShortcuts);
            }

            emojiShortcuts.Add(shortcut.Shortcut);
        }

        return shortcutsByEmojiIndex;
    }

    private static DefaultEmojiInfo CreateEmoji(EmojiJsonModel model, string[] shortcuts)
    {
        DefaultEmojiCategory? category = model.Category != null
            ? Enum.Parse<DefaultEmojiCategory>(model.Category, ignoreCase: true)
            : null;

        return new DefaultEmojiInfo(
            model.Emoji,
            model.Names,
            model.SkinToneNames,
            shortcuts,
            category,
            svgUrl: string.Format(CultureInfo.InvariantCulture, SvgUrlFormat, model.Svg),
            skinTones: Array.ConvertAll(model.SkinTones, Enum.Parse<DefaultEmojiSkinTone>));
    }

    private static bool IsColonWrapped(ReadOnlySpan<char> value)
    {
        return value.Length >= 3 && value[0] == ':' && value[^1] == ':';
    }

    private static bool TryGetValue<TValue>(Dictionary<string, TValue> dictionary, ReadOnlySpan<char> key, [MaybeNullWhen(false)] out TValue value)
    {
#if NET9_0_OR_GREATER
        return dictionary.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(key, out value);
#else
        return dictionary.TryGetValue(key.ToString(), out value);
#endif
    }

    private static string RemoveVariationSelectors(string emoji)
    {
        var variationlessLength = emoji.Length - emoji.AsSpan().Count(VariationSelector16);
        return string.Create(variationlessLength, emoji, static (destination, sourceEmoji) => TryRemoveVariationSelectors(sourceEmoji, destination, out _));
    }

    private static bool TryRemoveVariationSelectors(ReadOnlySpan<char> emoji, Span<char> destination, out int length)
    {
        length = 0;
        foreach (var character in emoji)
        {
            if (character == VariationSelector16)
            {
                continue;
            }

            if (length == destination.Length)
            {
                return false;
            }

            destination[length++] = character;
        }

        return true;
    }
}
