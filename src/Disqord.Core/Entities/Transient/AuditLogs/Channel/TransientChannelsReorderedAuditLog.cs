using Disqord.Models;

namespace Disqord.AuditLogs;

public class TransientChannelsReorderedAuditLog : TransientAuditLog, IChannelsReorderedAuditLog
{
    /// <inheritdoc/>
    public int Count => Model.Options.Value.Count.Value;

    public TransientChannelsReorderedAuditLog(IClient client, Snowflake guildId, AuditLogJsonModel? auditLogJsonModel, AuditLogEntryJsonModel model)
        : base(client, guildId, auditLogJsonModel, model)
    { }
}
