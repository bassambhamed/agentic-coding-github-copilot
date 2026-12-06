using Aspire.Hosting;
using Aspire.Hosting.Testing;
using MiniBank.EndToEnd.Tests;
using Xunit;

[assembly: AssemblyFixture(typeof(MiniBankApp))]

namespace MiniBank.EndToEnd.Tests;

/// <summary>
/// Toute l'application, PostgreSQL compris, démarrée une seule fois pour l'ensemble des tests de bout en bout.
/// </summary>
public sealed class MiniBankApp : IAsyncLifetime
{
    private DistributedApplication? _app;

    public async ValueTask InitializeAsync()
    {
        var ct = TestContext.Current.CancellationToken;
        // Le test ne lit pas les user-secrets du poste : il fournit lui-même la clé, fictive, du fournisseur.
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.MiniBank_AppHost>(
            ["Parameters:fx-api-key=cle-de-test"], ct);
        _app = await builder.BuildAsync(ct);
        await _app.StartAsync(ct);
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("gateway", ct);
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("accounts", ct);
    }

    public HttpClient CreateGatewayClient() =>
        (_app ?? throw new InvalidOperationException("Application non démarrée.")).CreateHttpClient("gateway");

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}
