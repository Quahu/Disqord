using Disqord.Models;
using Disqord.Rest;
using Disqord.Rest.Api;
using Disqord.Serialization.Json;
using Disqord.Serialization.Json.Default;
using Disqord.Tests.Fakes;
using Microsoft.Extensions.Logging;

namespace Disqord.Tests.Unit.Rest;

public class MessageSearchPaginationTests
{
    private static readonly Snowflake GuildId = new(1234UL);

    private static readonly DefaultJsonSerializer Serializer = new();

    [Test]
    public async Task EnumerateMessageSearches_ShortPageBeforeEnd_ContinuesUntilEmptyPage()
    {
        // Arrange
        var apiClient = new RecordingSearchApiClient(CreatePage(firstMessageId: 1, hitCount: 25),
            CreatePage(firstMessageId: 26, hitCount: 24),
            CreatePage(firstMessageId: 50, hitCount: 25));

        var client = new FakeRestClient(apiClient);

        // Act
        var pageHitCounts = new List<int>();
        await foreach (var page in client.EnumerateMessageSearches(GuildId, new LocalMessageSearch(), limit: 10000))
        {
            pageHitCounts.Add(page.FoundMessages.Count);
        }

        // Assert
        Assert.That(pageHitCounts, Is.EqualTo(new[]
        {
            25,
            24,
            25
        }));

        Assert.That(apiClient.RequestCount, Is.EqualTo(4));
    }

    [Test]
    public async Task EnumerateMessageSearches_PageExceedsRequestedSize_EndsAtLimit()
    {
        // Arrange
        var apiClient = new RecordingSearchApiClient(CreatePage(firstMessageId: 1, hitCount: 25),
            CreatePage(firstMessageId: 26, hitCount: 6));

        var client = new FakeRestClient(apiClient);

        // Act
        var pageHitCounts = new List<int>();
        await foreach (var page in client.EnumerateMessageSearches(GuildId, new LocalMessageSearch(), limit: 30))
        {
            pageHitCounts.Add(page.FoundMessages.Count);
        }

        // Assert
        Assert.That(pageHitCounts, Is.EqualTo(new[]
        {
            25,
            6
        }));

        Assert.That(apiClient.RequestCount, Is.EqualTo(2));
    }

    [Test]
    public async Task SearchMessagesAsync_ShortPageBeforeEnd_ReturnsAllHits()
    {
        // Arrange
        var apiClient = new RecordingSearchApiClient(CreatePage(firstMessageId: 1, hitCount: 25),
            CreatePage(firstMessageId: 26, hitCount: 24),
            CreatePage(firstMessageId: 50, hitCount: 25));

        var client = new FakeRestClient(apiClient);

        // Act
        var response = await client.SearchMessagesAsync(GuildId, new LocalMessageSearch(), limit: 100);

        // Assert
        var expectedMessageIds = Enumerable.Range(1, 74).Select(static id => new Snowflake((ulong) id));
        Assert.That(response.FoundMessages.Select(static foundMessage => foundMessage.Message.Id), Is.EqualTo(expectedMessageIds));
    }

    private static MessageSearchResponseJsonModel CreatePage(int firstMessageId, int hitCount)
    {
        var messageGroups = new MessageJsonModel[hitCount][];
        for (var index = 0; index < hitCount; index++)
        {
            var message = new MessageJsonModel
            {
                Id = new Snowflake((ulong) (firstMessageId + index))
            };

            message["hit"] = Serializer.GetJsonNode(true);
            messageGroups[index] = [message];
        }

        return new MessageSearchResponseJsonModel
        {
            Messages = messageGroups
        };
    }

    private sealed class RecordingSearchApiClient(params MessageSearchResponseJsonModel[] pages) : IRestApiClient
    {
        public int RequestCount { get; private set; }

        public Token Token => throw new NotSupportedException();

        public ILogger Logger => throw new NotSupportedException();

        public IRestRateLimiter RateLimiter => throw new NotSupportedException();

        public IRestRequester Requester => throw new NotSupportedException();

        public IJsonSerializer Serializer => throw new NotSupportedException();

        private readonly Queue<MessageSearchResponseJsonModel> _pages = new(pages);

        public Task ExecuteAsync(IFormattedRoute route, IRestRequestContent? content = null,
            IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<TModel> ExecuteAsync<TModel>(IFormattedRoute route, IRestRequestContent? content = null,
            IRestRequestOptions? options = null, CancellationToken cancellationToken = default)
            where TModel : class
        {
            RequestCount++;

            var page = _pages.Count > 0
                ? _pages.Dequeue()
                : new MessageSearchResponseJsonModel
                {
                    Messages = []
                };

            return Task.FromResult((TModel) (object) page);
        }
    }
}
