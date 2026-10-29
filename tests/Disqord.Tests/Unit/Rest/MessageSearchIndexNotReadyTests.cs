using System.Text;
using Disqord.Http;
using Disqord.Rest;
using Disqord.Rest.Api;
using Disqord.Rest.Api.Default;
using Disqord.Serialization.Json.Default;
using Disqord.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Disqord.Tests.Unit.Rest;

public class MessageSearchIndexNotReadyTests
{
    private const string SearchResultsBody = """{"total_results":1,"doing_deep_historical_index":false,"messages":[[{"id":"1","channel_id":"2","hit":true}]]}""";

    private static readonly Snowflake GuildId = new(1234UL);

    [Test]
    public void SearchMessagesAsync_IndexNotReadyWithoutWaiting_ThrowsSearchMessagesError()
    {
        // Arrange
        var rateLimiter = new FakeRestRateLimiter
        {
            HttpResponses = [IndexNotReady("2")]
        };

        var client = new FakeRestClient(CreateApiClient(rateLimiter));

        // Act & Assert
        var exception = Assert.ThrowsAsync<RestApiException>(async () => await client.SearchMessagesAsync(GuildId, new LocalMessageSearch(), waitUntilIndexReady: false));
        Assert.That(exception!.StatusCode, Is.EqualTo(HttpResponseStatusCode.Accepted));
        Assert.That(exception.IsError(RestApiErrorCode.SearchMessagesError), Is.True);
    }

    [Test]
    public async Task SearchMessagesAsync_IndexNotReadyWhileWaiting_RetriesUntilResults()
    {
        // Arrange
        var rateLimiter = new FakeRestRateLimiter
        {
            HttpResponses = [IndexNotReady("0.01"), Ok(SearchResultsBody)]
        };

        var client = new FakeRestClient(CreateApiClient(rateLimiter));

        // Act
        var response = await client.SearchMessagesAsync(GuildId, new LocalMessageSearch(), waitUntilIndexReady: true);

        // Assert
        Assert.That(rateLimiter.Requests, Has.Count.EqualTo(2));
        Assert.That(response.FoundMessages.Select(static foundMessage => foundMessage.Message.Id), Is.EqualTo(new[]
        {
            new Snowflake(1UL)
        }));
    }

    [TestCase("60")]
    [TestCase("0")]
    [TestCase("null")]
    [TestCase(null)]
    public async Task SearchMessagesAsync_IndexNotReadyWhileWaiting_WaitsBeforeRetrying(string? retryAfterJson)
    {
        // Arrange
        var rateLimiter = new FakeRestRateLimiter
        {
            HttpResponses = [IndexNotReady(retryAfterJson), Ok(SearchResultsBody)]
        };

        var client = new FakeRestClient(CreateApiClient(rateLimiter));
        using var cancellationTokenSource = new CancellationTokenSource();

        // Act
        var searchTask = client.SearchMessagesAsync(GuildId, new LocalMessageSearch(), waitUntilIndexReady: true, cancellationToken: cancellationTokenSource.Token);
        var isCompletedBeforeRetryAfter = searchTask.IsCompleted;
        var requestCountBeforeRetryAfter = rateLimiter.Requests.Count;
        await cancellationTokenSource.CancelAsync();

        // Assert
        Assert.That(isCompletedBeforeRetryAfter, Is.False);
        Assert.That(requestCountBeforeRetryAfter, Is.EqualTo(1));
        Assert.CatchAsync<OperationCanceledException>(async () => await searchTask);
    }

    [Test]
    public async Task FetchMessageAsync_AcceptedResponse_ReturnsModel()
    {
        // Arrange
        var rateLimiter = new FakeRestRateLimiter
        {
            HttpResponses =
            [
                new FakeHttpResponse
                {
                    StatusCode = HttpResponseStatusCode.Accepted,
                    ReasonPhrase = "Accepted",
                    Body = Encoding.UTF8.GetBytes("""{"id":"1","channel_id":"2"}""")
                }
            ]
        };

        var apiClient = CreateApiClient(rateLimiter);

        // Act
        var model = await apiClient.FetchMessageAsync(new Snowflake(2UL), new Snowflake(1UL));

        // Assert
        Assert.That(model.Id, Is.EqualTo(new Snowflake(1UL)));
    }

    private static FakeHttpResponse IndexNotReady(string? retryAfterJson)
    {
        var retryAfterProperty = retryAfterJson != null
            ? $$""","retry_after":{{retryAfterJson}}"""
            : "";

        return new FakeHttpResponse
        {
            StatusCode = HttpResponseStatusCode.Accepted,
            ReasonPhrase = "Accepted",
            Body = Encoding.UTF8.GetBytes($$"""{"message":"Index not yet available. Try again later","code":110000,"documents_indexed":0{{retryAfterProperty}}}""")
        };
    }

    private static FakeHttpResponse Ok(string body)
    {
        return new FakeHttpResponse
        {
            StatusCode = HttpResponseStatusCode.OK,
            ReasonPhrase = "OK",
            Body = Encoding.UTF8.GetBytes(body)
        };
    }

    private static DefaultRestApiClient CreateApiClient(FakeRestRateLimiter rateLimiter)
    {
        return new DefaultRestApiClient(
            Options.Create(new DefaultRestApiClientConfiguration()),
            NullLogger<DefaultRestApiClient>.Instance,
            Token.Bot("MjM4NDk0NzU2NTIxMzc3Nzky.CunGFQ.wUILz7z6HoJzVeq6pyHPmVgQgV4"),
            rateLimiter,
            new FakeRestRequester(),
            new DefaultJsonSerializer());
    }
}
