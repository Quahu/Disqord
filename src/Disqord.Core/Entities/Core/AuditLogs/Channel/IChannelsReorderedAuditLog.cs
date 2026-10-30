namespace Disqord.AuditLogs;

public interface IChannelsReorderedAuditLog : IAuditLog
{
    /// <summary>
    ///     Gets the amount of channel position updates.
    /// </summary>
    int Count { get; }
}
