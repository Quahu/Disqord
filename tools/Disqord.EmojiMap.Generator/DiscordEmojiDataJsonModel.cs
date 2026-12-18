using System.Collections.Generic;

namespace Disqord.EmojiMap.Generator;

internal sealed class DiscordEmojiDataJsonModel
{
    public required DiscordEmojiJsonModel[] Emojis { get; init; }

    public required OrderedDictionary<string, int[]> EmojisByCategory { get; init; }

    public required OrderedDictionary<string, int> NameToEmoji { get; init; }

    public required OrderedDictionary<string, int> SurrogateToEmoji { get; init; }
}
