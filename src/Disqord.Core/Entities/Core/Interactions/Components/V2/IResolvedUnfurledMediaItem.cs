namespace Disqord;

public interface IResolvedUnfurledMediaItem : IUnfurledMediaItem
{
    string? ProxyUrl { get; }

    int? Width { get; }

    int? Height { get; }

    string? ContentType { get; }

    UnfurledMediaItemLoadingState? LoadingState { get; }

    /// <summary>
    ///     Gets the results of Discord's content scanning of this media item.
    ///     Returns <see langword="null"/> if the media item has not been scanned.
    /// </summary>
    IContentScanMetadata? ContentScanMetadata { get; }
}
