using System;

namespace Disqord;

[Flags]
public enum ContentScanMetadataFlags
{
    /// <summary>
    ///     The media has no flags.
    /// </summary>
    None = 0,

    /// <summary>
    ///     The media was flagged as explicit by Discord's content scanning.
    /// </summary>
    ExplicitContent = 1 << 0,

    /// <summary>
    ///     The media was flagged as gore by Discord's content scanning.
    /// </summary>
    GoreContent = 1 << 1,

    /// <summary>
    ///     The media was flagged as self-harm by Discord's content scanning.
    /// </summary>
    SelfHarmContent = 1 << 2
}
