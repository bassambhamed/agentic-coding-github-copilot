using Microsoft.EntityFrameworkCore;
using MiniBank.Accounts.Data;
using MiniBank.Accounts.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Chaîne de connexion « accountsdb » fournie par l'AppHost ; health check, traces et métriques compris.
builder.AddNpgsqlDbContext<AccountsDbContext>("accountsdb", configureDbContextOptions: options => options
    .UseSnakeCaseNamingConvention()
    .UseSeeding((context, _) => AccountsSeed.Apply(context))
    .UseAsyncSeeding((context, _, cancellationToken) => AccountsSeed.ApplyAsync(context, cancellationToken)));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AccountStore>();

var app = builder.Build();

// Schéma par les migrations, puis seed si la base est vide.
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<AccountsDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.MapCustomerEndpoints();
app.MapAccountEndpoints();

app.Run();

public partial class Program;
