using Microsoft.EntityFrameworkCore;
using MiniBank.Accounts.Domain;

namespace MiniBank.Accounts.Data;

public enum OperationStatus
{
    Done,
    NotFound,
    InsufficientFunds
}

/// <summary>
/// Accès aux clients, aux comptes et aux mouvements, dans PostgreSQL.
/// </summary>
public sealed class AccountStore(AccountsDbContext db)
{
    public Task<List<Customer>> SearchCustomersAsync(string? search, CancellationToken cancellationToken)
    {
        var customers = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLowerInvariant();
            customers = customers.Where(c => c.FullName.ToLower().Contains(term) || c.Id.ToLower().Contains(term));
        }

        return customers.OrderBy(c => c.Id).ToListAsync(cancellationToken);
    }

    public Task<Customer?> FindCustomerAsync(string id, CancellationToken cancellationToken) =>
        db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Account?> FindAccountAsync(string id, CancellationToken cancellationToken) =>
        db.Accounts.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<List<Account>> AccountsOfAsync(string? customerId, CancellationToken cancellationToken) =>
        db.Accounts.AsNoTracking()
            .Where(a => customerId == null || a.CustomerId == customerId)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken);

    public Task<List<Movement>> LatestMovementsAsync(string accountId, int count, CancellationToken cancellationToken) =>
        db.Movements.AsNoTracking()
            .Where(m => m.AccountId == accountId)
            .OrderByDescending(m => m.BookedAt)
            .ThenByDescending(m => m.Id)
            .Take(count)
            .ToListAsync(cancellationToken);

    public Task<OperationStatus> DebitAsync(
        string accountId, decimal amount, string label, string reference, DateTimeOffset at, CancellationToken cancellationToken) =>
        ApplyAsync(accountId, -amount, label, reference, at, cancellationToken);

    public Task<OperationStatus> CreditAsync(
        string accountId, decimal amount, string label, string reference, DateTimeOffset at, CancellationToken cancellationToken) =>
        ApplyAsync(accountId, amount, label, reference, at, cancellationToken);

    /// <summary>
    /// Modifie le solde et enregistre le mouvement dans une même transaction. Le débit est conditionnel et
    /// fait en une seule instruction : deux virements simultanés ne peuvent pas passer tous les deux sur un
    /// solde qui n'en couvre qu'un.
    /// </summary>
    private Task<OperationStatus> ApplyAsync(
        string accountId, decimal delta, string label, string reference, DateTimeOffset at, CancellationToken cancellationToken)
    {
        var strategy = db.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var updated = await db.Accounts
                .Where(a => a.Id == accountId && (delta >= 0 || a.Balance >= -delta))
                .ExecuteUpdateAsync(setters => setters.SetProperty(a => a.Balance, a => a.Balance + delta), cancellationToken);

            if (updated == 0)
            {
                return await db.Accounts.AnyAsync(a => a.Id == accountId, cancellationToken)
                    ? OperationStatus.InsufficientFunds
                    : OperationStatus.NotFound;
            }

            db.Movements.Add(new Movement
            {
                AccountId = accountId,
                BookedAt = at,
                Label = label,
                Amount = delta,
                Reference = reference
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return OperationStatus.Done;
        });
    }
}
