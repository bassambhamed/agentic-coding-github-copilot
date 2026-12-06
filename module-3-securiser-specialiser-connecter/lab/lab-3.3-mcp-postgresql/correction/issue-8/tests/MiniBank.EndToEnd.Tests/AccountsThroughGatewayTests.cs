using System.Net;
using System.Text.Json;
using Xunit;

namespace MiniBank.EndToEnd.Tests;

/// <summary>
/// Accounts lit PostgreSQL : les données de départ sont celles de l'ancien stockage en mémoire.
/// </summary>
public class AccountsThroughGatewayTests(MiniBankApp app)
{
    [Fact]
    public async Task An_account_is_read_from_the_database_with_its_seed_values()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = app.CreateGatewayClient();

        using var account = JsonDocument.Parse(await client.GetStringAsync("/api/accounts/ACC-0002", ct));

        Assert.Equal("CUS-002", account.RootElement.GetProperty("customerId").GetString());
        Assert.Equal("EUR", account.RootElement.GetProperty("currency").GetString());
        Assert.Equal(49170.56m, account.RootElement.GetProperty("balance").GetDecimal());
        Assert.Equal("2019-01-31", account.RootElement.GetProperty("openedOn").GetString());
    }

    [Fact]
    public async Task The_statement_starts_with_the_opening_movement()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = app.CreateGatewayClient();

        using var statement = JsonDocument.Parse(await client.GetStringAsync("/api/accounts/ACC-0002/statement", ct));

        var last = statement.RootElement.GetProperty("lines").EnumerateArray().Last();
        Assert.Equal("Solde d'ouverture", last.GetProperty("label").GetString());
        Assert.Equal(49170.56m, last.GetProperty("amount").GetDecimal());
    }

    [Fact]
    public async Task The_seed_contains_every_account()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = app.CreateGatewayClient();

        using var accounts = JsonDocument.Parse(await client.GetStringAsync("/api/accounts", ct));

        Assert.Equal(500, accounts.RootElement.GetArrayLength());
    }

    [Fact]
    public async Task An_unknown_account_is_not_found()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = app.CreateGatewayClient();

        var response = await client.GetAsync("/api/accounts/ACC-9999", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
