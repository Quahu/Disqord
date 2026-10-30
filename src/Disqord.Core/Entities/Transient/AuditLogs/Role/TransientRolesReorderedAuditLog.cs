using Disqord.Models;

namespace Disqord.AuditLogs;

public class TransientRolesReorderedAuditLog : TransientAuditLog, IRolesReorderedAuditLog
{
    /// <inheritdoc/>
    public int Count => Model.Options.Value.Count.Value;

    public TransientRolesReorderedAuditLog(IClient client, Snowflake guildId, AuditLogJsonModel? auditLogJsonModel, AuditLogEntryJsonModel model)
        : base(client, guildId, auditLogJsonModel, model)
    { }
}
