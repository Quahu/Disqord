namespace Disqord.AuditLogs;

public interface IRolesReorderedAuditLog : IAuditLog
{
    /// <summary>
    ///     Gets the amount of role position updates.
    /// </summary>
    int Count { get; }
}
