using System;
using System.Threading.Tasks;
using Qmmands;

namespace Disqord.Bot.Commands.Parsers;

/// <summary>
///     Represents type parsing for the <see cref="IEmoji"/> type.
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
///             <description> A default emoji, e.g. <c>🤔</c>, parsed as a <see cref="LocalEmoji"/>. </description>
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
public class EmojiTypeParser : DiscordTypeParser<IEmoji>
{
    /// <inheritdoc/>
    public override ValueTask<ITypeParserResult<IEmoji>> ParseAsync(IDiscordCommandContext context, IParameter parameter, ReadOnlyMemory<char> value)
    {
        if (LocalEmoji.TryParse(value.Span, out var emoji))
        {
            return Success(emoji);
        }

        return Failure("Invalid emoji.");
    }
}
