namespace Disqord.Tests.Unit.Emoji;

public class LocalCustomEmojiTests
{
    [Test]
    public void Parse_NameWithoutId_ThrowsFormatException()
    {
        // Act & Assert
        Assert.That(static () => LocalCustomEmoji.Parse(":professor:"), Throws.TypeOf<FormatException>());
    }
}
