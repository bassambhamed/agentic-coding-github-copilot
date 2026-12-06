using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Application;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class DailyLimitEndpointTests
{
    [Fact]
    public async Task Get_limits_returns_the_remaining_amount_of_the_day()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 20_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/transfers", new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 2_500m }, ct);

        var limit = await client.GetFromJsonAsync<DailyLimitDto>("/api/transfers/limits/ACC-0001", ct);

        Assert.Equal(10_000m, limit!.DailyLimit);
        Assert.Equal(2_500m, limit.SentToday);
        Assert.Equal(7_500m, limit.Remaining);
    }

    [Fact]
    public async Task Get_limits_of_an_unknown_account_returns_404()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/transfers/limits/ACC-9999", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal("Compte introuvable", problem!.Title);
    }
}
