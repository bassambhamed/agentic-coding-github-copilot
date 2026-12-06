var builder = DistributedApplication.CreateBuilder(args);

// Les services tournent en processus natifs sur le poste ; PostgreSQL tourne en conteneur (Docker requis).
// La base n'a pas de volume : elle est recréée, migrée et remplie à chaque lancement.

// Clé du fournisseur de taux : jamais dans le dépôt. En local, elle vient des user-secrets de l'AppHost
// (Parameters:fx-api-key) ; si elle manque, le tableau de bord la demande au lancement.
var fxApiKey = builder.AddParameter("fx-api-key", secret: true);

// Seul le Gateway sert l'application complète (frontend et /api). Les adresses directes des autres
// services restent visibles dans le détail de chaque ressource, pas dans la liste du tableau de bord.
var fxRates = builder.AddProject<Projects.MiniBank_FxRates>("fxrates")
    .WithEnvironment("FxProvider__ApiKey", fxApiKey)
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

// Mot de passe du rôle en lecture seule de l'agent (serveur MCP PostgreSQL) : généré au premier lancement,
// puis gardé dans les user-secrets de l'AppHost (Parameters:mcp-readonly-password).
var mcpReadonlyPassword = builder.AddParameter("mcp-readonly-password",
    new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true);

// Port fixe sur le poste : le serveur MCP PostgreSQL s'y connecte (voir .mcp.json).
var postgres = builder.AddPostgres("postgres", port: 55432)
    .WithInitFiles("./postgres-init")
    .WithEnvironment("MCP_READONLY_PASSWORD", mcpReadonlyPassword)
    .ExcludeFromMcp();
var accountsDb = postgres.AddDatabase("accountsdb");

var accounts = builder.AddProject<Projects.MiniBank_Accounts>("accounts")
    .WithReference(accountsDb)
    .WaitFor(accountsDb)
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

var transfers = builder.AddProject<Projects.MiniBank_Transfers>("transfers")
    .WithReference(accounts)
    .WithReference(fxRates)
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

var webLegacy = builder.AddProject<Projects.MiniBank_Web_Legacy>("web-legacy")
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

builder.AddProject<Projects.MiniBank_Gateway>("gateway")
    .WithReference(accounts)
    .WithReference(transfers)
    .WithReference(fxRates)
    .WithReference(webLegacy)
    .WaitFor(transfers)
    .WithExternalHttpEndpoints()
    .WithUrlForEndpoint("http", url => url.DisplayText = "MiniBank (frontend et API)");

builder.Build().Run();
