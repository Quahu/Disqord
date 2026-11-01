using Disqord.Rest;

namespace Disqord.Tests.Integration.Guilds;

[TestFixture]
[Category("Integration")]
[DiscordIntegrationTest]
[NonParallelizable]
public class FetchPermissionsIntegrationTests : IntegrationTestBase
{
    private const string SecondaryBotTokenVariableName = "DISQORD_INTEGRATION_BOT2_TOKEN";
    private const string TemporaryEntityName = "disqord-permissions-test";

    private static readonly OverwritePermissions AllowStickersDenyReactions = new(Permissions.UseExternalStickers, Permissions.AddReactions);

    private readonly List<Snowflake> _channelIds = [];
    private readonly List<Snowflake> _roleIds = [];

    private Snowflake _secondaryBotId;

    [OneTimeSetUp]
    public void ReadSecondaryBotId()
    {
        var secondaryBotToken = Environment.GetEnvironmentVariable(SecondaryBotTokenVariableName);
        if (string.IsNullOrWhiteSpace(secondaryBotToken))
        {
            Assert.Ignore($"{SecondaryBotTokenVariableName} not set; skipping integration tests.");
        }

        _secondaryBotId = Token.Bot(secondaryBotToken).Id;
    }

    [TearDown]
    public async Task DeleteTemporaryEntities()
    {
        foreach (var channelId in _channelIds)
        {
            await RestClient.DeleteChannelAsync(channelId);
        }

        _channelIds.Clear();

        foreach (var roleId in _roleIds)
        {
            await RestClient.DeleteRoleAsync(IntegrationGuildId, roleId);
        }

        _roleIds.Clear();
    }

    [Test]
    public async Task FetchGuildRolePermissionsAsync_Role_ReturnsRoleCombinedWithEveryoneRolePermissions()
    {
        // Arrange
        var everyoneRole = await FetchEveryoneRoleAsync();
        var role = await RestClient.CreateRoleAsync(IntegrationGuildId, static properties =>
        {
            properties.Name = TemporaryEntityName;
            properties.Permissions = Permissions.KickMembers | Permissions.ManageMessages;
        });

        _roleIds.Add(role.Id);

        // Act
        var permissions = await RestClient.FetchGuildRolePermissionsAsync(IntegrationGuildId, role.Id);

        // Assert
        Assert.That(permissions, Is.EqualTo(everyoneRole.Permissions | Permissions.KickMembers | Permissions.ManageMessages));
    }

    [Test]
    public async Task FetchGuildMemberPermissionsAsync_Member_ReturnsCalculatedGuildPermissions()
    {
        // Arrange
        var guild = (await RestClient.FetchGuildAsync(IntegrationGuildId))!;
        var member = (await RestClient.FetchMemberAsync(IntegrationGuildId, _secondaryBotId))!;
        var roles = await RestClient.FetchRolesAsync(IntegrationGuildId);
        var memberRoles = new List<IRole>();
        foreach (var role in roles)
        {
            if (role.Id == IntegrationGuildId || member.RoleIds.Contains(role.Id))
            {
                memberRoles.Add(role);
            }
        }

        var expectedPermissions = Discord.PermissionCalculation.CalculateGuildPermissions(guild, member, memberRoles.ToArray());

        // Act
        var permissions = await RestClient.FetchGuildMemberPermissionsAsync(IntegrationGuildId, _secondaryBotId);

        // Assert
        Assert.That(permissions, Is.EqualTo(expectedPermissions));
    }

    [Test]
    public async Task FetchChannelRolePermissionsAsync_RoleOverwritten_ReturnsOverwrittenPermissions()
    {
        // Arrange
        var everyoneRole = await FetchEveryoneRoleAsync();
        var channelId = await CreateTextChannelAsync(LocalOverwrite.Role(IntegrationGuildId, AllowStickersDenyReactions));

        // Act
        var permissions = await RestClient.FetchChannelRolePermissionsAsync(channelId, IntegrationGuildId);

        // Assert
        Assert.That(permissions, Is.EqualTo(Overwrite(everyoneRole.Permissions, AllowStickersDenyReactions)));
    }

    [Test]
    public async Task FetchChannelRolePermissionsAsync_ImplicitPermissionsNotApplied_ReturnsUnmaskedPermissions()
    {
        // Arrange
        var everyoneRole = await FetchEveryoneRoleAsync();
        var hiddenPermissions = OverwritePermissions.None.Deny(Permissions.ViewChannels);
        var channelId = await CreateTextChannelAsync(LocalOverwrite.Role(IntegrationGuildId, hiddenPermissions));

        // Act
        var permissions = await RestClient.FetchChannelRolePermissionsAsync(channelId, IntegrationGuildId, applyImplicitPermissions: false);

        // Assert
        Assert.That(permissions, Is.EqualTo(Overwrite(everyoneRole.Permissions, hiddenPermissions)));
    }

    [Test]
    public async Task FetchChannelMemberPermissionsAsync_MemberOverwritten_ReturnsOverwrittenPermissions()
    {
        // Arrange
        var guildPermissions = await RestClient.FetchGuildMemberPermissionsAsync(IntegrationGuildId, _secondaryBotId);
        var channelId = await CreateTextChannelAsync(LocalOverwrite.Member(_secondaryBotId, AllowStickersDenyReactions));

        // Act
        var permissions = await RestClient.FetchChannelMemberPermissionsAsync(channelId, _secondaryBotId);

        // Assert
        Assert.That(permissions, Is.EqualTo(Overwrite(guildPermissions, AllowStickersDenyReactions)));
    }

    private static Permissions Overwrite(Permissions permissions, OverwritePermissions overwritePermissions)
    {
        return (permissions & ~overwritePermissions.Denied) | overwritePermissions.Allowed;
    }

    private async Task<IRole> FetchEveryoneRoleAsync()
    {
        var roles = await RestClient.FetchRolesAsync(IntegrationGuildId);
        foreach (var role in roles)
        {
            if (role.Id == IntegrationGuildId)
            {
                return role;
            }
        }

        throw new AssertionException("The integration guild's @everyone role was not returned.");
    }

    private async Task<Snowflake> CreateTextChannelAsync(LocalOverwrite overwrite)
    {
        var channel = await RestClient.CreateTextChannelAsync(IntegrationGuildId, TemporaryEntityName, properties => properties.Overwrites = new[]
        {
            overwrite
        });

        _channelIds.Add(channel.Id);
        return channel.Id;
    }
}
