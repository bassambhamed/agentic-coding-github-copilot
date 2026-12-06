using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Transfers.Tests.Support;
using Xunit;

namespace MiniBank.Transfers.Tests;

public class TransferRefusalTests
{
    [Fact]
    public async Task Post_beyond_the_daily_limit_returns_422()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 50_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/transfers", new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 9_000m }, ct);

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 1_000.01m }, ct);

        await AssertProblem(response, HttpStatusCode.UnprocessableEntity, "Plafond journalier dépassé");
    }

    [Fact]
    public async Task Post_to_an_unsupported_currency_returns_422()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0049", "MAD", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0049", amount = 100m }, ct);

        await AssertProblem(response, HttpStatusCode.UnprocessableEntity, "Devise non supportée");
    }

    [Fact]
    public async Task Post_above_the_balance_returns_409()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 100m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0002", amount = 100m }, ct);

        await AssertProblem(response, HttpStatusCode.Conflict, "Solde insuffisant");
    }

    private static async Task AssertProblem(HttpResponseMessage response, HttpStatusCode status, string title)
    {
        Assert.Equal(status, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal(title, problem!.Title);
    }
}

public class TransferValidationTests
{
    [Theory]
    [InlineData("ACC-0001", "ACC-0002", 0, HttpStatusCode.BadRequest, "Le montant doit être strictement positif")]
    [InlineData("ACC-0001", "acc-0001", 10, HttpStatusCode.BadRequest, "Les comptes source et cible doivent être différents")]
    [InlineData("ACC-9999", "ACC-0002", 10, HttpStatusCode.NotFound, "Compte source introuvable")]
    [InlineData("ACC-0001", "ACC-9999", 10, HttpStatusCode.NotFound, "Compte cible introuvable")]
    public async Task Post_with_invalid_input_returns_a_problem(string source, string target, decimal amount, HttpStatusCode status, string title)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0002", "EUR", 0m);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers", new { sourceAccountId = source, targetAccountId = target, amount }, ct);

        Assert.Equal(status, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.Equal(title, problem!.Title);
    }

    [Fact]
    public async Task Post_when_the_fx_provider_is_down_returns_503()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new TransfersApiFactory();
        factory.Accounts.WithAccount("ACC-0001", "EUR", 1_000m).WithAccount("ACC-0016", "USD", 0m);
        factory.FxRates.Unavailable = true;
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfers",
            new { sourceAccountId = "ACC-0001", targetAccountId = "ACC-0016", amount = 10m }, ct);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
