using Microsoft.EntityFrameworkCore;
using MiniBank.Accounts.Domain;

namespace MiniBank.Accounts.Data;

/// <summary>
/// Remplit une base vide avec les données de départ de <see cref="SeedData"/>. Appelé par EF Core après les
/// migrations (UseSeeding, UseAsyncSeeding) ; sans effet si la base contient déjà des clients.
/// </summary>
public static class AccountsSeed
{
    public static void Apply(DbContext context)
    {
        if (context.Set<Customer>().Any())
        {
            return;
        }

        AddAll(context);
        context.SaveChanges();
    }

    public static async Task ApplyAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Customer>().AnyAsync(cancellationToken))
        {
            return;
        }

        AddAll(context);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void AddAll(DbContext context)
    {
        var accounts = SeedData.BuildAccounts();
        context.Set<Customer>().AddRange(SeedData.BuildCustomers());
        context.Set<Account>().AddRange(accounts);
        context.Set<Movement>().AddRange(SeedData.OpeningMovements(accounts));
    }
}
