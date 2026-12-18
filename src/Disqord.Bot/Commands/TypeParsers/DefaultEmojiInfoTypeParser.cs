using System;
using System.Threading.Tasks;
using Disqord.EmojiMap;
using Qmmands;

namespace Disqord.Bot.Commands.Parsers;

/// <summary>
///     Represents type parsing for the <see cref="DefaultEmojiInfo"/> type via <see cref="DefaultEmojiMap.TryParse(ReadOnlySpan{char}, out DefaultEmojiInfo)"/>.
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
public class DefaultEmojiInfoTypeParser : DiscordTypeParser<DefaultEmojiInfo>
{
    /// <inheritdoc/>
    public override ValueTask<ITypeParserResult<DefaultEmojiInfo>> ParseAsync(IDiscordCommandContext context, IParameter parameter, ReadOnlyMemory<char> value)
    {
        if (DefaultEmojiMap.TryParse(value.Span, out var emoji))
        {
            return Success(emoji);
        }

        return Failure("Invalid emoji.");
    }
}
