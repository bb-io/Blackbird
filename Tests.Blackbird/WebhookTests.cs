using Apps.Blackbird.Webhooks.Handlers;
using Apps.Blackbird.Webhooks.Models;

namespace Tests.Blackbird;

[TestClass]
public class WebhookTests : TestBase
{
    [TestMethod]
    public async Task FlightFailed_SubscribeThenUnsubscribe_ReturnsSuccess()
    {
        var handler = new FlightFailedWebhookHandler(InvocationContext, new BirdWebhookRequest { NestId = "1" });
        var values = new Dictionary<string, string>
        {
            ["payloadUrl"] = "https://example.com/blackbird/tests/flight-failed"
        };

        await handler.SubscribeAsync(Creds, values);
        await handler.UnsubscribeAsync(Creds, values);
    }

    [TestMethod]
    public async Task FlightFailed_SubscribeThenUnsubscribe_ReturnsSuccess_for_every_nest()
    {
        var handler = new FlightFailedWebhookHandler(InvocationContext, new BirdWebhookRequest {  });
        var values = new Dictionary<string, string>
        {
            ["payloadUrl"] = "https://example.com/blackbird/tests/flight-failed"
        };

        await handler.SubscribeAsync(Creds, values);
        await handler.UnsubscribeAsync(Creds, values);
    }
}
