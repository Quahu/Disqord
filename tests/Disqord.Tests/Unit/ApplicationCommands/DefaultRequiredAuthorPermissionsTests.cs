using System.Reflection;
using Disqord.Bot;
using Disqord.Bot.Commands;
using Disqord.Bot.Commands.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qmmands;
using Qommon;

namespace Disqord.Tests.Unit.ApplicationCommands;

public class DefaultRequiredAuthorPermissionsTests
{
    [Test]
    public async Task ConvertApplicationCommandMap_CommandWithDefaultRequiredAuthorPermissions_SetsDefaultRequiredMemberPermissions()
    {
        // Arrange
        await using var services = CreateServices();
        var bot = services.GetRequiredService<ConversionTestBot>();
        bot.ModuleTypes = [typeof(BanModule)];

        // Act
        var commands = await bot.ConvertGlobalApplicationCommandsAsync();

        // Assert
        Assert.That(commands.Single().DefaultRequiredMemberPermissions.GetValueOrDefault(), Is.EqualTo(Permissions.BanMembers));
    }

    [Test]
    public async Task ConvertApplicationCommandMap_ModuleDefaultAndCommandRequiredPermissions_CombinesPermissions()
    {
        // Arrange
        await using var services = CreateServices();
        var bot = services.GetRequiredService<ConversionTestBot>();
        bot.ModuleTypes = [typeof(KickModule)];

        // Act
        var commands = await bot.ConvertGlobalApplicationCommandsAsync();

        // Assert
        Assert.That(commands.Single().DefaultRequiredMemberPermissions.GetValueOrDefault(), Is.EqualTo(Permissions.BanMembers | Permissions.KickMembers));
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddToken(Token.Bot("MjM4NDk0NzU2NTIxMzc3Nzky.CunGFQ.wUILz7z6HoJzVeq6pyHPmVgQgV4"));
        services.AddDiscordBot<ConversionTestBot>();
        return services.BuildServiceProvider();
    }

    public class BanModule : DiscordApplicationModuleBase
    {
        [SlashCommand("ban")]
        [DefaultRequiredAuthorPermissions(Permissions.BanMembers)]
        public void Ban()
        { }
    }

    [DefaultRequiredAuthorPermissions(Permissions.BanMembers)]
    public class KickModule : DiscordApplicationModuleBase
    {
        [SlashCommand("kick")]
        [RequireAuthorPermissions(Permissions.KickMembers)]
        public void Kick()
        { }
    }

    private sealed class ConversionTestBot : DiscordBot
    {
        public IReadOnlyList<Type> ModuleTypes { get; set; } = [];

        public ConversionTestBot(
            IOptions<DiscordBotConfiguration> options,
            ILogger<DiscordBot> logger,
            IServiceProvider services,
            DiscordClient client)
            : base(options, logger, services, client)
        { }

        public async Task<IReadOnlyList<LocalApplicationCommand>> ConvertGlobalApplicationCommandsAsync()
        {
            await InitializeAsync(CancellationToken.None);
            var map = Commands.GetCommandMapProvider().GetRequiredMap<ApplicationCommandMap>();
            return ConvertApplicationCommandMap(map, CancellationToken.None).GlobalCommands.ToArray();
        }

        protected override ValueTask InitializeModules(CancellationToken cancellationToken)
        {
            foreach (var moduleType in ModuleTypes)
            {
                Commands.AddModule(moduleType.GetTypeInfo(), MutateTopLevelModule);
            }

            return default;
        }

        protected override ValueTask<bool> ShouldInitializeApplicationCommands(CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(false);
        }
    }
}
