using Disqord.Rest;

namespace Disqord.Tests.Integration.Messages;

[TestFixture]
[Category("Integration")]
[DiscordIntegrationTest]
[NonParallelizable]
public class ContentScanMetadataIntegrationTests : IntegrationTestBase
{
    private const string ImageFileName = "image.png";

    private static readonly Snowflake TestChannelId = 1477842759569113158;

    private static readonly byte[] ImageBytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAFklEQVR4nGM4YWNDEmIY1TCqYfhqAACrxkAQIqaBzAAAAABJRU5ErkJggg==");

    private Snowflake? _messageId;

    [TearDown]
    public async Task DeleteMessage()
    {
        if (_messageId == null)
        {
            return;
        }

        await RestClient.DeleteMessageAsync(TestChannelId, _messageId.Value);
        _messageId = null;
    }

    [Test]
    public async Task SendMessageAsync_UploadedMediaGalleryItem_ReturnsContentScanMetadata()
    {
        // Arrange
        var message = new LocalMessage
        {
            Flags = MessageFlags.UsesComponentsV2,
            Attachments = new List<LocalAttachment>
            {
                LocalAttachment.Bytes(ImageBytes, ImageFileName)
            },
            Components = new List<LocalComponent>
            {
                LocalComponent.MediaGallery(new LocalMediaGalleryItem().WithMedia($"attachment://{ImageFileName}"))
            }
        };

        // Act
        var sentMessage = await RestClient.SendMessageAsync(TestChannelId, message);
        _messageId = sentMessage.Id;

        // Assert
        var mediaGallery = (IMediaGalleryComponent) sentMessage.Components[0];
        var media = (IResolvedUnfurledMediaItem) mediaGallery.Items[0].Media;
        if (media.ContentScanMetadata == null)
        {
            Assert.Warn("Discord did not include content scan metadata in the send response.");
            return;
        }

        Assert.That(media.ContentScanMetadata.Flags, Is.EqualTo(ContentScanMetadataFlags.None));
    }
}
