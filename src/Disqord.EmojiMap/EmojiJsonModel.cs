namespace Disqord.EmojiMap;

internal sealed class EmojiJsonModel
{
    public required string Emoji { get; init; }

    public required string[] Names { get; init; }

    public required string[] SkinToneNames { get; init; }

    public required string? Category { get; init; }

    public required string Svg { get; init; }

    public required string[] SkinTones { get; init; }

    public required int[] Variants { get; init; }
}
