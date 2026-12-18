namespace Disqord.EmojiMap.Generator;

internal sealed class DiscordEmojiJsonModel
{
    public required string[] Names { get; init; }

    public required string Surrogates { get; init; }

    public string[] Diversity { get; init; } = [];

    public int[] DiversityChildren { get; init; } = [];
}
