using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Disqord.Http;
using Disqord.Models;
using Disqord.Rest.Api;
using Disqord.Rest.Pagination;
using Disqord.Serialization.Json;
using Qommon;
using Qommon.Collections.ReadOnly;

namespace Disqord.Rest;

public static partial class RestClientExtensions
{
    public static async Task<IGuild?> FetchGuildAsync(this IRestClient client,
        Snowflake guildId, bool? withCounts = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchGuildAsync(guildId, withCounts, options, cancellationToken).ConfigureAwait(false);
            return new TransientGuild(client, model);
        }
        catch (RestApiException ex) when (ex.StatusCode == HttpResponseStatusCode.NotFound)
        {
            return null;
        }
    }

    public static async Task<IGuild> ModifyGuildAsync(this IRestClient client,
        Snowflake guildId, Action<ModifyGuildActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var properties = new ModifyGuildActionProperties();
        action(properties);
        var content = new ModifyGuildJsonRestRequestContent
        {
            Name = properties.Name,
            VerificationLevel = properties.VerificationLevel,
            DefaultMessageNotifications = properties.NotificationLevel,
            ExplicitContentFilter = properties.ContentFilterLevel,
            AfkChannelId = properties.AfkChannelId,
            AfkTimeout = properties.AfkTimeout,
            Icon = properties.Icon,
            OwnerId = properties.OwnerId,
            Splash = properties.Splash,
            DiscoverySplash = properties.DiscoverySplash,
            Banner = properties.Banner,
            SystemChannelId = properties.SystemChannelId,
            SystemChannelFlags = properties.SystemChannelFlags,
            RulesChannelId = properties.RulesChannelId,
            PublicUpdatesChannelId = properties.PublicUpdatesChannelId,
            PreferredLocale = Optional.Convert(properties.PreferredLocale, x => x.Name),
            Features = Optional.Convert(properties.Features, x => x.ToArray()),
            Description = properties.Description,
            PremiumProgressBarEnabled = properties.IsBoostProgressBarEnabled,
            SafetyAlertsChannelId = properties.SafetyAlertsChannelId
        };

        var model = await client.ApiClient.ModifyGuildAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuild(client, model);
    }

    public static Task DeleteGuildAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteGuildAsync(guildId, options, cancellationToken);
    }

    public static async Task<IReadOnlyList<IGuildChannel>> FetchChannelsAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchGuildChannelsAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (x, client) => TransientGuildChannel.Create(client, x));
    }

    public static async Task<ITextChannel> CreateTextChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateTextChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientTextChannel(client, model);
    }

    public static async Task<IVoiceChannel> CreateVoiceChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateVoiceChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientVoiceChannel(client, model);
    }

    public static async Task<IStageChannel> CreateStageChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateStageChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientStageChannel(client, model);
    }

    public static async Task<IForumChannel> CreateForumChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateForumChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientForumChannel(client, model);
    }

    public static async Task<IMediaChannel> CreateMediaChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateMediaChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientMediaChannel(client, model);
    }

    public static async Task<ICategoryChannel> CreateCategoryChannelAsync(this IRestClient client,
        Snowflake guildId, string name, Action<CreateCategoryChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.InternalCreateGuildChannelAsync(guildId, name, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientCategoryChannel(client, model);
    }

    internal static Task<ChannelJsonModel> InternalCreateGuildChannelAsync<T>(this IRestClient client,
        Snowflake guildId, string name, Action<T>? action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
        where T : CreateGuildChannelActionProperties
    {
        // Can't use the new() generic constraint because the constructors are internal.
        // Can't use the generic CreateInstance either *because*.
        var properties = (T) Activator.CreateInstance(typeof(T), true)!;
        action?.Invoke(properties);
        var content = new CreateGuildChannelJsonRestRequestContent(name)
        {
            Position = properties.Position,
            PermissionOverwrites = Optional.Convert(properties.Overwrites, x => x.Select(x => x.ToModel()).ToArray()),
            Flags = properties.Flags
        };

        if (properties is CreateNestedChannelActionProperties nestedProperties)
        {
            content.ParentId = nestedProperties.CategoryId;

            switch (properties)
            {
                case CreateTextChannelActionProperties textProperties:
                {
                    if (textProperties.Topic.HasValue && textProperties.Topic.Value != null && textProperties.Topic.Value.Length > 1024)
                        throw new ArgumentOutOfRangeException(nameof(CreateTextChannelActionProperties.Topic));

                    content.Type = textProperties.IsNews.HasValue && textProperties.IsNews.Value ? ChannelType.News : ChannelType.Text;
                    content.Topic = textProperties.Topic;
                    content.RateLimitPerUser = Optional.Convert(textProperties.Slowmode, x => (int) x.TotalSeconds);
                    content.Nsfw = textProperties.IsAgeRestricted;
                    content.DefaultAutoArchiveDuration = Optional.Convert(textProperties.DefaultAutomaticArchiveDuration, x => (int) x.TotalMinutes);
                    break;
                }
                case CreateVoiceChannelActionProperties voiceProperties:
                {
                    content.Type = ChannelType.Voice;
                    content.Bitrate = voiceProperties.Bitrate;
                    content.UserLimit = voiceProperties.MemberLimit;
                    content.RateLimitPerUser = Optional.Convert(voiceProperties.Slowmode, x => (int) x.TotalSeconds);
                    content.Nsfw = voiceProperties.IsAgeRestricted;
                    content.RtcRegion = voiceProperties.Region;
                    content.VideoQualityMode = voiceProperties.VideoQualityMode;
                    break;
                }
                case CreateStageChannelActionProperties stageChannelProperties:
                {
                    content.Type = ChannelType.Stage;
                    content.Bitrate = stageChannelProperties.Bitrate;
                    content.RtcRegion = stageChannelProperties.Region;
                    break;
                }
                case CreateMediaChannelActionProperties mediaProperties:
                {
                    if (mediaProperties is CreateForumChannelActionProperties forumProperties)
                    {
                        if (forumProperties.Topic.HasValue && forumProperties.Topic.Value != null && forumProperties.Topic.Value.Length > 1024)
                            throw new ArgumentOutOfRangeException(nameof(CreateForumChannelActionProperties.Topic));

                        content.Type = ChannelType.Forum;
                        content.DefaultForumLayout = forumProperties.DefaultLayout;
                    }
                    else
                    {
                        if (mediaProperties.Topic.HasValue && mediaProperties.Topic.Value != null && mediaProperties.Topic.Value.Length > 1024)
                            throw new ArgumentOutOfRangeException(nameof(CreateMediaChannelActionProperties.Topic));

                        content.Type = ChannelType.Media;
                    }

                    content.Topic = mediaProperties.Topic;
                    content.RateLimitPerUser = Optional.Convert(mediaProperties.Slowmode, x => (int) x.TotalSeconds);
                    content.Nsfw = mediaProperties.IsAgeRestricted;
                    content.DefaultAutoArchiveDuration = Optional.Convert(mediaProperties.DefaultAutomaticArchiveDuration, x => (int) x.TotalMinutes);
                    content.AvailableTags = Optional.Convert(mediaProperties.Tags, tags => tags.Select(tag => tag.ToModel()).ToArray());
                    content.DefaultReactionEmoji = Optional.Convert(mediaProperties.DefaultReactionEmoji, emoji => ForumDefaultReactionJsonModel.FromEmoji(emoji!));
                    content.DefaultThreadRateLimitPerUser = Optional.Convert(mediaProperties.DefaultThreadSlowmode, slowmode => (int) slowmode.TotalSeconds);
                    content.DefaultSortOrder = mediaProperties.DefaultSortOrder;
                    break;
                }
                default:
                {
                    throw new ArgumentException($"Unknown channel action properties provided ({properties.GetType()}).");
                }
            }
        }
        else if (properties is CreateCategoryChannelActionProperties categoryProperties)
        {
            content.Type = ChannelType.Category;

            // No extra properties for category channels.
        }
        else
        {
            throw new ArgumentException($"Unknown channel action properties provided ({properties.GetType()}).");
        }

        return client.ApiClient.CreateGuildChannelAsync(guildId, content, options, cancellationToken);
    }

    public static Task ReorderChannelsAsync(this IRestClient client,
        Snowflake guildId, IReadOnlyDictionary<Snowflake, int> positions,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(positions);

        var contents = positions.Select(x => new ReorderJsonRestRequestContent
        {
            Id = x.Key,
            Position = x.Value
        }).ToArray();

        return client.ApiClient.ReorderGuildChannelsAsync(guildId, contents, options, cancellationToken);
    }

    public static async Task<IReadOnlyList<IThreadChannel>> FetchActiveThreadsAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchActiveThreadsAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return CreateThreads(client, model).Threads;
    }

    public static async Task<IRestMember?> FetchMemberAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchMemberAsync(guildId, memberId, options, cancellationToken).ConfigureAwait(false);
            return new TransientRestMember(client, guildId, model);
        }
        catch (RestApiException ex) when (ex.IsError(RestApiErrorCode.UnknownMember))
        {
            return null;
        }
    }

    public static IPagedEnumerable<IMember> EnumerateMembers(this IRestClient client,
        Snowflake guildId, int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, guildId, limit, startFromId, options) = state;
            return new FetchMembersPagedEnumerator(client, guildId, limit, startFromId, options, cancellationToken);
        }, (client, guildId, limit, startFromId, options));
    }

    public static Task<IReadOnlyList<IMember>> FetchMembersAsync(this IRestClient client,
        Snowflake guildId, int limit = Discord.Limits.Rest.FetchMembersPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        if (limit == 0)
            return Task.FromResult(ReadOnlyList<IMember>.Empty);

        if (limit <= 1000)
            return client.InternalFetchMembersAsync(guildId, limit, startFromId, options, cancellationToken);

        var enumerator = client.EnumerateMembers(guildId, limit, startFromId, options);
        return enumerator.FlattenAsync(cancellationToken);
    }

    internal static async Task<IReadOnlyList<IMember>> InternalFetchMembersAsync(this IRestClient client,
        Snowflake guildId, int limit, Snowflake? startFromId,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var models = await client.ApiClient.FetchMembersAsync(guildId, limit, startFromId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientRestMember(client, guildId, x);
        });
    }

    public static async Task<IReadOnlyList<IMember>> SearchMembersAsync(this IRestClient client,
        Snowflake guildId, string query, int limit = Discord.Limits.Rest.FetchMembersPageSize,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.SearchMembersAsync(guildId, query, limit, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), static (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientRestMember(client, guildId, x);
        });
    }

    /// <summary>
    ///     Adds the user to the guild using the given OAuth2 bearer token.
    /// </summary>
    /// <returns>
    ///     A <see cref="Task{TResult}"/> representing the request with the result being the added member
    ///     or <see langword="null"/> if the user is already a member of the guild.
    /// </returns>
    public static async Task<IRestMember?> AddMemberAsync(this IRestClient client,
        Snowflake guildId, Snowflake userId, BearerToken token,
        Action<AddMemberActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = new AddMemberJsonRestRequestContent(token.RawValue);
        if (action != null)
        {
            var properties = new AddMemberActionProperties();
            action(properties);
            content.Nick = properties.Nick;
            content.Roles = Optional.Convert(properties.RoleIds, roleIds => roleIds.ToArray());
            content.Mute = properties.IsMuted;
            content.Deaf = properties.IsDeafened;
        }

        var model = await client.ApiClient.AddMemberAsync(guildId, userId, content, options, cancellationToken).ConfigureAwait(false);
        if (model == null)
        {
            return null;
        }

        return new TransientRestMember(client, guildId, model);
    }

    public static async Task<IRestMember> ModifyMemberAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId, Action<ModifyMemberActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = action.ToContent();
        var model = await client.ApiClient.ModifyMemberAsync(guildId, memberId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientRestMember(client, guildId, model);
    }

    public static async Task<IRestMember> ModifyCurrentMemberAsync(this IRestClient client,
        Snowflake guildId, Action<ModifyCurrentMemberActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = action.ToContent();
        var model = await client.ApiClient.ModifyCurrentMemberAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientRestMember(client, guildId, model);
    }

    [Obsolete("Use ModifyCurrentMemberAsync() instead.")]
    public static Task SetCurrentMemberNickAsync(this IRestClient client,
        Snowflake guildId, string nick,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = new SetOwnNickJsonRestRequestContent
        {
            Nick = nick
        };

        return client.ApiClient.SetOwnNickAsync(guildId, content, options, cancellationToken);
    }

    public static Task GrantRoleAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId, Snowflake roleId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.GrantRoleAsync(guildId, memberId, roleId, options, cancellationToken);
    }

    public static Task RevokeRoleAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId, Snowflake roleId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.RevokeRoleAsync(guildId, memberId, roleId, options, cancellationToken);
    }

    public static Task KickMemberAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.KickMemberAsync(guildId, memberId, options, cancellationToken);
    }

    public static IPagedEnumerable<IBan> EnumerateBans(this IRestClient client,
        Snowflake guildId,
        int limit, FetchDirection direction = FetchDirection.After, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, guildId, limit, direction, startFromId, options) = state;
            return new FetchBansEnumerator(client, guildId, limit, direction, startFromId, options, cancellationToken);
        }, (client, guildId, limit, direction, startFromId, options));
    }

    public static Task<IReadOnlyList<IBan>> FetchBansAsync(this IRestClient client,
        Snowflake guildId,
        int limit = Discord.Limits.Rest.FetchBansPageSize, FetchDirection direction = FetchDirection.After, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        if (limit == 0)
            return Task.FromResult(ReadOnlyList<IBan>.Empty);

        if (limit <= Discord.Limits.Rest.FetchBansPageSize)
            return client.InternalFetchBansAsync(guildId, limit, direction, startFromId, options, cancellationToken);

        var enumerable = client.EnumerateBans(guildId, limit, direction, startFromId, options);
        return enumerable.FlattenAsync(cancellationToken);
    }

    internal static async Task<IReadOnlyList<IBan>> InternalFetchBansAsync(this IRestClient client,
        Snowflake guildId,
        int limit, FetchDirection direction, Snowflake? startFromId,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var models = await client.ApiClient.FetchBansAsync(guildId, limit, direction, startFromId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), (model, state) =>
        {
            var (client, guildId) = state;
            return new TransientBan(client, guildId, model);
        });
    }

    public static async Task<IBan?> FetchBanAsync(this IRestClient client,
        Snowflake guildId, Snowflake userId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchBanAsync(guildId, userId, options, cancellationToken).ConfigureAwait(false);
            return new TransientBan(client, guildId, model);
        }
        catch (RestApiException ex) when (ex.IsError(RestApiErrorCode.UnknownBan))
        {
            return null;
        }
    }

    public static Task CreateBanAsync(this IRestClient client,
        Snowflake guildId, Snowflake userId, string? reason = null, TimeSpan? deleteMessageDuration = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = new CreateBanJsonRestRequestContent
        {
            DeleteMessageSeconds = Optional.FromNullable((int?) deleteMessageDuration?.TotalSeconds),
            Reason = Optional.FromNullable(reason)
        };

        return client.ApiClient.CreateBanAsync(guildId, userId, content, options, cancellationToken);
    }

    public static Task DeleteBanAsync(this IRestClient client,
        Snowflake guildId, Snowflake userId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteBanAsync(guildId, userId, options, cancellationToken);
    }

    /// <summary>
    ///     Bans the users with the specified IDs from the specified guild, enumerating the results in batches.
    /// </summary>
    /// <remarks>
    ///     Each iteration yields the <see cref="IBulkBanResponse"/> for a single batch of up to
    ///     <see cref="Discord.Limits.Rest.BulkBanUsersPageSize"/> users.
    ///     <para/>
    ///     Users that could not be banned (including a whole batch Discord rejects with
    ///     <see cref="RestApiErrorCode.FailedToBanUsers"/>) are reported in <see cref="IBulkBanResponse.FailedUserIds"/>;
    ///     this method never throws that error.
    /// </remarks>
    /// <param name="client"> The REST client. </param>
    /// <param name="guildId"> The ID of the guild to ban the users from. </param>
    /// <param name="userIds"> The IDs of the users to ban. </param>
    /// <param name="deleteMessageDuration"> If specified, deletes each banned user's messages sent within this duration. </param>
    /// <param name="options"> The optional request options. </param>
    /// <returns>
    ///     A paged enumerable yielding an <see cref="IBulkBanResponse"/> for each batch of banned users.
    /// </returns>
    public static IPagedEnumerable<IBulkBanResponse> EnumerateBanCreation(this IRestClient client,
        Snowflake guildId, IEnumerable<Snowflake> userIds, TimeSpan? deleteMessageDuration = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsNotNull(userIds);

        var deleteMessageSeconds = Optional.FromNullable((int?) deleteMessageDuration?.TotalSeconds);
        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, guildId, userIds, deleteMessageSeconds, options) = state;
            return new CreateBansPagedEnumerator(client, guildId, userIds, deleteMessageSeconds, options, cancellationToken);
        }, (client, guildId, userIds.Distinct().ToArray(), deleteMessageSeconds, options));
    }

    /// <summary>
    ///     Bans the users with the specified IDs from the specified guild.
    /// </summary>
    /// <remarks>
    ///     <inheritdoc cref="EnumerateBanCreation"/>
    /// </remarks>
    /// <param name="client"> The REST client. </param>
    /// <param name="guildId"> The ID of the guild to ban the users from. </param>
    /// <param name="userIds"> The IDs of the users to ban. </param>
    /// <param name="deleteMessageDuration"> If specified, deletes each banned user's messages sent within this duration. </param>
    /// <param name="options"> The optional request options. </param>
    /// <param name="cancellationToken"> The cancellation token to observe. </param>
    /// <returns>
    ///     An <see cref="IBulkBanResponse"/> aggregating the banned and failed user IDs.
    /// </returns>
    public static async Task<IBulkBanResponse> CreateBansAsync(this IRestClient client,
        Snowflake guildId, IEnumerable<Snowflake> userIds, TimeSpan? deleteMessageDuration = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(userIds);

        var ids = userIds.Distinct().ToArray();
        var deleteMessageSeconds = Optional.FromNullable((int?) deleteMessageDuration?.TotalSeconds);

        if (ids.Length == 0)
        {
            return new TransientBulkBanResponse(new GuildBulkBanJsonModel
            {
                BannedUsers = [],
                FailedUsers = []
            });
        }

        if (ids.Length <= Discord.Limits.Rest.BulkBanUsersPageSize)
        {
            var model = await client.InternalCreateBansAsync(guildId, ids, deleteMessageSeconds, options, cancellationToken).ConfigureAwait(false);
            return new TransientBulkBanResponse(model);
        }

        var bannedUserIds = new List<Snowflake>();
        var failedUserIds = new List<Snowflake>();
        var enumerator = client.EnumerateBanCreation(guildId, ids, deleteMessageDuration, options).GetAsyncEnumerator(cancellationToken);
        await using (enumerator.ConfigureAwait(false))
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                foreach (var response in enumerator.Current)
                {
                    bannedUserIds.AddRange(response.BannedUserIds);
                    failedUserIds.AddRange(response.FailedUserIds);
                }
            }
        }

        return new TransientBulkBanResponse(new GuildBulkBanJsonModel
        {
            BannedUsers = bannedUserIds.ToArray(),
            FailedUsers = failedUserIds.ToArray()
        });
    }

    internal static async Task<GuildBulkBanJsonModel> InternalCreateBansAsync(this IRestClient client,
        Snowflake guildId, ArraySegment<Snowflake> userIds, Optional<int> deleteMessageSeconds,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var content = new CreateBansJsonRestRequestContent
        {
            UserIds = userIds,
            DeleteMessageSeconds = deleteMessageSeconds
        };

        try
        {
            return await client.ApiClient.CreateBansAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        }
        catch (RestApiException exception) when (exception.IsError(RestApiErrorCode.FailedToBanUsers))
        {
            return new GuildBulkBanJsonModel
            {
                BannedUsers = [],
                FailedUsers = userIds.ToArray()
            };
        }
    }

    public static async Task<IReadOnlyList<IRole>> FetchRolesAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchRolesAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), static (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientRole(client, guildId, x);
        });
    }

    /// <summary>
    ///     Fetches the member counts for each role in the guild.
    /// </summary>
    /// <returns>
    ///     A read-only dictionary mapping role IDs to their member counts.
    ///     Does not include the <c>@everyone</c> role.
    /// </returns>
    public static async Task<IReadOnlyDictionary<Snowflake, int>> FetchRoleMemberCountsAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var result = await client.ApiClient.FetchRoleMemberCountsAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return result;
    }

    public static async Task<IRole> CreateRoleAsync(this IRestClient client,
        Snowflake guildId, Action<CreateRoleActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new CreateRoleActionProperties();
        action?.Invoke(properties);

        var content = new CreateRoleJsonRestRequestContent
        {
            Name = properties.Name,
            Permissions = properties.Permissions,
            Color = Optional.Convert(properties.Color, color => color?.RawValue ?? 0),
            Colors = Optional.FromNullable(properties.Colors.HasValue && properties.Colors.Value is var colors
                ? new RoleColorsJsonModel
                {
                    PrimaryColor = colors?.PrimaryColor ?? 0,
                    SecondaryColor = colors?.SecondaryColor,
                    TertiaryColor = colors?.TertiaryColor
                }
                : null),
            Hoist = properties.IsHoisted,
            Icon = properties.Icon,
            Mentionable = properties.IsMentionable
        };

        if (properties.UnicodeEmoji.TryGetValue(out var unicodeEmoji))
        {
            Guard.IsNotAssignableToType<LocalCustomEmoji>(unicodeEmoji);
            OptionalGuard.HasValue(unicodeEmoji.Name);
            Guard.IsNotNullOrWhiteSpace(unicodeEmoji.Name.Value);

            content.UnicodeEmoji = Optional.Convert(properties.UnicodeEmoji, emoji => emoji.Name.Value!);
        }

        var model = await client.ApiClient.CreateRoleAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientRole(client, guildId, model);
    }

    public static async Task<IReadOnlyList<IRole>> ReorderRolesAsync(this IRestClient client,
        Snowflake guildId, IReadOnlyDictionary<Snowflake, int> positions,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(positions);

        var contents = positions.Select(x => new ReorderJsonRestRequestContent
        {
            Id = x.Key,
            Position = x.Value
        }).ToArray();

        var models = await client.ApiClient.ReorderRolesAsync(guildId, contents, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), static (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientRole(client, guildId, x);
        });
    }

    public static async Task<IRole> ModifyRoleAsync(this IRestClient client,
        Snowflake guildId, Snowflake roleId, Action<ModifyRoleActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = action.ToContent(out var position);
        if (position.HasValue)
        {
            await client.ReorderRolesAsync(guildId, new Dictionary<Snowflake, int>
            {
                [roleId] = position.Value
            }, options, cancellationToken).ConfigureAwait(false);
        }

        var model = await client.ApiClient.ModifyRoleAsync(guildId, roleId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientRole(client, guildId, model);
    }

    public static Task DeleteRoleAsync(this IRestClient client,
        Snowflake guildId, Snowflake roleId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteRoleAsync(guildId, roleId, options, cancellationToken);
    }

    /// <summary>
    ///     Fetches the guild permissions of the member, combining their roles with the <c>@everyone</c> role.
    /// </summary>
    /// <returns>
    ///     The guild permissions of the member.
    /// </returns>
    public static async Task<Permissions> FetchGuildMemberPermissionsAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildMemberPermissionsAsync(guildId, memberId, options, cancellationToken).ConfigureAwait(false);
        return model.Permissions;
    }

    /// <summary>
    ///     Fetches the guild permissions of the role combined with the <c>@everyone</c> role.
    /// </summary>
    /// <returns>
    ///     The guild permissions of the role.
    /// </returns>
    public static async Task<Permissions> FetchGuildRolePermissionsAsync(this IRestClient client,
        Snowflake guildId, Snowflake roleId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildRolePermissionsAsync(guildId, roleId, options, cancellationToken).ConfigureAwait(false);
        return model.Permissions;
    }

    public static async Task<int> FetchPruneGuildCountAsync(this IRestClient client,
        Snowflake guildId, int days, IEnumerable<Snowflake>? roleIds = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchPruneGuildCountAsync(guildId, days, roleIds?.ToArray(), options, cancellationToken).ConfigureAwait(false);
        return model.Pruned!.Value;
    }

    public static async Task<int?> PruneGuildAsync(this IRestClient client,
        Snowflake guildId, int days, bool computePruneCount = true, IEnumerable<Snowflake>? roleIds = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.PruneGuildAsync(guildId, days, computePruneCount, roleIds?.ToArray(), options, cancellationToken).ConfigureAwait(false);
        return model.Pruned;
    }

    public static async Task<IReadOnlyList<IGuildVoiceRegion>> FetchGuildVoiceRegionsAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchGuildVoiceRegionsAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), static (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientGuildVoiceRegion(client, guildId, x);
        });
    }

    public static async Task<IReadOnlyList<IInvite>> FetchGuildInvitesAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchGuildInvitesAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (x, client) => TransientInvite.Create(client, x));
    }

    public static async Task<IReadOnlyList<IIntegration>> FetchIntegrationsAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchIntegrationsAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList((client, guildId), static (x, state) =>
        {
            var (client, guildId) = state;
            return new TransientIntegration(client, guildId, x);
        });
    }

    public static Task DeleteIntegrationAsync(this IRestClient client,
        Snowflake guildId, Snowflake integrationId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteIntegrationAsync(guildId, integrationId, options, cancellationToken);
    }

    public static async Task<IGuildWidget> FetchWidgetAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildWidgetAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuildWidget(client, guildId, model);
    }

    public static async Task<IGuildWidget> ModifyWidgetAsync(this IRestClient client,
        Snowflake guildId, Action<ModifyWidgetActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new ModifyWidgetActionProperties();
        action(properties);

        var content = new ModifyGuildWidgetSettingsJsonRestRequestContent
        {
            Enabled = properties.IsEnabled,
            ChannelId = properties.ChannelId
        };

        var model = await client.ApiClient.ModifyGuildWidgetAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuildWidget(client, guildId, model);
    }

    public static async Task<IVanityInvite> FetchVanityInviteAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildVanityInviteAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return new TransientVanityInvite(client, guildId, model);
    }

    public static async Task<IGuildPreview> FetchPreviewAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildPreviewAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuildPreview(client, model);
    }

    public static async Task<IGuildWelcomeScreen> FetchGuildWelcomeScreenAsync(this IRestClient client,
        Snowflake guildId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchGuildWelcomeScreenAsync(guildId, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuildWelcomeScreen(client, guildId, model);
    }

    public static async Task<IGuildWelcomeScreen> ModifyGuildWelcomeScreenAsync(this IRestClient client,
        Snowflake guildId, Action<ModifyWelcomeScreenActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var properties = new ModifyWelcomeScreenActionProperties();
        action(properties);

        var content = new ModifyWelcomeScreenJsonRestRequestContent
        {
            Enabled = properties.IsEnabled,
            Description = properties.Description,
            WelcomeChannels = Optional.Convert(properties.Channels, x => x.Select(x => x.ToModel()).ToArray())
        };

        var model = await client.ApiClient.ModifyGuildWelcomeScreenAsync(guildId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientGuildWelcomeScreen(client, guildId, model);
    }

    public static Task ModifyCurrentMemberVoiceStateAsync(this IRestClient client,
        Snowflake guildId, Snowflake channelId, Action<ModifyCurrentMemberVoiceStateActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new ModifyCurrentMemberVoiceStateActionProperties();
        action(properties);

        var content = new ModifyCurrentMemberVoiceStateJsonRestRequestContent
        {
            ChannelId = channelId,
            Suppress = properties.IsSuppressed,
            RequestToSpeakTimestamp = properties.RequestedToSpeakAt
        };

        return client.ApiClient.ModifyCurrentMemberVoiceStateAsync(guildId, content, options, cancellationToken);
    }

    public static Task ModifyMemberVoiceStateAsync(this IRestClient client,
        Snowflake guildId, Snowflake memberId, Snowflake channelId, Action<ModifyMemberVoiceStateActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new ModifyMemberVoiceStateActionProperties();
        action(properties);

        var content = new ModifyMemberVoiceStateJsonRestRequestContent
        {
            ChannelId = channelId,
            Suppress = properties.IsSuppressed,
        };

        return client.ApiClient.ModifyMemberVoiceStateAsync(guildId, memberId, content, options, cancellationToken);
    }

    /// <summary>
    ///     Enumerates message search results matching the specified search criteria in the guild.
    /// </summary>
    /// <remarks>
    ///     Each iteration yields a single page of search results as an <see cref="IMessageSearchResponse"/>.
    ///     The maximum number of messages that can be retrieved is <c>10000</c>,
    ///     constrained by Discord's maximum offset of <see cref="Discord.Limits.Rest.MaxSearchMessagesOffset"/>.
    /// </remarks>
    /// <param name="client"> The REST client. </param>
    /// <param name="guildId"> The ID of the guild to search in. </param>
    /// <param name="search"> The search criteria. </param>
    /// <param name="limit"> The total number of messages to retrieve across all pages. </param>
    /// <param name="sortBy"> The field to sort results by. Defaults to <see cref="MessageSearchSortMode.Timestamp"/>. </param>
    /// <param name="sortOrder"> The sort direction. Defaults to <see cref="MessageSearchSortOrder.Descending"/>. </param>
    /// <param name="afterId"> If specified, only includes results with IDs greater than this snowflake. Maps to Discord's <c>min_id</c>. </param>
    /// <param name="beforeId"> If specified, only includes results with IDs less than this snowflake. Maps to Discord's <c>max_id</c>. </param>
    /// <param name="waitUntilIndexReady"> Whether to wait for the search index to be ready before returning results. </param>
    /// <param name="options"> The optional request options. </param>
    /// <returns> An async enumerable yielding one <see cref="IMessageSearchResponse"/> per page. </returns>
    public static IAsyncEnumerable<IMessageSearchResponse> EnumerateMessageSearches(this IRestClient client,
        Snowflake guildId, LocalMessageSearch search, int limit,
        MessageSearchSortMode sortBy = MessageSearchSortMode.Timestamp,
        MessageSearchSortOrder sortOrder = MessageSearchSortOrder.Descending,
        Snowflake? afterId = null, Snowflake? beforeId = null,
        bool waitUntilIndexReady = false,
        IRestRequestOptions? options = null)
    {
        Guard.IsNotNull(search);
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return Core();

        async IAsyncEnumerable<IMessageSearchResponse> Core([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var enumerator = new SearchMessagesPagedEnumerator(client, guildId, search, limit, sortBy, sortOrder,
                afterId, beforeId, waitUntilIndexReady, options, cancellationToken);

            await using (enumerator.ConfigureAwait(false))
            {
                while (await enumerator.MoveNextAsync().ConfigureAwait(false))
                {
                    yield return enumerator.CurrentPage!;
                }
            }
        }
    }

    /// <summary>
    ///     Searches for messages matching the specified search criteria in the guild.
    /// </summary>
    /// <remarks>
    ///     Returns a combined <see cref="IMessageSearchResponse"/> aggregated from all pages.
    ///     If <paramref name="limit"/> exceeds the page size, multiple API requests will be made transparently.
    ///     The maximum number of messages that can be retrieved is <c>10000</c>,
    ///     constrained by Discord's maximum offset of <see cref="Discord.Limits.Rest.MaxSearchMessagesOffset"/>.
    /// </remarks>
    /// <param name="client"> The REST client. </param>
    /// <param name="guildId"> The ID of the guild to search in. </param>
    /// <param name="search"> The search criteria. </param>
    /// <param name="limit"> The maximum number of messages to return. Defaults to <see cref="Discord.Limits.Rest.SearchMessagesPageSize"/>. </param>
    /// <param name="sortBy"> The field to sort results by. Defaults to <see cref="MessageSearchSortMode.Timestamp"/>. </param>
    /// <param name="sortOrder"> The sort direction. Defaults to <see cref="MessageSearchSortOrder.Descending"/>. </param>
    /// <param name="afterId"> If specified, only includes results with IDs greater than this snowflake. Maps to Discord's <c>min_id</c>. </param>
    /// <param name="beforeId"> If specified, only includes results with IDs less than this snowflake. Maps to Discord's <c>max_id</c>. </param>
    /// <param name="waitUntilIndexReady"> Whether to wait for the search index to be ready before returning results. </param>
    /// <param name="options"> The optional request options. </param>
    /// <param name="cancellationToken"> The cancellation token to observe. </param>
    /// <returns> The combined search response containing all matched messages and metadata. </returns>
    public static async Task<IMessageSearchResponse> SearchMessagesAsync(this IRestClient client,
        Snowflake guildId, LocalMessageSearch search,
        int limit = Discord.Limits.Rest.SearchMessagesPageSize,
        MessageSearchSortMode sortBy = MessageSearchSortMode.Timestamp,
        MessageSearchSortOrder sortOrder = MessageSearchSortOrder.Descending,
        Snowflake? afterId = null, Snowflake? beforeId = null,
        bool waitUntilIndexReady = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
        {
            return new AggregatedMessageSearchResponse(0, [], [], false, null);
        }

        if (limit <= Discord.Limits.Rest.SearchMessagesPageSize)
        {
            return await client.InternalSearchMessagesAsync(guildId, search, limit, sortBy, sortOrder,
                offset: null, minId: afterId, maxId: beforeId,
                waitUntilIndexReady, options, cancellationToken).ConfigureAwait(false);
        }

        var messagesById = new Dictionary<Snowflake, IMessage>();
        var foundMessagesById = new Dictionary<Snowflake, IMessageSearchFoundMessage>();
        var foundMessageIds = new List<Snowflake>();
        var threadsById = new Dictionary<Snowflake, IChannel>();
        var threadIds = new List<Snowflake>();
        var totalResultCount = 0;
        var isDoingDeepHistoricalIndex = false;
        int? documentsIndexed = null;

        var offset = 0;
        var remaining = limit;
        while (remaining > 0)
        {
            if (offset > Discord.Limits.Rest.MaxSearchMessagesOffset)
            {
                break;
            }

            var pageSize = Math.Min(remaining, Discord.Limits.Rest.SearchMessagesPageSize);
            var page = await client.InternalSearchMessagesAsync(guildId, search, pageSize, sortBy, sortOrder,
                offset: offset, minId: afterId, maxId: beforeId,
                waitUntilIndexReady, options, cancellationToken).ConfigureAwait(false);

            totalResultCount = page.TotalResultCount;
            isDoingDeepHistoricalIndex = page.IsDoingDeepHistoricalIndex;
            documentsIndexed = page.DocumentsIndexed;

            foreach (var foundMessage in page.FoundMessages)
            {
                var sharedMessage = GetOrAddMessage(messagesById, foundMessage.Message);
                var sharedMessagesWithContext = new List<IMessage>(foundMessage.MessageWithContext.Count);
                foreach (var contextMessage in foundMessage.MessageWithContext)
                {
                    sharedMessagesWithContext.Add(GetOrAddMessage(messagesById, contextMessage));
                }

                if (foundMessagesById.TryAdd(sharedMessage.Id, new MessageSearchFoundMessage(sharedMessage, sharedMessagesWithContext)))
                {
                    foundMessageIds.Add(sharedMessage.Id);
                }
            }

            foreach (var thread in page.Threads)
            {
                if (threadsById.TryAdd(thread.Id, thread))
                {
                    threadIds.Add(thread.Id);
                }
            }

            var count = page.FoundMessages.Count;
            if (count == 0)
            {
                break;
            }

            offset += count;
            remaining -= count;
        }

        var foundMessages = new List<IMessageSearchFoundMessage>(foundMessageIds.Count);
        foreach (var messageId in foundMessageIds)
        {
            foundMessages.Add(foundMessagesById[messageId]);
        }

        var threads = new List<IChannel>(threadIds.Count);
        foreach (var threadId in threadIds)
        {
            threads.Add(threadsById[threadId]);
        }

        return new AggregatedMessageSearchResponse(totalResultCount, foundMessages, threads, isDoingDeepHistoricalIndex, documentsIndexed);

        static IMessage GetOrAddMessage(Dictionary<Snowflake, IMessage> messagesById, IMessage message)
        {
            if (messagesById.TryGetValue(message.Id, out var cachedMessage))
            {
                return cachedMessage;
            }

            messagesById.Add(message.Id, message);
            return message;
        }
    }

    internal static async Task<IMessageSearchResponse> InternalSearchMessagesAsync(this IRestClient client,
        Snowflake guildId, LocalMessageSearch search,
        int limit, MessageSearchSortMode sortBy, MessageSearchSortOrder sortOrder,
        int? offset, Snowflake? minId, Snowflake? maxId,
        bool waitUntilIndexReady,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        Guard.IsNotNull(search);
        Guard.IsBetweenOrEqualTo(limit, 1, Discord.Limits.Rest.SearchMessagesPageSize);

        var queryParameters = new Dictionary<string, object>
        {
            ["limit"] = limit,
            ["sort_by"] = ToApiValue(sortBy),
            ["sort_order"] = ToApiValue(sortOrder)
        };

        if (offset != null)
        {
            queryParameters["offset"] = offset.Value;
        }

        if (minId != null)
        {
            queryParameters["min_id"] = minId.Value;
        }

        if (maxId != null)
        {
            queryParameters["max_id"] = maxId.Value;
        }

        PopulateSearchQueryParameters(search, queryParameters);

        MessageSearchResponseJsonModel model;
        if (waitUntilIndexReady)
        {
            var delay = TimeSpan.FromSeconds(1);
            while (true)
            {
                try
                {
                    model = await client.ApiClient.SearchMessagesAsync(guildId, queryParameters, options, cancellationToken).ConfigureAwait(false);
                    if (!model.DoingDeepHistoricalIndex)
                    {
                        break;
                    }
                }
                catch (RestApiException ex) when (IsSearchIndexNotReady(ex))
                {
                    if (TryGetRetryAfter(ex, out var retryAfter))
                    {
                        await Task.Delay(retryAfter, cancellationToken).ConfigureAwait(false);
                        continue;
                    }
                }

                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                delay = TimeSpan.FromTicks(Math.Min(delay.Ticks * 2, TimeSpan.FromSeconds(5).Ticks));
            }
        }
        else
        {
            model = await client.ApiClient.SearchMessagesAsync(guildId, queryParameters, options, cancellationToken).ConfigureAwait(false);
        }

        return new TransientMessageSearchResponse(client, model);
    }

    private static bool IsSearchIndexNotReady(RestApiException exception)
    {
        return exception.StatusCode == HttpResponseStatusCode.Accepted && exception.IsError(RestApiErrorCode.SearchMessagesError);
    }

    private static bool TryGetRetryAfter(RestApiException exception, out TimeSpan retryAfter)
    {
        if (exception.ErrorModel is { } errorModel
            && JsonModel.TryGetExtensionDatum<double?>(errorModel, "retry_after", out var retryAfterSeconds)
            && retryAfterSeconds > 0)
        {
            retryAfter = TimeSpan.FromSeconds(retryAfterSeconds.Value);
            return true;
        }

        retryAfter = default;
        return false;
    }

    private static void PopulateSearchQueryParameters(LocalMessageSearch search, Dictionary<string, object> queryParameters)
    {
        if (search.Contents.TryGetValue(out var contents))
        {
            if (contents.Count == 1)
            {
                queryParameters["content"] = contents[0];
            }
            else
            {
                queryParameters["content"] = contents;
            }
        }

        if (search.WordProximity.TryGetValue(out var slop))
        {
            queryParameters["slop"] = slop; // Thanks... for sloppin' by.
        }

        if (search.AuthorIds.TryGetValue(out var authorIds))
        {
            queryParameters["author_id"] = authorIds;
        }

        if (search.IncludedAuthorTypes.TryGetValue(out var includedAuthorTypes)
            | search.ExcludedAuthorTypes.TryGetValue(out var excludedAuthorTypes))
        {
            var authorTypeValues = new List<string>();
            if (includedAuthorTypes != null)
            {
                foreach (var authorType in includedAuthorTypes)
                {
                    authorTypeValues.Add(ToApiValue(authorType));
                }
            }

            if (excludedAuthorTypes != null)
            {
                foreach (var authorType in excludedAuthorTypes)
                {
                    authorTypeValues.Add("-" + ToApiValue(authorType));
                }
            }

            if (authorTypeValues.Count > 0)
            {
                queryParameters["author_type"] = authorTypeValues;
            }
        }

        if (search.MentionedUserIds.TryGetValue(out var mentions))
        {
            queryParameters["mentions"] = mentions;
        }

        if (search.MentionsEveryone.TryGetValue(out var mentionEveryone))
        {
            queryParameters["mention_everyone"] = mentionEveryone;
        }

        if (search.IncludedFilters.TryGetValue(out var includedFilters)
            | search.ExcludedFilters.TryGetValue(out var excludedFilters))
        {
            var hasValues = new List<string>();
            if (includedFilters != null)
            {
                foreach (var filter in includedFilters)
                {
                    hasValues.Add(ToApiValue(filter));
                }
            }

            if (excludedFilters != null)
            {
                foreach (var filter in excludedFilters)
                {
                    hasValues.Add("-" + ToApiValue(filter));
                }
            }

            if (hasValues.Count > 0)
            {
                queryParameters["has"] = hasValues;
            }
        }

        if (search.LinkHostNames.TryGetValue(out var linkHostnames))
        {
            queryParameters["link_hostname"] = linkHostnames;
        }

        if (search.EmbedProviders.TryGetValue(out var embedProviders))
        {
            queryParameters["embed_provider"] = embedProviders;
        }

        if (search.EmbedTypes.TryGetValue(out var embedTypes))
        {
            var embedTypeValues = new List<string>(embedTypes.Count);
            foreach (var embedType in embedTypes)
            {
                embedTypeValues.Add(ToApiValue(embedType));
            }

            queryParameters["embed_type"] = embedTypeValues;
        }

        if (search.AttachmentExtensions.TryGetValue(out var attachmentExtensions))
        {
            queryParameters["attachment_extension"] = attachmentExtensions;
        }

        if (search.AttachmentFileNames.TryGetValue(out var attachmentFilenames))
        {
            queryParameters["attachment_filename"] = attachmentFilenames;
        }

        if (search.IsPinned.TryGetValue(out var pinned))
        {
            queryParameters["pinned"] = pinned;
        }

        if (search.CommandId.TryGetValue(out var commandId))
        {
            queryParameters["command_id"] = commandId;
        }

        if (search.CommandName.TryGetValue(out var commandName))
        {
            queryParameters["command_name"] = commandName;
        }

        if (search.IncludesAgeRestrictedChannels.TryGetValue(out var includeNsfw))
        {
            queryParameters["include_nsfw"] = includeNsfw;
        }

        if (search.ChannelIds.TryGetValue(out var channelIds))
        {
            queryParameters["channel_id"] = channelIds;
        }
    }

    private static string ToApiValue(MessageSearchAuthorType value)
    {
        return value switch
        {
            MessageSearchAuthorType.User => "user",
            MessageSearchAuthorType.Bot => "bot",
            MessageSearchAuthorType.Webhook => "webhook",
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }

    private static string ToApiValue(MessageSearchFilter value)
    {
        return value switch
        {
            MessageSearchFilter.Link => "link",
            MessageSearchFilter.Embed => "embed",
            MessageSearchFilter.File => "file",
            MessageSearchFilter.Image => "image",
            MessageSearchFilter.Video => "video",
            MessageSearchFilter.Sound => "sound",
            MessageSearchFilter.Sticker => "sticker",
            MessageSearchFilter.Poll => "poll",
            MessageSearchFilter.Forward => "snapshot",
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }

    private static string ToApiValue(MessageSearchEmbedType value)
    {
        return value switch
        {
            MessageSearchEmbedType.Image => "image",
            MessageSearchEmbedType.Video => "video",
            MessageSearchEmbedType.Gif => "gif",
            MessageSearchEmbedType.Sound => "sound",
            MessageSearchEmbedType.Article => "article",
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }

    private static string ToApiValue(MessageSearchSortMode value)
    {
        return value switch
        {
            MessageSearchSortMode.Relevance => "relevance",
            MessageSearchSortMode.Timestamp => "timestamp",
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }

    private static string ToApiValue(MessageSearchSortOrder value)
    {
        return value switch
        {
            MessageSearchSortOrder.Ascending => "asc",
            MessageSearchSortOrder.Descending => "desc",
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }
}
