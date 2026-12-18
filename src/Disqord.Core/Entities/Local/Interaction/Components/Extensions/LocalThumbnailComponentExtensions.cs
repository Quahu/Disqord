namespace Disqord;

public static class LocalThumbnailComponentExtensions
{
    public static TThumbnailComponent WithSize<TThumbnailComponent>(this TThumbnailComponent thumbnailComponent, ThumbnailComponentSize size)
        where TThumbnailComponent : LocalThumbnailComponent
    {
        thumbnailComponent.Size = size;
        return thumbnailComponent;
    }
}
