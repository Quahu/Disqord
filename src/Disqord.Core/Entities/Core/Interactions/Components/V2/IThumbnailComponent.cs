namespace Disqord;

public interface IThumbnailComponent : IComponent, IComponentMediaItem
{
    /// <summary>
    ///     Gets the size of this thumbnail.
    /// </summary>
    ThumbnailComponentSize Size { get; }
}
