# Lab 1.1 — Correction

Consultez ce corrigé **après** avoir rempli votre fiche, pour la comparer. Le lab ne porte pas sur les réponses elles-mêmes, mais sur la façon de les obtenir et de les vérifier.

## Rattraper ce lab

Ce lab ne modifie pas MiniBank : il n'y a rien à copier. Si vous avez gardé une modification de l'étape 2, restaurez `src/MiniBank.Transfers/Domain/TransferFeeCalculator.cs` depuis le dossier MiniBank remis, avant le lab 1.2.

## Étape 3 — Frais attendus

| Virement | Frais | Règle |
|---|---|---|
| 1 000 EUR vers un compte en USD | 5,00 EUR | 0,5 % de 1 000 |
| 200 EUR vers un compte en USD | 2,00 EUR | 0,5 % donne 1,00 : le minimum de 2,00 s'applique |
| 100 EUR vers un compte en EUR | 0,50 EUR | Frais fixes entre comptes de même devise |

Source : `src/MiniBank.Transfers/Domain/TransferFeeCalculator.cs`, méthode `Compute` et ses constantes.

## Étape 4 — Les cinq questions

### 1. Chemin d'un `POST /api/transfers`

Le navigateur appelle le Gateway. Sa route YARP `transfers`, qui accepte toutes les méthodes, transmet la requête à Transfers. `TransferService.CreateAsync` enchaîne alors :

1. montant strictement positif, sinon 400 ;
2. comptes source et cible différents, sinon 400 ;
3. appel à Accounts, `GET api/accounts/{id}`, pour la source puis pour la cible, sinon 404 ;
4. plafond journalier, sinon 422 ;
5. si les devises diffèrent, appel à FxRates, `GET api/fx/rates/{from}/{to}` : une paire non supportée donne 422, un fournisseur indisponible 503 ;
6. calcul des frais ;
7. débit de la source, montant et frais compris, par `POST api/accounts/{id}/debit`, sinon 409 ;
8. crédit de la cible par `POST api/accounts/{id}/credit` ;
9. enregistrement en mémoire, puis réponse 201.

Le débit et le crédit d'Accounts ne sont pas exposés par le Gateway, dont la route `accounts` n'accepte que GET.

Sources :

- `MiniBank.Gateway/appsettings.json`, sections `ReverseProxy:Routes` et `Clusters` ;
- `TransferEndpoints.MapTransferEndpoints` et `ToProblem` ;
- `TransferService.CreateAsync` ;
- `AccountsClient` ;
- `FxRatesClient.GetRateAsync`.

### 2. Adresses d'Accounts et de FxRates

Trois éléments se combinent :

1. Dans l'AppHost, `transfers` déclare `.WithReference(accounts)` et `.WithReference(fxRates)` : Aspire injecte les adresses dans la configuration du service.
2. Transfers crée ses clients HTTP avec les adresses logiques `https+http://accounts` et `https+http://fxrates`.
3. La découverte de services, activée par `AddServiceDefaults`, les résout. `https+http` signifie HTTPS de préférence, HTTP sinon.

Sources :

- `MiniBank.AppHost/AppHost.cs` ;
- `MiniBank.Transfers/Program.cs`, les deux `AddHttpClient` ;
- `MiniBank.ServiceDefaults/Extensions.cs`, `AddServiceDefaults`.

### 3. Conservation des comptes

- Les comptes sont gardés en mémoire, dans `InMemoryAccountStore`, enregistré comme singleton.
- Ils sont construits au démarrage par `SeedData`, avec des graines fixes : les données sont identiques à chaque lancement.
- Les soldes et les mouvements évoluent dans les objets `Account`, par `TryDebit` et `Credit`.
- Tout revient à l'état initial au redémarrage.

Sources :

- `MiniBank.Accounts/Program.cs` ;
- `InMemoryAccountStore` ;
- `SeedData.BuildCustomers` et `SeedData.BuildAccounts` ;
- `Domain/Models.cs`, classe `Account`.

### 4. Plafond journalier

- Le plafond est de 10 000 par **compte émetteur**, compté depuis minuit UTC du jour courant.
- `SumSentSince` additionne les montants **hors frais**. Le virement est refusé si le total envoyé dans la journée, plus le montant, dépasse 10 000 : un total d'exactement 10 000 passe.
- Au-delà, l'API renvoie **422**, au format ProblemDetails, avec le titre « Plafond journalier dépassé ».
- Le contrôle a lieu avant tout appel à FxRates et avant le calcul des frais.

Sources :

- `TransferService.DailyLimit` et `CreateAsync` ;
- `InMemoryTransferStore.SumSentSince` ;
- `TransferEndpoints.ToProblem`.

### 5. Virement d'EUR vers MAD

Les comptes en MAD sont ceux dont le numéro donne un reste de 49 dans la division par 50 : `ACC-0049`, `ACC-0099`… Le virement est refusé :

1. Les devises diffèrent, donc Transfers demande le taux EUR/MAD.
2. Le fournisseur simulé ne connaît pas MAD : FxRates répond 404, « Paire de devises non supportée ».
3. `FxRatesClient` traduit ce 404 en paire non supportée.
4. Transfers répond **422**, « Devise non supportée ».

Aucun débit n'a lieu. Un virement de MAD vers MAD est en revanche accepté : il est en même devise, sans appel à FxRates, avec des frais de 0,50.

Sources :

- `SeedData.CurrencyFor` ;
- `TransferService.CreateAsync` ;
- `FxRatesClient.GetRateAsync` ;
- `FxEndpoints.MapFxEndpoints` ;
- `SimulatedFxProvider.GetRateAsync` et `ReferenceRates` ;
- `TransferEndpoints.ToProblem`.
