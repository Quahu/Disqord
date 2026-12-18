using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Disqord.Http;
using Disqord.Models;
using Disqord.Rest.Api;
using Disqord.Rest.Pagination;
using Disqord.Rest.Repetition;
using Qommon;
using Qommon.Collections.ReadOnly;

namespace Disqord.Rest;

public static partial class RestClientExtensions
{
    public static async Task<IChannel?> FetchChannelAsync(this IRestClient client,
        Snowflake channelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchChannelAsync(channelId, options, cancellationToken).ConfigureAwait(false);
            return TransientChannel.Create(client, model);
        }
        catch (RestApiException ex) when (ex.StatusCode == HttpResponseStatusCode.NotFound)
        {
            return null;
        }
    }

    public static async Task<ITextChannel> ModifyTextChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyTextChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientTextChannel(client, model);
    }

    public static async Task<IVoiceChannel> ModifyVoiceChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyVoiceChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientVoiceChannel(client, model);
    }

    public static async Task<IStageChannel> ModifyStageChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyStageChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientStageChannel(client, model);
    }

    public static async Task<IForumChannel> ModifyForumChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyForumChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientForumChannel(client, model);
    }

    public static async Task<IMediaChannel> ModifyMediaChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyMediaChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientMediaChannel(client, model);
    }

    public static async Task<ICategoryChannel> ModifyCategoryChannelAsync(this IRestClient client,
        Snowflake channelId, Action<ModifyCategoryChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(channelId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientCategoryChannel(client, model);
    }

    public static async Task<IThreadChannel> ModifyThreadChannelAsync(this IRestClient client,
        Snowflake threadId, Action<ModifyThreadChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var model = await client.InternalModifyChannelAsync(threadId, action, options, cancellationToken).ConfigureAwait(false);
        return new TransientThreadChannel(client, model);
    }

    internal static Task<ChannelJsonModel> InternalModifyChannelAsync<T>(this IRestClient client,
        Snowflake channelId, Action<T> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
        where T : ModifyGuildChannelActionProperties
    {
        Guard.IsNotNull(action);

        // Can't use the new() generic constraint because the constructors are internal.
        // Can't use the generic CreateInstance either *because*.
        var properties = (T) Activator.CreateInstance(typeof(T), true)!;
        action(properties);
        var content = new ModifyChannelJsonRestRequestContent
        {
            Name = properties.Name,
            Position = properties.Position,
            PermissionOverwrites = Optional.Convert(properties.Overwrites, x => x.Select(x => x.ToModel()).ToArray()),
            Flags = properties.Flags
        };

        switch (properties)
        {
            case ModifyNestableChannelActionProperties nestableProperties:
            {
                content.ParentId = nestableProperties.CategoryId;

                switch (nestableProperties)
                {
                    case ModifyMessageGuildChannelActionProperties messageGuildChannelProperties:
                    {
                        content.RateLimitPerUser = Optional.Convert(messageGuildChannelProperties.Slowmode, x => (int) x.TotalSeconds);

                        switch (nestableProperties)
                        {
                            case ModifyTextChannelActionProperties textProperties:
                            {
                                content.Topic = textProperties.Topic;
                                content.Nsfw = textProperties.IsAgeRestricted;
                                content.DefaultAutoArchiveDuration = Optional.Convert(textProperties.DefaultAutomaticArchiveDuration, x => (int) x.TotalMinutes);
                                break;
                            }
                            case ModifyVoiceChannelActionProperties voiceProperties:
                            {
                                content.Bitrate = voiceProperties.Bitrate;
                                content.UserLimit = voiceProperties.MemberLimit;
                                content.Nsfw = voiceProperties.IsAgeRestricted;
                                content.RtcRegion = voiceProperties.Region;
                                content.VideoQualityMode = voiceProperties.VideoQualityMode;
                                break;
                            }
                            case ModifyThreadChannelActionProperties threadProperties:
                            {
                                content.Archived = threadProperties.IsArchived;
                                content.AutoArchiveDuration = Optional.Convert(threadProperties.AutomaticArchiveDuration, x => (int) x.TotalMinutes);
                                content.Locked = threadProperties.IsLocked;
                                content.Invitable = threadProperties.AllowsInvitation;
                                content.AppliedTags = Optional.Convert(threadProperties.TagIds, tagIds => tagIds.ToArray());
                                break;
                            }
                            case ModifyMediaChannelActionProperties mediaProperties:
                            {
                                content.Topic = mediaProperties.Topic;
                                content.Nsfw = mediaProperties.IsAgeRestricted;
                                content.DefaultAutoArchiveDuration = Optional.Convert(mediaProperties.DefaultAutomaticArchiveDuration, x => (int) x.TotalMinutes);
                                content.AvailableTags = Optional.Convert(mediaProperties.Tags, tags => tags.Select(tag => tag.ToModel()).ToArray());
                                content.DefaultReactionEmoji = Optional.Convert(mediaProperties.DefaultReactionEmoji, emoji => ForumDefaultReactionJsonModel.FromEmoji(emoji!));
                                content.DefaultThreadRateLimitPerUser = Optional.Convert(mediaProperties.DefaultThreadSlowmode, x => (int) x.TotalSeconds);
                                content.DefaultSortOrder = mediaProperties.DefaultSortOrder;

                                if (mediaProperties is ModifyForumChannelActionProperties forumProperties)
                                    content.DefaultForumLayout = forumProperties.DefaultLayout;
                                break;
                            }
                        }

                        break;
                    }
                    case ModifyStageChannelActionProperties stageChannelProperties:
                    {
                        content.Bitrate = stageChannelProperties.Bitrate;
                        content.RtcRegion = stageChannelProperties.Region;
                        break;
                    }
                }

                break;
            }
            case ModifyCategoryChannelActionProperties categoryProperties:
            {
                // No extra properties for category channels.
                break;
            }
            default:
            {
                throw new ArgumentException($"Unknown channel action properties provided ({properties.GetType()}).");
            }
        }

        return client.ApiClient.ModifyChannelAsync(channelId, content, options, cancellationToken);
    }

    public static Task DeleteChannelAsync(this IRestClient client,
        Snowflake channelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteChannelAsync(channelId, options, cancellationToken);
    }

    public static Task SetVoiceChannelStatusAsync(this IRestClient client,
        Snowflake channelId, string? status,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = new SetVoiceChannelStatusJsonRestRequestContent
        {
            Status = status
        };

        return client.ApiClient.SetVoiceChannelStatusAsync(channelId, content, options, cancellationToken);
    }

    public static IPagedEnumerable<IMessage> EnumerateMessages(this IRestClient client,
        Snowflake channelId, int limit, FetchDirection direction = FetchDirection.Before, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, limit, direction, startFromId, options) = state;
            return new FetchMessagesPagedEnumerator(client, channelId, limit, direction, startFromId, options, cancellationToken);
        }, (client, channelId, limit, direction, startFromId, options));
    }

    public static Task<IReadOnlyList<IMessage>> FetchMessagesAsync(this IRestClient client,
        Snowflake channelId, int limit = Discord.Limits.Rest.FetchMessagesPageSize, FetchDirection direction = FetchDirection.Before, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
            return Task.FromResult(ReadOnlyList<IMessage>.Empty);

        if (limit <= Discord.Limits.Rest.FetchMessagesPageSize)
            return client.InternalFetchMessagesAsync(channelId, limit, direction, startFromId, options, cancellationToken);

        var enumerable = client.EnumerateMessages(channelId, limit, direction, startFromId, options);
        return enumerable.FlattenAsync(cancellationToken);
    }

    internal static async Task<IReadOnlyList<IMessage>> InternalFetchMessagesAsync(this IRestClient client,
        Snowflake channelId, int limit, FetchDirection direction, Snowflake? startFromId,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var models = await client.ApiClient.FetchMessagesAsync(channelId, limit, direction, startFromId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (x, client) => TransientMessage.Create(client, x));
    }

    public static async Task<IMessage?> FetchMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchMessageAsync(channelId, messageId, options, cancellationToken).ConfigureAwait(false);
            return TransientMessage.Create(client, model);
        }
        catch (RestApiException ex) when (ex.StatusCode == HttpResponseStatusCode.NotFound && ex.IsError(RestApiErrorCode.UnknownMessage))
        {
            return null;
        }
    }

    public static async Task<IUserMessage> SendMessageAsync(this IRestClient client,
        Snowflake channelId, LocalMessage message,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(message);

        var messageContent = new CreateMessageJsonRestRequestContent
        {
            Content = message.Content,
            Nonce = message.Nonce,
            Tts = message.IsTextToSpeech,
            Embeds = Optional.Convert(message.Embeds, embeds => embeds.Select(embed => embed.ToModel()).ToArray()),
            AllowedMentions = Optional.Convert(message.AllowedMentions, allowedMentions => allowedMentions.ToModel()),
            MessageReference = Optional.Convert(message.Reference, reference => reference.ToModel()),
            Components = Optional.Convert(message.Components, components => components.Select(component => component.ToModel()).ToArray()),
            StickerIds = Optional.Convert(message.StickerIds, stickerIds => stickerIds.ToArray()),
            Flags = GetFlagsAdjustedForComponentsV2(message.Flags, message.Components.GetValueOrDefault()),
            Poll = Optional.Convert(message.Poll, poll => poll.ToModel()),
            EnforceNonce = message.ShouldEnforceNonce
        };

        Task<MessageJsonModel> task;
        if (message.Attachments.TryGetValue(out var attachments) && attachments.Count != 0)
        {
            // If there are attachments, we must send them via multipart HTTP content.
            // Our `messageContent` will be serialized into a "payload_json" form data field.
            var content = new AttachmentJsonPayloadRestRequestContent<CreateMessageJsonRestRequestContent>(messageContent, attachments);
            task = client.ApiClient.CreateMessageAsync(channelId, content, options, cancellationToken);
        }
        else
        {
            task = client.ApiClient.CreateMessageAsync(channelId, messageContent, options, cancellationToken);
        }

        var model = await task.ConfigureAwait(false);
        return new TransientUserMessage(client, model);
    }

    public static async Task<IUserMessage> CrosspostMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.CrosspostMessageAsync(channelId, messageId, options, cancellationToken).ConfigureAwait(false);
        return new TransientUserMessage(client, model);
    }

    public static Task AddReactionAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(emoji);

        return client.ApiClient.AddReactionAsync(channelId, messageId, emoji.GetReactionFormat(), options, cancellationToken);
    }

    public static Task RemoveOwnReactionAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(emoji);

        return client.ApiClient.RemoveOwnReactionAsync(channelId, messageId, emoji.GetReactionFormat(), options, cancellationToken);
    }

    public static Task RemoveReactionAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji, Snowflake userId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(emoji);

        if (client.ApiClient.Token is BotToken botToken && botToken.Id == userId)
            return client.ApiClient.RemoveOwnReactionAsync(channelId, messageId, emoji.GetReactionFormat(), options, cancellationToken);

        return client.ApiClient.RemoveUserReactionAsync(channelId, messageId, emoji.GetReactionFormat(), userId, options, cancellationToken);
    }

    public static IPagedEnumerable<IUser> EnumerateReactions(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji, int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsNotNull(emoji);
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, messageId, emoji, limit, startFromId, options) = state;
            return new FetchReactionsPagedEnumerator(client, channelId, messageId, emoji, limit, startFromId, options, cancellationToken);
        }, (client, channelId, messageId, emoji, limit, startFromId, options));
    }

    public static Task<IReadOnlyList<IUser>> FetchReactionsAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji, int limit = Discord.Limits.Rest.FetchReactionsPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(emoji);

        if (limit == 0)
            return Task.FromResult(ReadOnlyList<IUser>.Empty);

        if (limit <= Discord.Limits.Rest.FetchReactionsPageSize)
            return client.InternalFetchReactionsAsync(channelId, messageId, emoji, limit, startFromId, options, cancellationToken);

        var enumerable = client.EnumerateReactions(channelId, messageId, emoji, limit, startFromId, options);
        return enumerable.FlattenAsync(cancellationToken);
    }

    internal static async Task<IReadOnlyList<IUser>> InternalFetchReactionsAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji emoji, int limit, Snowflake? startFromId,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var models = await client.ApiClient.FetchReactionsAsync(channelId, messageId, emoji.GetReactionFormat(), limit, startFromId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (x, client) => new TransientUser(client, x));
    }

    public static Task ClearReactionsAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, LocalEmoji? emoji = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (emoji == null)
            return client.ApiClient.ClearReactionsAsync(channelId, messageId, options, cancellationToken);

        return client.ApiClient.ClearEmojiReactionsAsync(channelId, messageId, emoji.GetReactionFormat(), options, cancellationToken);
    }

    public static async Task<IUserMessage> ModifyMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId, Action<ModifyMessageActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(action);

        var properties = new ModifyMessageActionProperties();
        action(properties);
        var messageContent = new ModifyMessageJsonRestRequestContent
        {
            Content = properties.Content,
            Embeds = Optional.Convert(properties.Embeds, models => models.Select(embed => embed.ToModel()).ToArray()),
            Flags = GetFlagsAdjustedForComponentsV2(properties.Flags, properties.Components.GetValueOrDefault()),
            AllowedMentions = Optional.Convert(properties.AllowedMentions, allowedMentions => allowedMentions.ToModel()),
            Attachments = Optional.Convert(properties.Attachments, localAttachments => localAttachments.Select(attachment => attachment.ToModel()).ToArray() as IList<PartialAttachmentJsonModel>),
            Components = Optional.Convert(properties.Components, models => models.Select(x => x.ToModel()).ToArray()),
            StickerIds = Optional.Convert(properties.StickerIds, x => x.ToArray())
        };

        Task<MessageJsonModel> task;
        if (properties.Attachments.TryGetFullAttachments(out var attachments))
        {
            // If there are attachments, we must send them via multipart HTTP content.
            // Our `messageContent` will be serialized into a "payload_json" form data field.
            var content = new AttachmentJsonPayloadRestRequestContent<ModifyMessageJsonRestRequestContent>(messageContent, attachments);
            task = client.ApiClient.ModifyMessageAsync(channelId, messageId, content, options, cancellationToken);
        }
        else
        {
            task = client.ApiClient.ModifyMessageAsync(channelId, messageId, messageContent, options, cancellationToken);
        }

        var model = await task.ConfigureAwait(false);
        return new TransientUserMessage(client, model);
    }

    public static Task DeleteMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteMessageAsync(channelId, messageId, options, cancellationToken);
    }

    public static IPagedEnumerable<Snowflake> EnumerateMessageDeletion(this IRestClient client,
        Snowflake channelId, IEnumerable<Snowflake> messageIds,
        IRestRequestOptions? options = null)
    {
        Guard.IsNotNull(messageIds);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, messageIds, options) = state;
            return new DeleteMessagesPagedEnumerator(client, channelId, messageIds, options, cancellationToken);
        }, (client, channelId, messageIds.ToArray(), options));
    }

    public static async Task DeleteMessagesAsync(this IRestClient client,
        Snowflake channelId, IEnumerable<Snowflake> messageIds,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(messageIds);

        var messages = messageIds.ToArray();
        if (messages.Length == 0)
            return;

        if (messages.Length == 1)
        {
            await client.DeleteMessageAsync(channelId, messages[0], options, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (messages.Length <= Discord.Limits.Rest.DeleteMessagesPageSize)
        {
            await client.InternalDeleteMessagesAsync(channelId, messages, options, cancellationToken).ConfigureAwait(false);
            return;
        }

        var enumerator = client.EnumerateMessageDeletion(channelId, messages, options).GetAsyncEnumerator(cancellationToken);
        await using (enumerator.ConfigureAwait(false))
        {
            // Exhaust the enumerator.
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            { }
        }
    }

    internal static Task InternalDeleteMessagesAsync(this IRestClient client,
        Snowflake channelId, ArraySegment<Snowflake> messageIds,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var content = new DeleteMessagesJsonRestRequestContent
        {
            Messages = messageIds
        };

        return client.ApiClient.DeleteMessagesAsync(channelId, content, options, cancellationToken);
    }

    public static Task SetOverwriteAsync(this IRestClient client,
        Snowflake channelId, LocalOverwrite overwrite,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        OptionalGuard.HasValue(overwrite.TargetId);
        OptionalGuard.HasValue(overwrite.TargetType);

        var permissions = overwrite.Permissions.GetValueOrDefault();
        var content = new SetOverwriteJsonRestRequestContent
        {
            Type = overwrite.TargetType.Value,
            Allow = permissions.Allowed,
            Deny = permissions.Denied
        };

        return client.ApiClient.SetOverwriteAsync(channelId, overwrite.TargetId.Value, content, options, cancellationToken);
    }

    public static Task DeleteOverwriteAsync(this IRestClient client,
        Snowflake channelId, Snowflake targetId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.DeleteOverwriteAsync(channelId, targetId, options, cancellationToken);
    }

    /// <summary>
    ///     Fetches the permissions of the member in the channel, including their roles and the channel's overwrites.
    ///     Threads use the overwrites of their parent channel.
    /// </summary>
    /// <remarks>
    ///     Set <paramref name="applyImplicitPermissions"/> to <see langword="false"/> to skip implicitly denying permissions
    ///     when the member is missing <see cref="Permissions.ViewChannels"/>, or <see cref="Permissions.Connect"/> in voice and stage channels.
    ///     Implicit permissions are never applied to bot members in the returned permissions, even though Discord enforces them for bots.
    /// </remarks>
    /// <returns>
    ///     The permissions of the member in the channel.
    /// </returns>
    public static async Task<Permissions> FetchChannelMemberPermissionsAsync(this IRestClient client,
        Snowflake channelId, Snowflake memberId, bool applyImplicitPermissions = true,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchChannelMemberPermissionsAsync(channelId, memberId, applyImplicitPermissions, options, cancellationToken).ConfigureAwait(false);
        return model.Permissions;
    }

    /// <summary>
    ///     Fetches the permissions of the role combined with the <c>@everyone</c> role in the channel, including their overwrites.
    ///     Threads use the overwrites of their parent channel.
    /// </summary>
    /// <remarks>
    ///     Set <paramref name="applyImplicitPermissions"/> to <see langword="false"/> to skip implicitly denying permissions
    ///     when the role is missing <see cref="Permissions.ViewChannels"/>, or <see cref="Permissions.Connect"/> in voice and stage channels.
    /// </remarks>
    /// <returns>
    ///     The permissions of the role in the channel.
    /// </returns>
    public static async Task<Permissions> FetchChannelRolePermissionsAsync(this IRestClient client,
        Snowflake channelId, Snowflake roleId, bool applyImplicitPermissions = true,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var model = await client.ApiClient.FetchChannelRolePermissionsAsync(channelId, roleId, applyImplicitPermissions, options, cancellationToken).ConfigureAwait(false);
        return model.Permissions;
    }

    public static async Task<IReadOnlyList<IInvite>> FetchChannelInvitesAsync(this IRestClient client,
        Snowflake channelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var models = await client.ApiClient.FetchChannelInvitesAsync(channelId, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (x, client) => TransientInvite.Create(client, x));
    }

    /// <summary>
    ///     Creates a channel invite.
    /// </summary>
    /// <param name="client"></param>
    /// <param name="channelId"></param>
    /// <param name="maxAge"> The max age of the invite. Defaults to 86400 seconds (24 hours). Pass <see cref="Timeout.InfiniteTimeSpan"/> for an indefinite invite. </param>
    /// <param name="maxUses"></param>
    /// <param name="isTemporaryMembership"></param>
    /// <param name="isUnique"></param>
    /// <param name="roleIds"> The IDs of the roles to assign to users upon accepting the invite. </param>
    /// <param name="targetUsers"> The IDs of the users able to accept the invite. </param>
    /// <param name="targetStreamUserId"> The ID of the user whose stream the voice channel invite displays. The user must be streaming in the channel. </param>
    /// <param name="targetApplicationId"> The ID of the embedded application the voice channel invite opens. Cannot be combined with <paramref name="targetStreamUserId"/>. </param>
    /// <param name="options"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static async Task<IInvite> CreateInviteAsync(this IRestClient client,
        Snowflake channelId, TimeSpan maxAge = default, int maxUses = 0, bool isTemporaryMembership = false, bool isUnique = false, IEnumerable<Snowflake>? roleIds = null, IEnumerable<Snowflake>? targetUsers = null,
        Snowflake? targetStreamUserId = null, Snowflake? targetApplicationId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (targetStreamUserId != null && targetApplicationId != null)
        {
            Throw.ArgumentException("An invite cannot target both a stream and an embedded application.", nameof(targetApplicationId));
        }

        var content = new CreateChannelInviteJsonRestRequestContent
        {
            MaxAge = maxAge != default
                ? maxAge != Timeout.InfiniteTimeSpan
                    ? (int) maxAge.TotalSeconds
                    : 0
                : 86400,
            MaxUses = maxUses,
            Temporary = isTemporaryMembership,
            Unique = isUnique
        };

        if (roleIds != null)
        {
            content.RoleIds = roleIds.ToArray();
        }

        if (targetStreamUserId != null)
        {
            content.TargetType = InviteTargetType.Stream;
            content.TargetUserId = targetStreamUserId.Value;
        }
        else if (targetApplicationId != null)
        {
            content.TargetType = InviteTargetType.EmbeddedApplication;
            content.TargetApplicationId = targetApplicationId.Value;
        }

        InviteJsonModel model;
        if (targetUsers != null)
        {
            var multipartContent = new CreateChannelInviteMultipartRestRequestContent
            {
                Payload = content,
                TargetUsersFile = CreateTargetUsersFile(targetUsers)
            };

            model = await client.ApiClient.CreateChannelInviteAsync(channelId, multipartContent, options, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            model = await client.ApiClient.CreateChannelInviteAsync(channelId, content, options, cancellationToken).ConfigureAwait(false);
        }

        return TransientInvite.Create(client, model);
    }

    public static async Task<IFollowedChannel> FollowNewsChannelAsync(this IRestClient client,
        Snowflake channelId, Snowflake targetChannelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var content = new FollowNewsChannelJsonRestRequestContent
        {
            WebhookChannelId = targetChannelId
        };

        var model = await client.ApiClient.FollowNewsChannelAsync(channelId, content, options, cancellationToken).ConfigureAwait(false);
        return new TransientFollowedChannel(client, model);
    }

    public static Task TriggerTypingAsync(this IRestClient client,
        Snowflake channelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.TriggerTypingAsync(channelId, options, cancellationToken);
    }

    /// <summary>
    ///     Begins typing in the specified channel, i.e. calls <see cref="TriggerTypingAsync"/> at an interval
    ///     until the returned <see cref="IDisposable"/> is disposed.
    /// </summary>
    /// <param name="client"> The REST client. </param>
    /// <param name="channelId"> The ID of the channel to begin typing in. </param>
    /// <param name="options"> The request options. </param>
    /// <param name="cancellationToken"> The cancellation token to observe. </param>
    /// <returns>
    ///     A disposable object that stops the typing.
    /// </returns>
    public static IDisposable BeginTyping(this IRestClient client,
        Snowflake channelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return new TypingRepeater(client, channelId, options, cancellationToken);
    }

    public static IPagedEnumerable<IRestPinnedUserMessage> EnumeratePinnedMessages(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, limit, startFromId, options) = state;
            return new FetchPinnedMessagesPagedEnumerator(client, channelId, limit, startFromId, options, cancellationToken);
        }, (client, channelId, limit, startFromId: startFromDate, options));
    }

    public static async Task<IReadOnlyList<IRestPinnedUserMessage>> FetchPinnedMessagesAsync(this IRestClient client,
        Snowflake channelId, int limit = Discord.Limits.Rest.FetchPinnedMessagesPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
            return ReadOnlyList<IRestPinnedUserMessage>.Empty;

        if (limit <= Discord.Limits.Rest.FetchPinnedMessagesPageSize)
            return (await client.InternalFetchPinnedMessagesAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false)).Messages;

        var enumerable = client.EnumeratePinnedMessages(channelId, limit, startFromDate, options);
        return await enumerable.FlattenAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<(bool HasMore, DateTimeOffset? LastPinnedAt, IReadOnlyList<IRestPinnedUserMessage> Messages)> InternalFetchPinnedMessagesAsync(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var model = await client.ApiClient.FetchPinnedMessagesAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false);
        return (model.HasMore, model.Items.Length > 0 ? model.Items[^1].PinnedAt : null, model.Items.ToReadOnlyList(client, static (pin, client) => new TransientRestPinnedUserMessage(client, pin.Message, pin.PinnedAt)));
    }

    public static Task PinMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.PinMessageAsync(channelId, messageId, options, cancellationToken);
    }

    public static Task UnpinMessageAsync(this IRestClient client,
        Snowflake channelId, Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.UnpinMessageAsync(channelId, messageId, options, cancellationToken);
    }

    public static async Task<IThreadChannel> CreatePublicThreadAsync(this IRestClient client,
        Snowflake channelId, string name, Snowflake? messageId = null, Action<CreateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new CreateThreadChannelActionProperties();
        action?.Invoke(properties);

        var content = new CreateThreadJsonRestRequestContent
        {
            Name = name,
            AutoArchiveDuration = Optional.Convert(properties.AutomaticArchiveDuration, x => (int) x.TotalMinutes),
            Type = Optional.Conditional(messageId == null, ChannelType.PublicThread),
            RateLimitPerUser = Optional.Convert(properties.Slowmode, x => (int?) x.TotalSeconds)
        };

        var model = await client.ApiClient.CreateThreadAsync(channelId, content, messageId, options, cancellationToken).ConfigureAwait(false);
        return new TransientThreadChannel(client, model);
    }

    public static async Task<IThreadChannel> CreatePrivateThreadAsync(this IRestClient client,
        Snowflake channelId, string name, Action<CreatePrivateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var properties = new CreatePrivateThreadChannelActionProperties();
        action?.Invoke(properties);

        var content = new CreateThreadJsonRestRequestContent
        {
            Name = name,
            AutoArchiveDuration = Optional.Convert(properties.AutomaticArchiveDuration, x => (int) x.TotalMinutes),
            Type = ChannelType.PrivateThread,
            Invitable = properties.AllowsInvitation,
            RateLimitPerUser = Optional.Convert(properties.Slowmode, x => (int?) x.TotalSeconds)
        };

        var model = await client.ApiClient.CreateThreadAsync(channelId, content, null, options, cancellationToken).ConfigureAwait(false);
        return new TransientThreadChannel(client, model);
    }

    public static async Task<IThreadChannel> CreateThreadPostAsync(this IRestClient client,
        Snowflake channelId, string name, LocalMessage message, Action<CreateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(message);

        var properties = new CreateThreadChannelActionProperties();
        action?.Invoke(properties);

        var messageContent = new CreateMessageJsonRestRequestContent
        {
            Content = message.Content,
            Nonce = message.Nonce,
            Tts = message.IsTextToSpeech,
            Embeds = Optional.Convert(message.Embeds, embeds => embeds.Select(embed => embed.ToModel()).ToArray()),
            AllowedMentions = Optional.Convert(message.AllowedMentions, allowedMentions => allowedMentions.ToModel()),
            MessageReference = Optional.Convert(message.Reference, reference => reference.ToModel()),
            Components = Optional.Convert(message.Components, components => components.Select(component => component.ToModel()).ToArray()),
            StickerIds = Optional.Convert(message.StickerIds, stickerIds => stickerIds.ToArray()),
            Flags = GetFlagsAdjustedForComponentsV2(message.Flags, message.Components.GetValueOrDefault()),
            Poll = Optional.Convert(message.Poll, poll => poll.ToModel()),
            EnforceNonce = message.ShouldEnforceNonce
        };

        var postContent = new CreateThreadPostJsonRestRequestContent
        {
            Name = name,
            AutoArchiveDuration = Optional.Convert(properties.AutomaticArchiveDuration, x => (int) x.TotalMinutes),
            RateLimitPerUser = Optional.Convert(properties.Slowmode, x => (int?) x.TotalSeconds),
            Message = messageContent,
            AppliedTags = Optional.Convert(properties.TagIds, tagIds => tagIds.ToArray())
        };

        Task<ChannelJsonModel> task;
        if (message.Attachments.TryGetValue(out var attachments) && attachments.Count != 0)
        {
            // If there are attachments, we must send them via multipart HTTP content.
            // Our `messageContent` will be serialized into a "payload_json" form data field.
            var content = new AttachmentJsonPayloadRestRequestContent<CreateThreadPostJsonRestRequestContent>(postContent, attachments);
            task = client.ApiClient.CreateThreadPostAsync(channelId, content, options, cancellationToken);
        }
        else
        {
            task = client.ApiClient.CreateThreadPostAsync(channelId, postContent, options, cancellationToken);
        }

        var model = await task.ConfigureAwait(false);
        return new TransientThreadChannel(client, model);
    }

    public static Task JoinThreadAsync(this IRestClient client,
        Snowflake threadId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.JoinThreadAsync(threadId, options, cancellationToken);
    }

    public static Task AddThreadMemberAsync(this IRestClient client,
        Snowflake threadId, Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.AddThreadMemberAsync(threadId, memberId, options, cancellationToken);
    }

    public static Task LeaveThreadAsync(this IRestClient client,
        Snowflake threadId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.LeaveThreadAsync(threadId, options, cancellationToken);
    }

    public static Task RemoveThreadMemberAsync(this IRestClient client,
        Snowflake threadId, Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        return client.ApiClient.RemoveThreadMemberAsync(threadId, memberId, options, cancellationToken);
    }

    public static async Task<IThreadMember?> FetchThreadMemberAsync(this IRestClient client,
        Snowflake threadId, Snowflake memberId,
        bool withMember = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var model = await client.ApiClient.FetchThreadMemberAsync(threadId, memberId, withMember, options, cancellationToken).ConfigureAwait(false);
            return new TransientThreadMember(client, model);
        }
        catch (RestApiException ex) when (ex.StatusCode == HttpResponseStatusCode.NotFound && ex.IsError(RestApiErrorCode.UnknownMember))
        {
            return null;
        }
    }

    public static IPagedEnumerable<IRestThreadMember> EnumerateThreadMembers(this IRestClient client,
        Snowflake threadId, int limit, Snowflake? startFromId = null,
        bool withMember = false,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, threadId, limit, startFromId, withMember, options) = state;
            return new FetchThreadMembersPagedEnumerator(client, threadId, limit, startFromId, withMember, options, cancellationToken);
        }, (client, threadId, limit, startFromId, withMember, options));
    }

    public static Task<IReadOnlyList<IRestThreadMember>> FetchThreadMembersAsync(this IRestClient client,
        Snowflake threadId, int limit = Discord.Limits.Rest.FetchThreadMembersPageSize, Snowflake? startFromId = null,
        bool withMember = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        if (limit == 0)
            return Task.FromResult(ReadOnlyList<IRestThreadMember>.Empty);

        if (limit <= Discord.Limits.Rest.FetchThreadMembersPageSize)
            return client.InternalFetchThreadMembersAsync(threadId, limit, startFromId, withMember, options, cancellationToken);

        var enumerator = client.EnumerateThreadMembers(threadId, limit, startFromId, withMember, options);
        return enumerator.FlattenAsync(cancellationToken);
    }

    internal static async Task<IReadOnlyList<IRestThreadMember>> InternalFetchThreadMembersAsync(this IRestClient client,
        Snowflake threadId, int limit, Snowflake? startFromId,
        bool withMember,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var models = await client.ApiClient.FetchThreadMembersAsync(threadId, limit, startFromId, withMember, options, cancellationToken).ConfigureAwait(false);
        return models.ToReadOnlyList(client, (model, state) =>
        {
            var client = state;
            return new TransientRestThreadMember(client, model);
        });
    }

    public static IPagedEnumerable<IThreadChannel> EnumeratePublicArchivedThreads(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, limit, startFromDate, options) = state;
            return new FetchArchivedThreadsPagedEnumerator(client, channelId, limit, startFromDate, true, options, cancellationToken);
        }, (client, channelId, limit, startFromDate, options));
    }

    public static async Task<IReadOnlyList<IThreadChannel>> FetchPublicArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit = Discord.Limits.Rest.FetchThreadsPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
            return ReadOnlyList<IThreadChannel>.Empty;

        if (limit <= Discord.Limits.Rest.FetchThreadsPageSize)
            return (await client.InternalFetchPublicArchivedThreadsAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false)).Threads;

        var enumerable = client.EnumeratePublicArchivedThreads(channelId, limit, startFromDate, options);
        return await enumerable.FlattenAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<(bool HasMore, IReadOnlyList<IThreadChannel> Threads)> InternalFetchPublicArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var model = await client.ApiClient.FetchPublicArchivedThreadsAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false);
        return CreateThreads(client, model);
    }

    public static IPagedEnumerable<IThreadChannel> EnumeratePrivateArchivedThreads(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, limit, startFromDate, options) = state;
            return new FetchArchivedThreadsPagedEnumerator(client, channelId, limit, startFromDate, false, options, cancellationToken);
        }, (client, channelId, limit, startFromDate, options));
    }

    public static async Task<IReadOnlyList<IThreadChannel>> FetchPrivateArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit = Discord.Limits.Rest.FetchThreadsPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
            return ReadOnlyList<IThreadChannel>.Empty;

        if (limit <= Discord.Limits.Rest.FetchThreadsPageSize)
            return (await client.InternalFetchPrivateArchivedThreadsAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false)).Threads;

        var enumerable = client.EnumeratePrivateArchivedThreads(channelId, limit, startFromDate, options);
        return await enumerable.FlattenAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<(bool HasMore, IReadOnlyList<IThreadChannel> Threads)> InternalFetchPrivateArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit, DateTimeOffset? startFromDate,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var model = await client.ApiClient.FetchPrivateArchivedThreadsAsync(channelId, limit, startFromDate, options, cancellationToken).ConfigureAwait(false);
        return CreateThreads(client, model);
    }

    public static IPagedEnumerable<IThreadChannel> EnumerateJoinedPrivateArchivedThreads(this IRestClient client,
        Snowflake channelId, int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        Guard.IsGreaterThanOrEqualTo(limit, 0);

        return PagedEnumerable.Create((state, cancellationToken) =>
        {
            var (client, channelId, limit, startFromId, options) = state;
            return new FetchJoinedPrivateArchivedThreadsPagedEnumerator(client, channelId, limit, startFromId, options, cancellationToken);
        }, (client, channelId, limit, startFromId, options));
    }

    public static async Task<IReadOnlyList<IThreadChannel>> FetchJoinedPrivateArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit = Discord.Limits.Rest.FetchThreadsPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (limit == 0)
            return ReadOnlyList<IThreadChannel>.Empty;

        if (limit <= Discord.Limits.Rest.FetchThreadsPageSize)
            return (await client.InternalFetchJoinedPrivateArchivedThreadsAsync(channelId, limit, startFromId, options, cancellationToken).ConfigureAwait(false)).Threads;

        var enumerable = client.EnumerateJoinedPrivateArchivedThreads(channelId, limit, startFromId, options);
        return await enumerable.FlattenAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<(bool HasMore, IReadOnlyList<IThreadChannel> Threads)> InternalFetchJoinedPrivateArchivedThreadsAsync(this IRestClient client,
        Snowflake channelId, int limit, Snowflake? startFromId,
        IRestRequestOptions? options, CancellationToken cancellationToken)
    {
        var model = await client.ApiClient.FetchJoinedPrivateArchivedThreadsAsync(channelId, limit, startFromId, options, cancellationToken).ConfigureAwait(false);
        return CreateThreads(client, model);
    }

    private static (bool HasMore, IReadOnlyList<IThreadChannel> Threads) CreateThreads(IRestClient client, ThreadListJsonModel model)
    {
        static ChannelJsonModel MatchMemberToThread(ChannelJsonModel threadModel, ThreadMemberJsonModel[] memberModels)
        {
            foreach (var memberModel in memberModels)
            {
                if (memberModel.Id == threadModel.Id)
                {
                    threadModel.Member = memberModel;
                    return threadModel;
                }
            }

            return threadModel;
        }

        return (model.HasMore, model.Threads.ToReadOnlyList((client, model.Members), (threadModel, state) =>
        {
            var (client, memberModels) = state;
            return new TransientThreadChannel(client, MatchMemberToThread(threadModel, memberModels));
        }));
    }

    private static Optional<MessageFlags> GetFlagsAdjustedForComponentsV2(Optional<MessageFlags> flags, IEnumerable<LocalComponent>? components)
    {
        if (!flags.GetValueOrDefault().HasFlag(MessageFlags.UsesComponentsV2))
        {
            if (IsComponentsV2FlagNeeded(components))
            {
                return flags.GetValueOrDefault() | MessageFlags.UsesComponentsV2;
            }
        }

        return flags;
    }

    private static bool IsComponentsV2FlagNeeded(IEnumerable<LocalComponent>? components)
    {
        return components != null && (components.Any(static component => IsOrContainsComponentV2(component)) || components.Count() > 5);
    }

    private static bool IsOrContainsComponentV2(LocalComponent component)
    {
        if (component is LocalRowComponent row)
        {
            return row.Components.GetValueOrDefault()?.Any(static child => child.IsComponentV2()) == true;
        }

        return component.IsComponentV2();
    }
}
