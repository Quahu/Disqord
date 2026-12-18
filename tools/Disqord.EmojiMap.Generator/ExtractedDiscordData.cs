using System.Collections.Generic;

namespace Disqord.EmojiMap.Generator;

internal sealed class ExtractedDiscordData(
    int buildNumber,
    string twemojiVersion,
    DiscordEmojiDataJsonModel emojiData,
    IReadOnlyDictionary<long, string> svgHashesByModuleId,
    OrderedDictionary<string, string> shortcutNames,
    IReadOnlyDictionary<string, long> svgModuleIdsByCodepointKey)
{
    public int BuildNumber { get; } = buildNumber;

    public string TwemojiVersion { get; } = twemojiVersion;

    public DiscordEmojiDataJsonModel EmojiData { get; } = emojiData;

    public IReadOnlyDictionary<long, string> SvgHashesByModuleId { get; } = svgHashesByModuleId;

    public OrderedDictionary<string, string> ShortcutNames { get; } = shortcutNames;

    public IReadOnlyDictionary<string, long> SvgModuleIdsByCodepointKey { get; } = svgModuleIdsByCodepointKey;
}
