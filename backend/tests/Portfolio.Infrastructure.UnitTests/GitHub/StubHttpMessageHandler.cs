namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> respondToRequest) : HttpMessageHandler
{
    private readonly List<Uri> receivedRequestUrls = [];

    public IReadOnlyList<Uri> ReceivedRequestUrls => receivedRequestUrls;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        receivedRequestUrls.Add(request.RequestUri!);

        return Task.FromResult(respondToRequest(request));
    }
}
