using System.Text.Json.Serialization;

namespace Disqord.EmojiMap;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(EmojiMapJsonModel))]
internal sealed partial class EmojiMapJsonContext : JsonSerializerContext;
