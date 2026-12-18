using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Disqord.EmojiMap.Generator;

internal static class EmojiMapBuilder
{
    private const string VariationSelector16 = "\uFE0F";
    private const char ZeroWidthJoiner = '\u200D';
    private const string SkinToneNameSeparator = "::skin-tone-";
    private const int LightSkinToneModifier = 0x1F3FB;
    private const int DarkSkinToneModifier = 0x1F3FF;

    private static readonly string[] CategoryKeys =
    [
        "people",
        "nature",
        "food",
        "activity",
        "travel",
        "objects",
        "symbols",
        "flags",
    ];

    private static readonly Dictionary<string, string> SkinTonesByDiversityCode = new(StringComparer.Ordinal)
    {
        ["1f3fb"] = "Light",
        ["1f3fc"] = "MediumLight",
        ["1f3fd"] = "Medium",
        ["1f3fe"] = "MediumDark",
        ["1f3ff"] = "Dark",
    };

    public static EmojiMapJsonModel Build(ExtractedDiscordData extractedData, DateTimeOffset generatedAt)
    {
        var emojiData = extractedData.EmojiData;
        var emojis = emojiData.Emojis;

        CheckEveryEmojiHasNames(emojis);

        var categories = GetCategories(emojiData);
        var skinToneNames = GetSkinToneNames(emojiData);

        CheckNamesAreDistinctIgnoringCase(emojis, skinToneNames);
        CheckEmojiMatching(emojiData);

        var svgHashes = GetSvgHashes(extractedData);

        var emojiModels = new EmojiJsonModel[emojis.Length];
        for (var index = 0; index < emojis.Length; index++)
        {
            var emoji = emojis[index];
            emojiModels[index] = new EmojiJsonModel
            {
                Emoji = emoji.Surrogates,
                Names = emoji.Names,
                SkinToneNames = [.. skinToneNames[index]],
                Category = categories[index],
                Svg = svgHashes[index],
                SkinTones = GetSkinTones(emoji),
                Variants = emoji.DiversityChildren,
            };
        }

        return new EmojiMapJsonModel
        {
            DiscordBuildNumber = extractedData.BuildNumber,
            GeneratedAt = generatedAt,
            TwemojiVersion = extractedData.TwemojiVersion,
            Emojis = emojiModels,
            Shortcuts = GetShortcuts(extractedData),
        };
    }

    private static void CheckEveryEmojiHasNames(DiscordEmojiJsonModel[] emojis)
    {
        foreach (var emoji in emojis)
        {
            if (emoji.Names.Length == 0)
            {
                throw new InvalidDataException($"The emoji {DescribeCodepoints(emoji.Surrogates)} has no names.");
            }
        }
    }

    private static string?[] GetCategories(DiscordEmojiDataJsonModel emojiData)
    {
        var emojis = emojiData.Emojis;
        var categories = new string?[emojis.Length];
        foreach (var (category, range) in emojiData.EmojisByCategory)
        {
            if (!CategoryKeys.Contains(category))
            {
                throw new InvalidDataException($"'{category}' is not one of the known categories ({string.Join(", ", CategoryKeys)}).");
            }

            if (range is not [var start, var end] || start < 0 || end < start || end > emojis.Length)
            {
                throw new InvalidDataException($"The category '{category}' does not have a valid [start, end) range.");
            }

            for (var index = start; index < end; index++)
            {
                if (categories[index] != null)
                {
                    throw new InvalidDataException($"'{emojis[index].Names[0]}' is in both '{categories[index]}' and '{category}'.");
                }

                categories[index] = category;
            }
        }

        var parentIndices = GetParentIndices(emojis);
        for (var index = 0; index < emojis.Length; index++)
        {
            var parentIndex = parentIndices[index];
            if (categories[index] == null && parentIndex != -1)
            {
                categories[index] = categories[parentIndex];
            }

            if (categories[index] == null && !IsSkinToneModifier(emojis[index].Surrogates))
            {
                throw new InvalidDataException($"'{emojis[index].Names[0]}' has no category and is neither a skin-tone variant nor a skin-tone modifier.");
            }
        }

        return categories;
    }

