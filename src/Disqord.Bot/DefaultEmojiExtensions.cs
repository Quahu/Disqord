using System;
using System.Diagnostics.CodeAnalysis;
using Disqord.EmojiMap;

namespace Disqord.Bot;

/// <summary>
///     Provides extensions for using <see cref="DefaultEmojiInfo"/> with Disqord's emoji types.
/// </summary>
/// <seealso cref="DefaultEmojiMap"/>
public static class DefaultEmojiExtensions
{
    extension(DefaultEmojiInfo info)
    {
        /// <summary>
        ///     Creates a <see cref="LocalEmoji"/> for this emoji.
        /// </summary>
        /// <returns>
        ///     A new <see cref="LocalEmoji"/> instance.
        /// </returns>
        public LocalEmoji ToLocalEmoji()
        {
            return LocalEmoji.Unicode(info.Emoji);
        }
    }

    extension(IEmoji emoji)
    {
        /// <summary>
        ///     Gets the <see cref="DefaultEmojiInfo"/> for this emoji.
        ///     For custom emoji this returns <see langword="false"/>.
        /// </summary>
        /// <remarks>
        ///     Variation selector 16 (U+FE0F) is ignored,
        ///     so the info's <see cref="DefaultEmojiInfo.Emoji"/> can differ from this emoji's <see cref="IPossiblyNamableEntity.Name"/>.
        /// </remarks>
        /// <param name="info"> The default emoji info, if found. </param>
        /// <returns>
        ///     <see langword="true"/> if this is one of Discord's default emoji.
        /// </returns>
        /// <seealso cref="DefaultEmojiMap"/>
        public bool TryGetDefaultEmojiInfo([MaybeNullWhen(false)] out DefaultEmojiInfo info)
        {
            if (emoji is ICustomEmoji || emoji.Name == null)
            {
                info = null;
                return false;
            }

            return DefaultEmojiMap.TryGetByEmoji(emoji.Name, out info);
        }
    }

    extension(LocalEmoji)
    {
        /// <summary>
        ///     Attempts to parse the specified value into a <see cref="LocalEmoji"/>.
        /// </summary>
        /// <remarks>
        ///     Supports the following inputs, in order:
        ///     <list type="number">
        ///         <item>
        ///             <term> Custom emoji </term>
        ///             <description> A custom emoji, e.g. <c>&lt;:professor:667582610431803437&gt;</c>, parsed as a <see cref="LocalCustomEmoji"/>. </description>
        ///         </item>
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
        /// <seealso cref="DefaultEmojiMap"/>
        public static bool TryParse(ReadOnlySpan<char> value, [MaybeNullWhen(false)] out LocalEmoji emoji)
        {
            value = value.Trim();

            if (LocalCustomEmoji.TryParse(value, out var customEmoji))
            {
                emoji = customEmoji;
                return true;
            }

            if (DefaultEmojiMap.TryParse(value, out var info))
            {
                emoji = info.ToLocalEmoji();
                return true;
            }

            emoji = null;
            return false;
        }

        /// <summary>
        ///     Parses the specified value into a <see cref="LocalEmoji"/>.
        /// </summary>
        /// <inheritdoc cref="DefaultEmojiExtensions.extension(LocalEmoji).TryParse(ReadOnlySpan{char}, out LocalEmoji)" path="/remarks"/>
        /// <param name="value"> The value to parse. </param>
        /// <returns>
        ///     The parsed emoji.
        /// </returns>
        /// <exception cref="FormatException">
        ///     The value is not a custom emoji, default emoji, emoji name, or emoticon shortcut.
        /// </exception>
        /// <seealso cref="DefaultEmojiMap"/>
        public static LocalEmoji Parse(ReadOnlySpan<char> value)
        {
            if (!LocalEmoji.TryParse(value, out var emoji))
            {
                throw new FormatException("The value is not a custom emoji, default emoji, emoji name, or emoticon shortcut.");
            }

            return emoji;
        }
    }
}
