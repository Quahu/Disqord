using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Disqord.EmojiMap.Generator;

internal static class EmojiMapFile
{
    private const string DiscordBuildNumberPropertyName = "discordBuildNumber";
    private const string GeneratedAtPropertyName = "generatedAt";

    private static readonly JsonSerializerOptions SerializerOptions = new(EmojiMapJsonContext.Default.Options)
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static bool Write(string path, EmojiMapJsonModel emojiMap)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(emojiMap, SerializerOptions);
        if (File.Exists(path) && JsonNode.DeepEquals(ReadData(path), ReadData(json)))
        {
            return false;
        }

        File.WriteAllBytes(path, json);
        return true;
    }

    private static JsonObject ReadData(string path)
    {
        using var stream = File.OpenRead(path);
        return RemoveGenerationInfo(JsonNode.Parse(stream));
    }

    private static JsonObject ReadData(byte[] json)
    {
        return RemoveGenerationInfo(JsonNode.Parse(json));
    }

    private static JsonObject RemoveGenerationInfo(JsonNode? root)
    {
        var data = root?.AsObject() ?? throw new InvalidDataException("The emoji map JSON is null.");
        data.Remove(DiscordBuildNumberPropertyName);
        data.Remove(GeneratedAtPropertyName);
        return data;
    }
}
