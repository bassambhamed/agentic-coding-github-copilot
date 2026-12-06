using MiniBank.Accounts.Data;
using MiniBank.Accounts.Domain;

namespace MiniBank.Accounts.Endpoints;

public sealed record AccountDto(string Id, string CustomerId, string Iban, string Currency, decimal Balance, DateOnly OpenedOn)
{
    public static AccountDto From(Account account) =>
        new(account.Id, account.CustomerId, account.Iban, account.Currency, account.Balance, account.OpenedOn);
}

public sealed record StatementLineDto(DateTimeOffset BookedAt, string Label, decimal Amount, string Reference);

public sealed record StatementDto(string AccountId, decimal Balance, IReadOnlyList<StatementLineDto> Lines, string Currency);

public sealed record AccountOperationRequest(decimal Amount, string Label, string Reference);

public static class AccountEndpoints
{
    private const int StatementSize = 50;

    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounts");

        group.MapGet("/", async (string? customerId, AccountStore store, CancellationToken cancellationToken) =>
            (await store.AccountsOfAsync(customerId, cancellationToken)).Select(AccountDto.From));

        group.MapGet("/{id}", async (string id, AccountStore store, CancellationToken cancellationToken) =>
            await store.FindAccountAsync(id, cancellationToken) is { } account
                ? Results.Ok(AccountDto.From(account))
                : AccountNotFound());

        group.MapGet("/{id}/statement", async (string id, AccountStore store, CancellationToken cancellationToken) =>
        {
            if (await store.FindAccountAsync(id, cancellationToken) is not { } account)
            {
                return AccountNotFound();
            }

            var lines = (await store.LatestMovementsAsync(id, StatementSize, cancellationToken))
                .Select(m => new StatementLineDto(m.BookedAt, m.Label, m.Amount, m.Reference))
                .ToList();

            return Results.Ok(new StatementDto(account.Id, account.Balance, lines, account.Currency));
        });

        // Opérations internes, appelées par le service Transfers (non exposées par la gateway).
        group.MapPost("/{id}/debit", (string id, AccountOperationRequest request, AccountStore store, TimeProvider clock,
                CancellationToken cancellationToken) =>
            ApplyAsync(id, request, store, cancellationToken,
                () => store.DebitAsync(id, request.Amount, request.Label, request.Reference, clock.GetUtcNow(), cancellationToken)));

        group.MapPost("/{id}/credit", (string id, AccountOperationRequest request, AccountStore store, TimeProvider clock,
                CancellationToken cancellationToken) =>
            ApplyAsync(id, request, store, cancellationToken,
                () => store.CreditAsync(id, request.Amount, request.Label, request.Reference, clock.GetUtcNow(), cancellationToken)));

        return app;
    }

    private static async Task<IResult> ApplyAsync(
        string id, AccountOperationRequest request, AccountStore store, CancellationToken cancellationToken,
        Func<Task<OperationStatus>> operation)
    {
        if (request.Amount <= 0)
        {
            return InvalidAmount();
        }

        return await operation() switch
        {
            OperationStatus.Done => Results.Ok(AccountDto.From((await store.FindAccountAsync(id, cancellationToken))!)),
            OperationStatus.InsufficientFunds => Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Solde insuffisant"),
            _ => AccountNotFound()
        };
    }

    private static IResult AccountNotFound() =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Compte introuvable");

    private static IResult InvalidAmount() =>
        Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Le montant doit être strictement positif");
}
