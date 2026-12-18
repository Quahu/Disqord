using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Disqord.EmojiMap.Generator;

internal static class Program
{
    private const string SolutionFileName = "Disqord.slnx";
    private const string UserAgent = "Disqord.EmojiMap.Generator";
    private static readonly Uri DiscordBaseAddress = new("https://discord.com/");

    public static async Task Main()
    {
        var repositoryRoot = FindRepositoryRoot();
        var outputPath = Path.Combine(repositoryRoot, "src", "Disqord.EmojiMap", "Data", "emoji-map.json");
        var displayPath = Path.GetRelativePath(repositoryRoot, outputPath);

        ExtractedDiscordData extractedData;
        using (var client = new HttpClient())
        {
            client.BaseAddress = DiscordBaseAddress;
            client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            extractedData = await DiscordClientExtractor.ExtractAsync(client);
        }

        var emojiMap = EmojiMapBuilder.Build(extractedData, DateTimeOffset.UtcNow);
        if (EmojiMapFile.Write(outputPath, emojiMap))
        {
            Console.WriteLine($"Updated {displayPath} from Discord build {emojiMap.DiscordBuildNumber}: {emojiMap.Emojis.Length} emoji, {emojiMap.Shortcuts.Length} shortcuts.");
        }
        else
        {
            Console.WriteLine($"{displayPath} is already up to date with Discord build {emojiMap.DiscordBuildNumber}.");
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException($"No {SolutionFileName} found above {AppContext.BaseDirectory}.");
    }
}