    private static int[] GetParentIndices(DiscordEmojiJsonModel[] emojis)
    {
        var parentIndices = Enumerable.Repeat(-1, emojis.Length).ToArray();
        for (var parentIndex = 0; parentIndex < emojis.Length; parentIndex++)
        {
            foreach (var childIndex in emojis[parentIndex].DiversityChildren)
            {
                if (childIndex < 0 || childIndex >= emojis.Length)
                {
                    throw new InvalidDataException($"'{emojis[parentIndex].Names[0]}' lists the variant {childIndex}, which does not exist.");
                }

                if (parentIndices[childIndex] != -1)
                {
                    throw new InvalidDataException($"'{emojis[childIndex].Names[0]}' is a variant of both '{emojis[parentIndices[childIndex]].Names[0]}' and '{emojis[parentIndex].Names[0]}'.");
                }

                parentIndices[childIndex] = parentIndex;
            }
        }

        return parentIndices;
    }

    private static bool IsSkinToneModifier(string emoji)
    {
        var runes = emoji.EnumerateRunes();
        if (!runes.MoveNext())
        {
            return false;
        }

        var rune = runes.Current;
        return rune.Value is >= LightSkinToneModifier and <= DarkSkinToneModifier && !runes.MoveNext();
    }

    private static List<string>[] GetSkinToneNames(DiscordEmojiDataJsonModel emojiData)
    {
        var emojis = emojiData.Emojis;
        var indicesByName = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < emojis.Length; index++)
        {
            foreach (var name in emojis[index].Names)
            {
                if (!indicesByName.TryAdd(name, index))
                {
                    throw new InvalidDataException($"'{name}' names both '{emojis[indicesByName[name]].Names[0]}' and '{emojis[index].Names[0]}'.");
                }
            }
        }

        var skinToneNames = new List<string>[emojis.Length];
        for (var index = 0; index < emojis.Length; index++)
        {
            skinToneNames[index] = [];
        }

        foreach (var (name, index) in emojiData.NameToEmoji)
        {
            if (index < 0 || index >= emojis.Length)
            {
                throw new InvalidDataException($"nameToEmoji maps '{name}' to the emoji {index}, which does not exist.");
            }

            if (indicesByName.TryGetValue(name, out var namedIndex))
            {
                if (namedIndex != index)
                {
                    throw new InvalidDataException($"nameToEmoji maps '{name}' to '{emojis[index].Names[0]}', but it names '{emojis[namedIndex].Names[0]}'.");
                }

                continue;
            }

            if (!name.Contains(SkinToneNameSeparator, StringComparison.Ordinal))
            {
                throw new InvalidDataException($"nameToEmoji has '{name}', which is neither an emoji name nor a name{SkinToneNameSeparator}N form.");
            }

            skinToneNames[index].Add(name);
        }

