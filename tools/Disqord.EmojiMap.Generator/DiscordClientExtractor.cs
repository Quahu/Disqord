using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Disqord.EmojiMap.Generator;

internal static partial class DiscordClientExtractor
{
    private const string JavaScriptStringBodyPattern = @"[^'\\]*(?:\\.[^'\\]*)*";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
    };

    public static async Task<ExtractedDiscordData> ExtractAsync(HttpClient client)
    {
        var appPage = await client.GetStringAsync("app");
        var emojiScript = await client.GetStringAsync($"assets/{ReadSingleMatch(EmojiScriptRegex(), appPage)}");
        var webScript = await client.GetStringAsync($"assets/{ReadSingleMatch(WebScriptRegex(), appPage)}");

        return new ExtractedDiscordData(
            int.Parse(ReadSingleMatch(BuildNumberRegex(), appPage), NumberStyles.None, CultureInfo.InvariantCulture),
            ReadSingleMatch(TwemojiVersionRegex(), emojiScript),
            ReadJsonParseArgument<DiscordEmojiDataJsonModel>(EmojiDataRegex(), emojiScript),
            ReadSvgHashesByModuleId(emojiScript),
            ReadJsonParseArgument<OrderedDictionary<string, string>>(ShortcutsRegex(), webScript),
            ReadSvgModuleIdsByCodepointKey(webScript));
    }

    private static string ReadSingleMatch(Regex regex, string text)
    {
        var values = regex.Matches(text)
            .Select(static match => match.Groups[1].Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (values.Length != 1)
        {
            throw new InvalidDataException($"Expected one distinct match of {regex}, found {values.Length}.");
        }

        return values[0];
    }

    private static T ReadJsonParseArgument<T>(Regex regex, string script)
    {
        var json = Regex.Unescape(ReadSingleMatch(regex, script));
        return JsonSerializer.Deserialize<T>(json, SerializerOptions) ?? throw new InvalidDataException($"The JSON.parse argument matched by {regex} is null.");
    }

    private static Dictionary<long, string> ReadSvgHashesByModuleId(string script)
    {
        var hashesByModuleId = new Dictionary<long, string>();
        foreach (Match match in SvgAssetModuleRegex().Matches(script))
        {
            var moduleId = ParseModuleId(match.Groups["id"].Value);
            var hash = match.Groups["hash"].Value;
            if (!hashesByModuleId.TryAdd(moduleId, hash) && hashesByModuleId[moduleId] != hash)
            {
                throw new InvalidDataException($"Module {moduleId} maps to both {hashesByModuleId[moduleId]}.svg and {hash}.svg.");
            }
        }

        if (hashesByModuleId.Count == 0)
        {
            throw new InvalidDataException($"No match of {SvgAssetModuleRegex()}.");
        }

        return hashesByModuleId;
    }

    private static Dictionary<string, long> ReadSvgModuleIdsByCodepointKey(string script)
    {
        var json = ReadSingleMatch(SvgCodepointMapRegex(), script);
        var moduleIdsBySvgPath = JsonSerializer.Deserialize<Dictionary<string, string>>(json, SerializerOptions) ?? throw new InvalidDataException($"The object matched by {SvgCodepointMapRegex()} is null.");

        return moduleIdsBySvgPath.ToDictionary(
            static pair => Path.GetFileNameWithoutExtension(pair.Key),
            static pair => ParseModuleId(pair.Value),
            StringComparer.Ordinal);
    }

    private static long ParseModuleId(string text)
    {
        return long.Parse(text, NumberStyles.AllowExponent, CultureInfo.InvariantCulture);
    }

    [GeneratedRegex("\"BUILD_NUMBER\":\"([0-9]+)\"")]
    private static partial Regex BuildNumberRegex();

    [GeneratedRegex(@"/assets/(web\.[0-9a-f]+\.js)""")]
    private static partial Regex WebScriptRegex();

    [GeneratedRegex(@"/assets/(vnd-emoji\.[0-9a-f]+\.js)""")]
    private static partial Regex EmojiScriptRegex();

    [GeneratedRegex(@"jdecked/twemoji@([0-9]+(?:\.[0-9]+)*)/")]
    private static partial Regex TwemojiVersionRegex();

    [GeneratedRegex(@"JSON\.parse\('(\{""emojis"":" + JavaScriptStringBodyPattern + @")'\)")]
    private static partial Regex EmojiDataRegex();

    [GeneratedRegex(@"JSON\.parse\('(\{" + JavaScriptStringBodyPattern + @"""8-\)"":""sunglasses""" + JavaScriptStringBodyPattern + @")'\)")]
    private static partial Regex ShortcutsRegex();

    [GeneratedRegex(@"[,{](?<id>[0-9]+(?:e[0-9]+)?)\((?<parameter>\w+)\)\{\k<parameter>\.exports=""/assets/(?<hash>[0-9a-f]+)\.svg""\}")]
    private static partial Regex SvgAssetModuleRegex();

    [GeneratedRegex(@"(\{""\./[0-9a-f]+(?:-[0-9a-f]+)*\.svg"":[^}]*\})")]
    private static partial Regex SvgCodepointMapRegex();
}
