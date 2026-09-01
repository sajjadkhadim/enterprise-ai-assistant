using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace EnterpriseAI.IntegrationTests.AI;

public sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new
            {
                response = new
                {
                    message = "Hello from the AI service.",
                    model = "gemma3:1b"
                }
            })
        };

        return Task.FromResult(response);
    }
}