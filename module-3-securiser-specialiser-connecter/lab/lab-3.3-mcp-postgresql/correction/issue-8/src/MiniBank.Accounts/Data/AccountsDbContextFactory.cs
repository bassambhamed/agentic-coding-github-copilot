using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MiniBank.Accounts.Data;

/// <summary>
/// Utilisée seulement par les outils (dotnet ef) pour créer les migrations : aucune connexion n'est ouverte,
/// la chaîne ne contient donc ni utilisateur ni mot de passe.
/// </summary>
public sealed class AccountsDbContextFactory : IDesignTimeDbContextFactory<AccountsDbContext>
{
    public AccountsDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AccountsDbContext>()
            .UseNpgsql("Host=localhost;Database=accountsdb")
            .UseSnakeCaseNamingConvention()
            .Options);
}
