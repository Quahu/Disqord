using System;

namespace Disqord;

[Flags]
public enum EmbedFlags
{
    /// <summary>
    ///     The embed has no flags.
    /// </summary>
    None = 0,

    /// <summary>
    ///     The embed's media was flagged as explicit by Discord's content scanning.
    /// </summary>
    ContainsExplicitContent = 1 << 4,

    /// <summary>
    ///     The embed is a fallback for a reply to an activity card.
    /// </summary>
    ContentInventoryEntry = 1 << 5,

    /// <summary>
    ///     The embed's media was flagged as gore by Discord's content scanning.
    /// </summary>
    ContainsGoreContent = 1 << 6,

    /// <summary>
    ///     The embed's media was flagged as self-harm by Discord's content scanning.
    /// </summary>
    ContainsSelfHarmContent = 1 << 7
}
