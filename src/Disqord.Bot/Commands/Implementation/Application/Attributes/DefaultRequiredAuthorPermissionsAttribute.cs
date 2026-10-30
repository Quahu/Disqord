using System;

namespace Disqord.Bot.Commands.Application;

/// <summary>
///     Specifies the default required member permissions of the application command or of all application commands in the module.
/// </summary>
/// <remarks>
///     <b>Do not use this for text commands.</b>
///     <br/>
///     Unlike <see cref="RequireAuthorPermissionsAttribute"/>, the permissions are not checked when the command is executed.
///     <br/>
///     For a subcommand, the permissions apply to the whole top-level command, including its other subcommands.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class DefaultRequiredAuthorPermissionsAttribute : Attribute
{
    /// <summary>
    ///     Gets the default required permissions.
    /// </summary>
    public Permissions Permissions { get; }

    /// <summary>
    ///     Instantiates a new <see cref="DefaultRequiredAuthorPermissionsAttribute"/> with the specified permissions.
    /// </summary>
    /// <param name="permissions"> The default required permissions. </param>
    public DefaultRequiredAuthorPermissionsAttribute(Permissions permissions)
    {
        Permissions = permissions;
    }
}
