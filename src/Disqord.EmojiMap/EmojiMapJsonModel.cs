using System;

namespace Disqord.EmojiMap;

internal sealed class EmojiMapJsonModel
{
    public required int DiscordBuildNumber { get; init; }

    public required DateTimeOffset GeneratedAt { get; init; }

    public required string TwemojiVersion { get; init; }

    public required EmojiJsonModel[] Emojis { get; init; }

    public required EmojiShortcutJsonModel[] Shortcuts { get; init; }
}