        return skinToneNames;
    }

    private static void CheckNamesAreDistinctIgnoringCase(DiscordEmojiJsonModel[] emojis, List<string>[] skinToneNames)
    {
        var namesIgnoringCase = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var names = emojis.SelectMany(static emoji => emoji.Names).Concat(skinToneNames.SelectMany(static names => names));
        foreach (var name in names)
        {
            if (!namesIgnoringCase.TryAdd(name, name))
            {
                throw new InvalidDataException($"'{namesIgnoringCase[name]}' and '{name}' are equal ignoring case.");
            }
        }
    }

    private static void CheckEmojiMatching(DiscordEmojiDataJsonModel emojiData)
    {
        var emojis = emojiData.Emojis;
        var indicesByMatchingKey = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < emojis.Length; index++)
        {
            var matchingKey = RemoveVariationSelectors(emojis[index].Surrogates);
            if (matchingKey.Length == 0)
            {
                throw new InvalidDataException($"'{emojis[index].Names[0]}' is empty once U+FE0F is removed.");
            }

            if (!indicesByMatchingKey.TryAdd(matchingKey, index))
            {
                throw new InvalidDataException($"'{emojis[indicesByMatchingKey[matchingKey]].Names[0]}' and '{emojis[index].Names[0]}' are equal once U+FE0F is removed.");
            }
        }

        foreach (var (surrogates, index) in emojiData.SurrogateToEmoji)
        {
            if (index < 0 || index >= emojis.Length)
            {
                throw new InvalidDataException($"surrogateToEmoji maps {DescribeCodepoints(surrogates)} to the emoji {index}, which does not exist.");
            }

            var matchesEmoji = indicesByMatchingKey.TryGetValue(RemoveVariationSelectors(surrogates), out var matchedIndex) && matchedIndex == index;
            if (!matchesEmoji)
            {
                throw new InvalidDataException($"surrogateToEmoji maps {DescribeCodepoints(surrogates)} to '{emojis[index].Names[0]}', which it does not match once U+FE0F is removed.");
            }
        }
    }

    private static string[] GetSvgHashes(ExtractedDiscordData extractedData)
    {
        var emojis = extractedData.EmojiData.Emojis;
        var svgHashes = new string[emojis.Length];
        var unresolved = new List<string>();
        for (var index = 0; index < emojis.Length; index++)
        {
            var codepointKey = GetCodepointKey(emojis[index].Surrogates);
            var isResolved = extractedData.SvgModuleIdsByCodepointKey.TryGetValue(codepointKey, out var moduleId) && extractedData.SvgHashesByModuleId.TryGetValue(moduleId, out svgHashes[index]!);
            if (!isResolved)
            {
                unresolved.Add($"'{emojis[index].Names[0]}' ({codepointKey}.svg)");
            }
        }

        if (unresolved.Count > 0)
        {
            throw new InvalidDataException($"{unresolved.Count} emoji have no SVG: {string.Join(", ", unresolved)}.");
        }

        return svgHashes;
    }

    private static string[] GetSkinTones(DiscordEmojiJsonModel emoji)
    {
        var skinTones = new string[emoji.Diversity.Length];
        for (var index = 0; index < skinTones.Length; index++)
        {
            var diversityCode = emoji.Diversity[index];
            if (!SkinTonesByDiversityCode.TryGetValue(diversityCode, out var skinTone))
            {
                throw new InvalidDataException($"'{emoji.Names[0]}' has the diversity code {diversityCode}, which is outside 1f3fb to 1f3ff.");
            }

            skinTones[index] = skinTone;
        }

        return skinTones;
    }

    private static EmojiShortcutJsonModel[] GetShortcuts(ExtractedDiscordData extractedData)
    {
        var nameToEmoji = extractedData.EmojiData.NameToEmoji;
        var shortcutNames = extractedData.ShortcutNames;
        var shortcuts = new EmojiShortcutJsonModel[shortcutNames.Count];
        for (var index = 0; index < shortcuts.Length; index++)
        {
            var (shortcut, name) = shortcutNames.GetAt(index);
            if (!nameToEmoji.TryGetValue(name, out var emojiIndex))
            {
                throw new InvalidDataException($"The shortcut '{shortcut}' points to '{name}', which is not in nameToEmoji.");
            }

            shortcuts[index] = new EmojiShortcutJsonModel
            {
                Shortcut = shortcut,
                Emoji = emojiIndex,
            };
        }

        return shortcuts;
    }

    private static string GetCodepointKey(string emoji)
    {
        var keepsVariationSelectors = emoji.Contains(ZeroWidthJoiner);
        var builder = new StringBuilder();
        foreach (var rune in emoji.EnumerateRunes())
        {
            if (rune.Value == VariationSelector16[0] && !keepsVariationSelectors)
            {
                continue;
            }

            if (builder.Length > 0)
            {
                builder.Append('-');
            }

            builder.Append(rune.Value.ToString("x", CultureInfo.InvariantCulture));
        }

        return builder.ToString();
    }

    private static string RemoveVariationSelectors(string emoji)
    {
        return emoji.Replace(VariationSelector16, string.Empty, StringComparison.Ordinal);
    }

    private static string DescribeCodepoints(string text)
    {
        return string.Join(' ', text.EnumerateRunes().Select(static rune => $"U+{rune.Value:X4}"));
    }
}
