using Microsoft.EntityFrameworkCore;
using MiniBank.Accounts.Domain;

namespace MiniBank.Accounts.Data;

public sealed class AccountsDbContext(DbContextOptions<AccountsDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(customer =>
        {
            customer.HasKey(c => c.Id);
            customer.Property(c => c.Id).HasMaxLength(16);
            customer.Property(c => c.FullName).HasMaxLength(100);
            customer.Property(c => c.Segment).HasConversion<string>().HasMaxLength(16);
            customer.Property(c => c.City).HasMaxLength(60);
        });

        modelBuilder.Entity<Account>(account =>
        {
            account.HasKey(a => a.Id);
            account.Property(a => a.Id).HasMaxLength(16);
            account.Property(a => a.CustomerId).HasMaxLength(16);
            account.Property(a => a.Iban).HasMaxLength(34);
            account.Property(a => a.Currency).HasMaxLength(3).IsFixedLength();
            // Quatre décimales : le dinar tunisien en a trois, et un calcul de change peut en produire plus.
            account.Property(a => a.Balance).HasPrecision(19, 4);
            // Pas de suppression en cascade : un compte, et son historique, ne disparaissent pas avec une ligne parente.
            account.HasOne<Customer>().WithMany().HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.Restrict);
            account.ToTable(table => table.HasCheckConstraint("ck_accounts_balance_non_negative", "balance >= 0"));
        });

        modelBuilder.Entity<Movement>(movement =>
        {
            movement.HasKey(m => m.Id);
            movement.Property(m => m.AccountId).HasMaxLength(16);
            movement.Property(m => m.Amount).HasPrecision(19, 4);
            movement.HasOne<Account>().WithMany().HasForeignKey(m => m.AccountId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
