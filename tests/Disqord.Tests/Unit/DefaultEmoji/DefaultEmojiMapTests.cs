using Disqord.EmojiMap;

namespace Disqord.Tests.Unit.DefaultEmoji;

public class DefaultEmojiMapTests
{
    private const string ThinkingFace = "\U0001F914";

    [Test]
    public void TryGetByName_Alias_ReturnsEmojiWithAllNames()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByName("thinking_face", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo(ThinkingFace));
        Assert.That(emoji.Names, Is.EqualTo(new[]
        {
            "thinking",
            "thinking_face",
        }));
    }

    [Test]
    public void TryGetByName_UppercaseName_ReturnsEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByName(":THINKING:", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo(ThinkingFace));
    }

    [Test]
    public void TryGetByName_SurroundingWhitespace_ReturnsEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByName(" :thinking: ", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo(ThinkingFace));
    }

    [Test]
    public void TryGetByName_SkinToneForm_ReturnsToneVariant()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByName(":thumbsup::skin-tone-2:", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo("\U0001F44D\U0001F3FC"));
        Assert.That(emoji.Names[0], Is.EqualTo("thumbsup_tone2"));
        Assert.That(emoji.SkinTones, Is.EqualTo(new[]
        {
            DefaultEmojiSkinTone.MediumLight,
        }));
        Assert.That(emoji.SkinToneParent!.Names[0], Is.EqualTo("thumbsup"));
    }

    [Test]
    public void TryGetByEmoji_FullyQualifiedFormMissingFromDiscord_ReturnsCanonicalEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByEmoji("\u00A9\uFE0F", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo("\u00A9"));
        Assert.That(emoji.Names[0], Is.EqualTo("copyright"));
    }

    [Test]
    public void TryGetByEmoji_FormWithoutFe0f_ReturnsCanonicalEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByEmoji("\u263A", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo("\u263A\uFE0F"));
        Assert.That(emoji.Names[0], Is.EqualTo("relaxed"));
    }

    [Test]
    public void TryGetByEmoji_MultiToneEmoji_ReturnsBothSkinTones()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByEmoji("\U0001FAF1\U0001F3FB\u200D\U0001FAF2\U0001F3FC", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Names[0], Is.EqualTo("handshake_tone1_tone2"));
        Assert.That(emoji.SkinTones, Is.EqualTo(new[]
        {
            DefaultEmojiSkinTone.Light,
            DefaultEmojiSkinTone.MediumLight,
        }));
        Assert.That(emoji.SkinToneParent!.Names[0], Is.EqualTo("handshake"));
    }

    [Test]
    public void TryGetByEmoji_SurroundingWhitespace_ReturnsEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByEmoji(" " + ThinkingFace + " ", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Emoji, Is.EqualTo(ThinkingFace));
    }

    [Test]
    public void TryGetByShortcut_SurroundingWhitespace_ReturnsEmoji()
    {
        // Act
        var found = DefaultEmojiMap.TryGetByShortcut(" :D ", out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Names[0], Is.EqualTo("smile"));
    }

    [Test]
    public void TryGetByShortcut_UnlistedCaseVariant_ReturnsFalse()
    {
        // Act
        var foundLowercase = DefaultEmojiMap.TryGetByShortcut(":p", out var lowercaseEmoji);
        var foundUppercase = DefaultEmojiMap.TryGetByShortcut(":P", out var uppercaseEmoji);

        // Assert
        Assert.That(foundLowercase, Is.False);
        Assert.That(lowercaseEmoji, Is.Null);
        Assert.That(foundUppercase, Is.True);
        Assert.That(uppercaseEmoji!.Names[0], Is.EqualTo("stuck_out_tongue"));
    }

    [TestCase(":D")]
    [TestCase(":o")]
    [TestCase(":O")]
    public void Shortcuts_EmojiFoundByShortcut_ContainsShortcut(string shortcut)
    {
        // Arrange
        DefaultEmojiMap.TryGetByShortcut(shortcut, out var emoji);

        // Act
        var shortcuts = emoji!.Shortcuts;

        // Assert
        Assert.That(shortcuts, Does.Contain(shortcut));
    }

    [TestCase("thumbsup::skin-tone-1")]
    [TestCase("thumbs_up::skin-tone-1")]
    public void SkinToneNames_EmojiFoundBySkinToneName_ContainsSkinToneName(string skinToneName)
    {
        // Arrange
        DefaultEmojiMap.TryGetByName(skinToneName, out var emoji);

        // Act
        var skinToneNames = emoji!.SkinToneNames;

        // Assert
        Assert.That(skinToneNames, Does.Contain(skinToneName));
    }

    [TestCase(ThinkingFace, "thinking")]
    [TestCase(":thinking:", "thinking")]
    [TestCase(":D", "smile")]
    public void TryParse_EmojiNameOrShortcut_ReturnsEmoji(string value, string expectedName)
    {
        // Act
        var found = DefaultEmojiMap.TryParse(value, out var emoji);

        // Assert
        Assert.That(found, Is.True);
        Assert.That(emoji!.Names[0], Is.EqualTo(expectedName));
    }

    [Test]
    public void TryParse_EmptyInput_ReturnsFalse()
    {
        // Act
        var found = DefaultEmojiMap.TryParse("", out var emoji);

        // Assert
        Assert.That(found, Is.False);
        Assert.That(emoji, Is.Null);
    }

    [Test]
    public void Parse_CustomEmoji_ThrowsFormatException()
    {
        // Act & Assert
        Assert.That(static () => DefaultEmojiMap.Parse("<:professor:667582610431803437>"), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void Emojis_SkinToneVariants_PointBackToParent()
    {
        // Arrange
        var emojis = DefaultEmojiMap.Emojis;

        // Act & Assert
        Assert.That(emojis.Any(static emoji => emoji.SkinToneVariants.Count > 0), Is.True);
        foreach (var emoji in emojis)
        {
            foreach (var variant in emoji.SkinToneVariants)
            {
                Assert.That(variant.SkinToneParent, Is.SameAs(emoji), variant.Names[0]);
            }

            if (emoji.SkinToneParent != null)
            {
                Assert.That(emoji.SkinToneParent.SkinToneVariants, Does.Contain(emoji), emoji.Names[0]);
            }
        }
    }

    [Test]
    public void Emojis_CategorizedEmojis_AreGroupedInCategoryOrder()
    {
        // Arrange
        var emojis = DefaultEmojiMap.Emojis;
        var pickerEmojiCount = 0;
        while (pickerEmojiCount < emojis.Count && emojis[pickerEmojiCount].Category != null && emojis[pickerEmojiCount].SkinToneParent == null)
        {
            pickerEmojiCount++;
        }

        // Act
        var pickerCategories = emojis.Take(pickerEmojiCount).Select(static emoji => emoji.Category!.Value).ToArray();
        var laterPickerEmojis = emojis.Skip(pickerEmojiCount).Where(static emoji => emoji.Category != null && emoji.SkinToneParent == null).ToArray();

        // Assert
        Assert.That(pickerCategories, Is.Ordered);
        Assert.That(pickerCategories.Distinct(), Is.EquivalentTo(Enum.GetValues<DefaultEmojiCategory>()));
        Assert.That(laterPickerEmojis, Is.Empty);
    }
}
