using A2A;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

internal sealed class ProtocolClient
{
    private readonly Uri _baseUrl;
    public ProtocolClient(string baseUrl)
    {
        _baseUrl = new Uri(baseUrl, UriKind.Absolute);
        if (!_baseUrl.IsLoopback || _baseUrl.Scheme is not ("http" or "https"))
            throw new InvalidOperationException("The demo protocols service must be on loopback.");
    }

    public async Task<string> GetAcceptanceCriteriaAsync(CancellationToken token)
    {
        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(_baseUrl, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        });
        await using var client = await McpClient.CreateAsync(transport, cancellationToken: token);
        var result = await client.CallToolAsync("get_acceptance_criteria", new Dictionary<string, object?>(), cancellationToken: token);
        if (result.IsError == true) throw new InvalidOperationException("MCP tool failed.");
        return result.Content.OfType<TextContentBlock>().First().Text;
    }

    public async Task<string> ReviewAsync(string proposal, CancellationToken token)
    {
        var client = new A2AClient(new Uri(_baseUrl, "/a2a"));
        var response = await client.SendMessageAsync(new SendMessageRequest
        {
            Message = new Message { MessageId = Guid.NewGuid().ToString("N"), Role = A2A.Role.User, Parts = [Part.FromText(proposal)] }
        }, cancellationToken: token);
        if (response.PayloadCase != SendMessageResponseCase.Message) throw new InvalidOperationException("Expected a synchronous A2A policy response.");
        return response.Message!.Parts[0].Text ?? throw new InvalidOperationException("Missing A2A review.");
    }
}
