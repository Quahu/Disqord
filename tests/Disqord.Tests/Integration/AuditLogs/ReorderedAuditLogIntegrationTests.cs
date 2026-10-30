using Disqord.AuditLogs;
using Disqord.Rest;

namespace Disqord.Tests.Integration.AuditLogs;

[TestFixture]
[Category("Integration")]
[DiscordIntegrationTest]
[NonParallelizable]
public class ReorderedAuditLogIntegrationTests : IntegrationTestBase
{
    private const string TemporaryEntityName = "disqord-reorder-test";

    private readonly List<Snowflake> _channelIds = [];
    private readonly List<Snowflake> _roleIds = [];

    private Snowflake _botId;

    [OneTimeSetUp]
    public async Task FetchBotId()
    {
        var currentUser = await RestClient.FetchCurrentUserAsync();
        _botId = currentUser.Id;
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
    public async Task FetchAuditLogsAsync_ChannelsReordered_ReturnsChannelsReorderedAuditLog()
    {
        // Arrange
        for (var i = 0; i < 2; i++)
        {
            var channel = await RestClient.CreateTextChannelAsync(IntegrationGuildId, TemporaryEntityName);
            _channelIds.Add(channel.Id);
        }

        var channels = await RestClient.FetchChannelsAsync(IntegrationGuildId);
        var channelPositions = channels.ToDictionary(static channel => channel.Id, static channel => channel.Position);
        var positions = new Dictionary<Snowflake, int>
        {
            [_channelIds[0]] = channelPositions[_channelIds[1]],
            [_channelIds[1]] = channelPositions[_channelIds[0]]
        };

        await RestClient.ReorderChannelsAsync(IntegrationGuildId, positions);

        // Act
        var auditLogs = await RestClient.FetchAuditLogsAsync<IChannelsReorderedAuditLog>(IntegrationGuildId, limit: 1, actorId: _botId);

        // Assert
        Assert.That(auditLogs, Has.Count.EqualTo(1));
        Assert.That(auditLogs[0].Count, Is.GreaterThan(0));
    }

    [Test]
    public async Task FetchAuditLogsAsync_RolesReordered_ReturnsRolesReorderedAuditLog()
    {
        // Arrange
        for (var i = 0; i < 2; i++)
        {
            var role = await RestClient.CreateRoleAsync(IntegrationGuildId, static properties => properties.Name = TemporaryEntityName);
            _roleIds.Add(role.Id);
        }

        var roles = await RestClient.FetchRolesAsync(IntegrationGuildId);
        var rolePositions = roles.ToDictionary(static role => role.Id, static role => role.Position);
        var positions = new Dictionary<Snowflake, int>
        {
            [_roleIds[0]] = rolePositions[_roleIds[1]],
            [_roleIds[1]] = rolePositions[_roleIds[0]]
        };

        await RestClient.ReorderRolesAsync(IntegrationGuildId, positions);

        // Act
        var auditLogs = await RestClient.FetchAuditLogsAsync<IRolesReorderedAuditLog>(IntegrationGuildId, limit: 1, actorId: _botId);

        // Assert
        Assert.That(auditLogs, Has.Count.EqualTo(1));
        Assert.That(auditLogs[0].Count, Is.GreaterThan(0));
    }
}
