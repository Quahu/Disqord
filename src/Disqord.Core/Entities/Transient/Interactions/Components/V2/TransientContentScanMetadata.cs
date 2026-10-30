using Disqord.Models;

namespace Disqord;

public class TransientContentScanMetadata(ContentScanMetadataJsonModel model)
    : TransientEntity<ContentScanMetadataJsonModel>(model), IContentScanMetadata
{
    public ContentScanMetadataFlags Flags => Model.Flags;
}
