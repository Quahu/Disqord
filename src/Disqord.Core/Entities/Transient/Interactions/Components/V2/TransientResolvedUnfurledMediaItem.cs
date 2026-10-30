using Disqord.Models;

namespace Disqord;

public class TransientResolvedUnfurledMediaItem(ResolvedUnfurledMediaItemJsonModel model)
    : TransientUnfurledMediaItem(model), IResolvedUnfurledMediaItem
{
    public string? ProxyUrl => Model.ProxyUrl;

    public int? Width => Model.Width;

    public int? Height => Model.Height;

    public string? ContentType => Model.ContentType;

    public UnfurledMediaItemLoadingState? LoadingState => Model.LoadingState;

    public IContentScanMetadata? ContentScanMetadata
    {
        get
        {
            if (Model.ContentScanMetadata == null)
            {
                return null;
            }

            return field ??= new TransientContentScanMetadata(Model.ContentScanMetadata);
        }
    }

    public new ResolvedUnfurledMediaItemJsonModel Model => (ResolvedUnfurledMediaItemJsonModel) base.Model;
}
