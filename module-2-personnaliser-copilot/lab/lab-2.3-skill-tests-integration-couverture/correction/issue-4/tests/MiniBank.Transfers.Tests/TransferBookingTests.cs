using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Application;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class TransferBookingTests
{
    [Fact]
    public async Task Post_in_the_same_currency_books_the_transfer_with_a_fixed_fee()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m, reference = "LOYER" }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var transfer = await response.Content.ReadFromJsonAsync<TransferDto>(ct);
        Assert.Equal(0.50m, transfer!.Fee);
        Assert.Equal("LOYER", transfer.Reference);
        Assert.Null(transfer.FxQuote);
        Assert.Equal(899.50m, factory.Accounts.BalanceOf("ACC-0001"));
        Assert.Equal(100m, factory.Accounts.BalanceOf("ACC-0002"));
    }

    [Fact]
    public async Task Post_across_currencies_converts_the_credited_amount()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0016", "USD", 0m);
        factory.FxRates.WithRate("EUR", "USD", 1.08m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0016", amount = 425m }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var transfer = await response.Content.ReadFromJsonAsync<TransferDto>(ct);
        Assert.Equal(459.00m, transfer!.CreditedAmount);
        Assert.Equal(2.13m, transfer.Fee);
        Assert.Equal(1.08m, transfer.FxQuote!.Rate);
    }

    [Fact]
    public async Task Get_by_id_returns_the_booked_transfer_or_404()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();
        var created = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 10m }, ct);
        var booked = await created.Content.ReadFromJsonAsync<TransferDto>(ct);

        var found = await client.GetFromJsonAsync<TransferDto>($"/api/transfers/{booked!.Id}", ct);
        var missing = await client.GetAsync($"/api/transfers/{Guid.NewGuid()}", ct);

        Assert.Equal(booked.Id, found!.Id);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Get_history_pages_through_the_demo_history()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory(seedTransfers: 2_000);
        var client = factory.CreateClient();

        var page = await client.GetFromJsonAsync<TransferHistoryPage>("/api/transfers?accountId=ACC-0001&pageSize=2", ct);
        var missingAccount = await client.GetAsync("/api/transfers", ct);

        Assert.Equal(2, page!.Items.Count);
        Assert.True(page.HasMore);
        Assert.True(page.Items[0].BookedAt >= page.Items[1].BookedAt);
        Assert.Equal(HttpStatusCode.BadRequest, missingAccount.StatusCode);
    }
}
