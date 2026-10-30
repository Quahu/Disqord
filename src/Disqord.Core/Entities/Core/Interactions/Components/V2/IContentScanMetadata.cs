namespace Disqord;

/// <summary>
///     Represents the results of Discord's content scanning of a media item.
/// </summary>
public interface IContentScanMetadata
{
    /// <summary>
    ///     Gets the content scanning flags of the media item.
    /// </summary>
    ContentScanMetadataFlags Flags { get; }
}
