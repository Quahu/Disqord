using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Disqord.Rest.Pagination;
using Qommon;

namespace Disqord.Rest;

public static partial class RestEntityExtensions
{
    public static Task<ITextChannel> ModifyAsync(this ITextChannel channel,
        Action<ModifyTextChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyTextChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task<IVoiceChannel> ModifyAsync(this IVoiceChannel channel,
        Action<ModifyVoiceChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyVoiceChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task<IStageChannel> ModifyAsync(this IStageChannel channel,
        Action<ModifyStageChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyStageChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task SetStatusAsync(this IVoiceChannel channel,
        string? status,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.SetVoiceChannelStatusAsync(channel.Id, status, options, cancellationToken);
    }

    public static Task<IForumChannel> ModifyAsync(this IForumChannel channel,
        Action<ModifyForumChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyForumChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task<IMediaChannel> ModifyAsync(this IMediaChannel channel,
        Action<ModifyMediaChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyMediaChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task<ICategoryChannel> ModifyAsync(this ICategoryChannel channel,
        Action<ModifyCategoryChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyCategoryChannelAsync(channel.Id, action, options, cancellationToken);
    }

    public static Task<IThreadChannel> ModifyAsync(this IThreadChannel thread,
        Action<ModifyThreadChannelActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.ModifyThreadChannelAsync(thread.Id, action, options, cancellationToken);
    }

    public static Task DeleteAsync(this IChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.DeleteChannelAsync(channel.Id, options, cancellationToken);
    }

    public static IPagedEnumerable<IMessage> EnumerateMessages(this IMessageChannel channel,
        int limit, FetchDirection direction = FetchDirection.Before, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumerateMessages(channel.Id, limit, direction, startFromId, options);
    }

    public static Task<IReadOnlyList<IMessage>> FetchMessagesAsync(this IMessageChannel channel,
        int limit = Discord.Limits.Rest.FetchMessagesPageSize, FetchDirection direction = FetchDirection.Before, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchMessagesAsync(channel.Id, limit, direction, startFromId, options, cancellationToken);
    }

    public static Task<IMessage?> FetchMessageAsync(this IMessageChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchMessageAsync(channel.Id, messageId, options, cancellationToken);
    }

    public static Task<IUserMessage> SendMessageAsync(this IMessageChannel channel,
        LocalMessage message,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.SendMessageAsync(channel.Id, message, options, cancellationToken);
    }

    public static Task<IUserMessage> CrosspostMessageAsync(this ITextChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (!channel.IsNews)
            throw new ArgumentException("This text channel must be a news channel to have messages crossposted from it.", nameof(channel));

        var client = channel.GetRestClient();
        return client.CrosspostMessageAsync(channel.Id, messageId, options, cancellationToken);
    }

    public static Task AddReactionAsync(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji emoji,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.AddReactionAsync(channel.Id, messageId, emoji, options, cancellationToken);
    }

    public static Task RemoveOwnReactionAsync(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji emoji,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.RemoveOwnReactionAsync(channel.Id, messageId, emoji, options, cancellationToken);
    }

    public static Task RemoveReactionAsync(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji emoji, Snowflake userId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.RemoveReactionAsync(channel.Id, messageId, emoji, userId, options, cancellationToken);
    }

    public static IPagedEnumerable<IUser> EnumerateReactions(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji emoji, int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumerateReactions(channel.Id, messageId, emoji, limit, startFromId, options);
    }

    public static Task<IReadOnlyList<IUser>> FetchReactionsAsync(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji emoji, int limit = Discord.Limits.Rest.FetchReactionsPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchReactionsAsync(channel.Id, messageId, emoji, limit, startFromId, options, cancellationToken);
    }

    public static Task ClearReactionsAsync(this IMessageChannel channel,
        Snowflake messageId, LocalEmoji? emoji = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ClearReactionsAsync(channel.Id, messageId, emoji, options, cancellationToken);
    }

    public static Task<IUserMessage> ModifyMessageAsync(this IMessageChannel channel,
        Snowflake messageId, Action<ModifyMessageActionProperties> action,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.ModifyMessageAsync(channel.Id, messageId, action, options, cancellationToken);
    }

    public static Task DeleteMessageAsync(this IMessageChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.DeleteMessageAsync(channel.Id, messageId, options, cancellationToken);
    }

    public static IPagedEnumerable<Snowflake> EnumerateMessageDeletion(this IMessageGuildChannel channel,
        IEnumerable<Snowflake> messageIds,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumerateMessageDeletion(channel.Id, messageIds, options);
    }

    public static Task DeleteMessagesAsync(this IMessageGuildChannel channel,
        IEnumerable<Snowflake> messageIds,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.DeleteMessagesAsync(channel.Id, messageIds, options, cancellationToken);
    }

    public static Task SetOverwriteAsync(this IGuildChannel channel,
        LocalOverwrite overwrite,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.SetOverwriteAsync(channel.Id, overwrite, options, cancellationToken);
    }

    public static Task DeleteOverwriteAsync(this IGuildChannel channel,
        Snowflake targetId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.DeleteOverwriteAsync(channel.Id, targetId, options, cancellationToken);
    }

    public static Task<Permissions> FetchMemberPermissionsAsync(this IGuildChannel channel,
        Snowflake memberId, bool applyImplicitPermissions = true,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchChannelMemberPermissionsAsync(channel.Id, memberId, applyImplicitPermissions, options, cancellationToken);
    }

    public static Task<Permissions> FetchRolePermissionsAsync(this IGuildChannel channel,
        Snowflake roleId, bool applyImplicitPermissions = true,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchChannelRolePermissionsAsync(channel.Id, roleId, applyImplicitPermissions, options, cancellationToken);
    }

    public static Task<IReadOnlyList<IInvite>> FetchInvitesAsync(this IGuildChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchChannelInvitesAsync(channel.Id, options, cancellationToken);
    }

    public static Task<IInvite> CreateInviteAsync(this IGuildChannel channel,
        TimeSpan maxAge = default, int maxUses = 0, bool isTemporaryMembership = false, bool isUnique = false, IEnumerable<Snowflake>? roleIds = null, IEnumerable<Snowflake>? targetUsers = null,
        Snowflake? targetStreamUserId = null, Snowflake? targetApplicationId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreateInviteAsync(channel.Id, maxAge, maxUses, isTemporaryMembership, isUnique, roleIds, targetUsers, targetStreamUserId, targetApplicationId, options, cancellationToken);
    }

    public static Task<IFollowedChannel> FollowAsync(this ITextChannel channel,
        Snowflake targetChannelId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (!channel.IsNews)
            throw new ArgumentException("This text channel must be a news channel to follow it.", nameof(channel));

        var client = channel.GetRestClient();
        return client.FollowNewsChannelAsync(channel.Id, targetChannelId, options, cancellationToken);
    }

    public static Task TriggerTypingAsync(this IMessageChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.TriggerTypingAsync(channel.Id, options, cancellationToken);
    }

    public static IDisposable BeginTyping(this IMessageChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.BeginTyping(channel.Id, options, cancellationToken);
    }

    public static IPagedEnumerable<IRestPinnedUserMessage> EnumeratePinnedMessages(this IMessageChannel channel,
        int limit, FetchDirection direction = FetchDirection.Before, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        if (direction != FetchDirection.Before)
        {
            Throw.ArgumentException("Discord's pinned messages endpoint only supports fetching before a given date.", nameof(direction));
        }

        var client = channel.GetRestClient();
        return client.EnumeratePinnedMessages(channel.Id, limit, startFromDate, options);
    }

    public static Task<IReadOnlyList<IRestPinnedUserMessage>> FetchPinnedMessagesAsync(this IMessageChannel channel,
        int limit = Discord.Limits.Rest.FetchPinnedMessagesPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchPinnedMessagesAsync(channel.Id, limit, startFromDate, options, cancellationToken);
    }

    public static Task PinMessageAsync(this IMessageChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.PinMessageAsync(channel.Id, messageId, options, cancellationToken);
    }

    public static Task UnpinMessageAsync(this IMessageChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.UnpinMessageAsync(channel.Id, messageId, options, cancellationToken);
    }

    /*
     * Webhooks
     */
    public static Task<IWebhook> CreateWebhookAsync(this IMessageChannel channel,
        string name, Action<CreateWebhookActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreateWebhookAsync(channel.Id, name, action, options, cancellationToken);
    }

    public static Task<IReadOnlyList<IWebhook>> FetchWebhooksAsync(this IMessageChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchChannelWebhooksAsync(channel.Id, options, cancellationToken);
    }

    /*
     * Threads
     */
    public static Task<IThreadChannel> CreatePublicThreadAsync(this ITextChannel channel,
        string name, Snowflake? messageId = null, Action<CreateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreatePublicThreadAsync(channel.Id, name, messageId, action, options, cancellationToken);
    }

    public static Task<IThreadChannel> CreatePrivateThreadAsync(this ITextChannel channel,
        string name, Action<CreatePrivateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreatePrivateThreadAsync(channel.Id, name, action, options, cancellationToken);
    }

    public static Task<IThreadChannel> CreateThreadPostAsync(this IMediaChannel channel,
        string name, LocalMessage message, Action<CreateThreadChannelActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreateThreadPostAsync(channel.Id, name, message, action, options, cancellationToken);
    }

    public static Task JoinAsync(this IThreadChannel thread,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.JoinThreadAsync(thread.Id, options, cancellationToken);
    }

    public static Task AddMemberAsync(this IThreadChannel thread,
        Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.AddThreadMemberAsync(thread.Id, memberId, options, cancellationToken);
    }

    public static Task LeaveAsync(this IThreadChannel thread,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.LeaveThreadAsync(thread.Id, options, cancellationToken);
    }

    public static Task RemoveMemberAsync(this IThreadChannel thread,
        Snowflake memberId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.RemoveThreadMemberAsync(thread.Id, memberId, options, cancellationToken);
    }

    public static Task<IThreadMember?> FetchMemberAsync(this IThreadChannel thread,
        Snowflake memberId,
        bool withMember = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.FetchThreadMemberAsync(thread.Id, memberId, withMember, options, cancellationToken);
    }

    public static IPagedEnumerable<IRestThreadMember> EnumerateMembers(this IThreadChannel thread,
        int limit, Snowflake? startFromId = null,
        bool withMember = false,
        IRestRequestOptions? options = null)
    {
        var client = thread.GetRestClient();
        return client.EnumerateThreadMembers(thread.Id, limit, startFromId, withMember, options);
    }

    public static Task<IReadOnlyList<IRestThreadMember>> FetchMembersAsync(this IThreadChannel thread,
        int limit = Discord.Limits.Rest.FetchThreadMembersPageSize, Snowflake? startFromId = null,
        bool withMember = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = thread.GetRestClient();
        return client.FetchThreadMembersAsync(thread.Id, limit, startFromId, withMember, options, cancellationToken);
    }

    public static IPagedEnumerable<IThreadChannel> EnumeratePublicArchivedThreads(this ITextChannel channel,
        int limit, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumeratePublicArchivedThreads(channel.Id, limit, startFromDate, options);
    }

    public static Task<IReadOnlyList<IThreadChannel>> FetchPublicArchivedThreadsAsync(this ITextChannel channel,
        int limit = Discord.Limits.Rest.FetchThreadsPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchPublicArchivedThreadsAsync(channel.Id, limit, startFromDate, options, cancellationToken);
    }

    public static IPagedEnumerable<IThreadChannel> EnumeratePrivateArchivedThreads(this ITextChannel channel,
        int limit, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumeratePrivateArchivedThreads(channel.Id, limit, startFromDate, options);
    }

    public static Task<IReadOnlyList<IThreadChannel>> FetchPrivateArchivedThreadsAsync(this ITextChannel channel,
        int limit = Discord.Limits.Rest.FetchThreadsPageSize, DateTimeOffset? startFromDate = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchPrivateArchivedThreadsAsync(channel.Id, limit, startFromDate, options, cancellationToken);
    }

    public static IPagedEnumerable<IThreadChannel> EnumerateJoinedPrivateArchivedThreads(this ITextChannel channel,
        int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumerateJoinedPrivateArchivedThreads(channel.Id, limit, startFromId, options);
    }

    public static Task<IReadOnlyList<IThreadChannel>> FetchJoinedPrivateArchivedThreadsAsync(this ITextChannel channel,
        int limit = Discord.Limits.Rest.FetchThreadsPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchJoinedPrivateArchivedThreadsAsync(channel.Id, limit, startFromId, options, cancellationToken);
    }

    /*
     * Stages
     */
    public static Task<IStage> CreateStageAsync(this IStageChannel channel,
        string topic, Action<CreateStageActionProperties>? action = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.CreateStageAsync(channel.Id, topic, action, options, cancellationToken);
    }

    public static Task<IStage?> FetchStageAsync(this IStageChannel channel,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchStageAsync(channel.Id, options, cancellationToken);
    }

    /*
     * Polls
     */
    public static IPagedEnumerable<IUser> EnumeratePollAnswerVoters(this IMessageChannel channel,
        Snowflake messageId, int answerId, int limit, Snowflake? startFromId = null,
        IRestRequestOptions? options = null)
    {
        var client = channel.GetRestClient();
        return client.EnumeratePollAnswerVoters(channel.Id, messageId, answerId, limit, startFromId, options);
    }

    public static Task<IReadOnlyList<IUser>> FetchPollAnswerVotersAsync(this IMessageChannel channel,
        Snowflake messageId, int answerId, int limit = Discord.Limits.Rest.FetchPollAnswerVotersPageSize, Snowflake? startFromId = null,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.FetchPollAnswerVotersAsync(channel.Id, messageId, answerId, limit, startFromId, options, cancellationToken);
    }

    public static Task EndPollAsync(this IMessageChannel channel,
        Snowflake messageId,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        var client = channel.GetRestClient();
        return client.EndPollAsync(channel.Id, messageId, options, cancellationToken);
    }

    /// <summary>
    ///     Enumerates messages matching the search criteria in the guild this channel belongs to.
    /// </summary>
    /// <remarks>
    ///     This overwrites <see cref="LocalMessageSearch.ChannelIds"/> to restrict results to this channel
    ///     and overwrites <see cref="LocalMessageSearch.IncludesAgeRestrictedChannels"/> based on <see cref="IAgeRestrictableChannel.IsAgeRestricted"/>.
    /// </remarks>
    /// <inheritdoc cref="RestClientExtensions.EnumerateMessageSearches"/>
    public static IAsyncEnumerable<IMessageSearchResponse> EnumerateMessageSearches(this IMessageGuildChannel channel,
        LocalMessageSearch search, int limit,
        MessageSearchSortMode sortBy = MessageSearchSortMode.Timestamp,
        MessageSearchSortOrder sortOrder = MessageSearchSortOrder.Descending,
        Snowflake? afterId = null, Snowflake? beforeId = null,
        bool waitUntilIndexReady = false,
        IRestRequestOptions? options = null)
    {
        search.ChannelIds = new[] { channel.Id };
        search.IncludesAgeRestrictedChannels = (channel as IAgeRestrictableChannel)?.IsAgeRestricted ?? false;

        var client = channel.GetRestClient();
        return client.EnumerateMessageSearches(channel.GuildId, search, limit, sortBy, sortOrder, afterId, beforeId, waitUntilIndexReady, options);
    }

    /// <summary>
    ///     Searches for messages matching the search criteria in the guild this channel belongs to.
    /// </summary>
    /// <remarks>
    ///     This overwrites <see cref="LocalMessageSearch.ChannelIds"/> to restrict results to this channel
    ///     and overwrites <see cref="LocalMessageSearch.IncludesAgeRestrictedChannels"/> based on <see cref="IAgeRestrictableChannel.IsAgeRestricted"/>.
    /// </remarks>
    /// <inheritdoc cref="RestClientExtensions.SearchMessagesAsync"/>
    public static Task<IMessageSearchResponse> SearchMessagesAsync(this IMessageGuildChannel channel,
        LocalMessageSearch search,
        int limit = Discord.Limits.Rest.SearchMessagesPageSize,
        MessageSearchSortMode sortBy = MessageSearchSortMode.Timestamp,
        MessageSearchSortOrder sortOrder = MessageSearchSortOrder.Descending,
        Snowflake? afterId = null, Snowflake? beforeId = null,
        bool waitUntilIndexReady = false,
        IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        search.ChannelIds = new[] { channel.Id };
        search.IncludesAgeRestrictedChannels = (channel as IAgeRestrictableChannel)?.IsAgeRestricted ?? false;

        var client = channel.GetRestClient();
        return client.SearchMessagesAsync(channel.GuildId, search, limit, sortBy, sortOrder, afterId, beforeId, waitUntilIndexReady, options, cancellationToken);
    }
}
