using System;
using System.Threading;
using System.Threading.Tasks;

namespace Disqord.Rest;

public static partial class RestEntityExtensions
{
    public static Task<IRole> ModifyAsync(this IRole role,
        Action<ModifyRoleActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = role.GetRestClient();
        return client.ModifyRoleAsync(role.GuildId, role.Id, action, options, cancellationToken);
    }

    public static Task DeleteAsync(this IRole role,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = role.GetRestClient();
        return client.DeleteRoleAsync(role.GuildId, role.Id, options, cancellationToken);
    }

    public static Task<Permissions> FetchGuildPermissionsAsync(this IRole role,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = role.GetRestClient();
        return client.FetchGuildRolePermissionsAsync(role.GuildId, role.Id, options, cancellationToken);
    }

    public static Task<Permissions> FetchChannelPermissionsAsync(this IRole role,
        Snowflake channelId, bool applyImplicitPermissions = true,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = role.GetRestClient();
        return client.FetchChannelRolePermissionsAsync(channelId, role.Id, applyImplicitPermissions, options, cancellationToken);
    }
}