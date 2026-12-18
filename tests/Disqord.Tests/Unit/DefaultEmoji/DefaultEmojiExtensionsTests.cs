using Disqord.Bot;

namespace Disqord.Tests.Unit.DefaultEmoji;

public class DefaultEmojiExtensionsTests
{
    private const string ThinkingFace = "\U0001F914";

    [Test]
    public void TryGetDefaultEmojiInfo_UnicodeEmoji_ReturnsInfo()
    {
        // Arrange
        IEmoji emoji = LocalEmoji.Unicode(ThinkingFace);

        // Act
        var found = emoji.TryGetDefaultEmojiInfo(out var info);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(info!.Names[0], Is.EqualTo("thinking"));
    }

    [Test]
    public void TryGetDefaultEmojiInfo_UnicodeEmojiHoldingName_ReturnsFalse()
    {
        // Arrange
        IEmoji emoji = LocalEmoji.FromString("thinking");

        // Act
        var found = emoji.TryGetDefaultEmojiInfo(out var info);

        // Assert
        Assert.That(found, Is.False);
        Assert.That(info, Is.Null);
    }

    [Test]
    public void TryParse_CustomEmojiWithSurroundingWhitespace_ReturnsLocalCustomEmoji()
    {
        // Act
        var found = LocalEmoji.TryParse(" <:professor:667582610431803437> ", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji, Is.InstanceOf<LocalCustomEmoji>());
        Assert.That(((LocalCustomEmoji) emoji!).Id.Value, Is.EqualTo(new Snowflake(667582610431803437)));
    }

    [Test]
    public void TryParse_DefaultEmojiName_ReturnsLocalEmoji()
    {
        // Act
        var found = LocalEmoji.TryParse("thinking", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji, Is.Not.InstanceOf<LocalCustomEmoji>());
        Assert.That(emoji!.Name.Value, Is.EqualTo(ThinkingFace));
    }

    [Test]
    public void Parse_CustomEmojiName_ThrowsFormatException()
    {
        // Act & Assert
        Assert.That(static () => LocalEmoji.Parse(":professor:"), Throws.TypeOf<FormatException>());
    }
}
