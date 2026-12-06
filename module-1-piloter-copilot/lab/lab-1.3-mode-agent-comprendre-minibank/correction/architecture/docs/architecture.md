# Architecture de MiniBank

Ce document s'adresse à un nouvel arrivant. Chaque affirmation renvoie au fichier qui la justifie.

## Vue d'ensemble

```mermaid
flowchart LR
  nav(["Navigateur"]) --> gw["Gateway (YARP) :5080"]
  gw --> web["Web.Legacy (AngularJS) :5084"]
  gw --> acc["Accounts :5081"]
  gw --> trf["Transfers :5082"]
  gw --> fx["FxRates :5083"]
  trf --> acc
  trf --> fx
  fx -.-> sim[("Fournisseur de taux simulé")]
  acc -.-> m1[("Mémoire")]
  trf -.-> m2[("Mémoire")]
```

Le navigateur ne parle qu'au Gateway. Les autres services ne sont appelés que par le Gateway, et Transfers appelle Accounts et FxRates.

## Les services

| Service | Projet | Rôle |
|---|---|---|
| Gateway | `src/MiniBank.Gateway` | Point d'entrée unique, sur le port 5080. Le reverse proxy YARP route `/api/customers` et `/api/accounts` vers Accounts, `/api/transfers` vers Transfers, `/api/fx` vers FxRates, et tout le reste vers Web.Legacy |
| Accounts | `src/MiniBank.Accounts` | Clients, comptes, soldes et relevés. Expose aussi le débit et le crédit, appelés par Transfers seulement |
| Transfers | `src/MiniBank.Transfers` | Virements : contrôles, plafond journalier, frais, conversion de devise, historique |
| FxRates | `src/MiniBank.FxRates` | Taux de change, servis par un fournisseur externe simulé |
| Web.Legacy | `src/MiniBank.Web.Legacy` | Frontend AngularJS 1.8, en fichiers statiques, servi par le Gateway |

Sources : `MiniBank.Gateway/appsettings.json` (sections `ReverseProxy:Routes` et `Clusters`), `Properties/launchSettings.json` de chaque projet.

Les routes `customers`, `accounts` et `fx` du Gateway n'acceptent que GET : le débit et le crédit d'Accounts ne sont pas exposés au navigateur.

## L'AppHost et ServiceDefaults

- **`src/MiniBank.AppHost`** orchestre l'application avec Aspire. Il lance chaque service en processus natif, sans conteneur, et démarre le tableau de bord Aspire sur le port 15080. Il déclare les dépendances par `WithReference` : Transfers référence Accounts et FxRates, et le Gateway référence tous les services. Source : `AppHost.cs`.
- **`src/MiniBank.ServiceDefaults`** est le socle commun, appelé par `AddServiceDefaults` dans chaque service. Il apporte OpenTelemetry (traces, métriques, logs), les health checks, la résilience des appels HTTP et la découverte de services. Source : `Extensions.cs`.

## Comment les services se trouvent

Transfers crée ses clients HTTP avec des adresses logiques, `https+http://accounts` et `https+http://fxrates` (`MiniBank.Transfers/Program.cs`). La découverte de services les résout à partir des adresses qu'Aspire injecte dans la configuration, grâce aux `WithReference` de l'AppHost. `https+http` signifie HTTPS de préférence, HTTP sinon.

## Le chemin d'un virement entre deux devises

Exemple : 300 EUR de `ACC-0002` (EUR) vers `ACC-0018` (GBP).

```mermaid
sequenceDiagram
  participant N as Navigateur
  participant G as Gateway
  participant T as Transfers
  participant A as Accounts
  participant F as FxRates
  N->>G: POST /api/transfers
  G->>T: POST /api/transfers
  T->>A: GET api/accounts/ACC-0002
  T->>A: GET api/accounts/ACC-0018
  T->>F: GET api/fx/rates/EUR/GBP
  T->>A: POST api/accounts/ACC-0002/debit
  T->>A: POST api/accounts/ACC-0018/credit
  T-->>G: 201 Created
  G-->>N: 201 Created
```

Dans `TransferService.CreateAsync`, les contrôles se suivent dans cet ordre :

1. montant strictement positif, sinon 400 ;
2. comptes source et cible différents, sinon 400 ;
3. comptes source et cible existants, lus dans Accounts, sinon 404 ;
4. plafond journalier de 10 000 par compte émetteur, compté depuis minuit UTC, frais exclus, sinon 422 ;
5. si les devises diffèrent, taux lu dans FxRates : une paire non supportée donne 422, un fournisseur indisponible 503 ;
6. calcul des frais (`TransferFeeCalculator`) ;
7. débit de la source, montant et frais compris, sinon 409 pour solde insuffisant ;
8. crédit de la cible, dans sa devise ;
9. enregistrement du virement, puis réponse 201.

Les erreurs sont renvoyées au format ProblemDetails, avec un titre en français (`TransferEndpoints`).

## Les données

- Tout est gardé **en mémoire** : `InMemoryAccountStore` dans Accounts, `InMemoryTransferStore` dans Transfers, chacun enregistré comme singleton. Il n'y a ni base de données ni fichier.
- Les données sont générées au démarrage, de façon déterministe (`SeedData` dans Accounts, `DemoHistory` dans Transfers) : 200 clients, 500 comptes et 50 000 virements de démonstration.
- Au redémarrage, tout revient à l'état initial.
- Les virements de démonstration ne sont pas répercutés sur les soldes d'Accounts.

## Lancer l'application

Depuis la racine du dépôt, avec le seul SDK .NET 10 :

```bash
dotnet run --project src/MiniBank.AppHost
```

- **Frontend et API :** http://localhost:5080, par le Gateway.
- **Tableau de bord Aspire :** http://localhost:15080, par le lien de connexion affiché dans la console. On y trouve l'état des ressources, les logs structurés, les traces et les métriques.
- **Arrêt :** `Ctrl+C` dans le terminal de l'AppHost.
