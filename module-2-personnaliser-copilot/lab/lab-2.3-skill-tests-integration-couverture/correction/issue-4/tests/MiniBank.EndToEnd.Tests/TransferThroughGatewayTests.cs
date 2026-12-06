using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Xunit;

namespace MiniBank.EndToEnd.Tests;

public class TransferThroughGatewayTests
{
    [Fact]
    public async Task A_cross_currency_transfer_goes_through_gateway_transfers_and_fxrates()
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MiniBank_AppHost>(ct);
        await using var app = await builder.BuildAsync(ct);
        await app.StartAsync(ct);
        await app.ResourceNotifications.WaitForResourceHealthyAsync("gateway", ct);
        var client = app.CreateHttpClient("gateway");

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0016", amount = 425m }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        Assert.Equal("USD", body.RootElement.GetProperty("targetCurrency").GetString());
        Assert.Equal("EUR", body.RootElement.GetProperty("fxQuote").GetProperty("from").GetString());
    }
}
