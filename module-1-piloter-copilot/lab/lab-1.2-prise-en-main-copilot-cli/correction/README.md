# Lab 1.2 — Correction

Consultez ce corrigé **après** avoir rempli votre journal, pour le comparer.

## Rattraper ce lab

Le lab 1.3 suppose que MiniBank est un dépôt Git, avec un premier commit. Si ce n'est pas le cas, lancez à la racine du dossier MiniBank :

```bash
git init -b main
git add .
git status --short                       # relisez la liste des fichiers
git commit -m "Import initial de MiniBank"
git ls-files "*/bin/*" "*/obj/*"         # n'affiche rien
```

Si Git demande votre identité, configurez-la **pour ce dépôt seulement** : `git config user.name "…"` et `git config user.email "…"`, sans `--global`.

## Étape 3 — Corrigé

**Contrôles de `TransferService.CreateAsync`, dans l'ordre :**

1. montant strictement positif ;
2. comptes source et cible différents ;
3. compte source existant ;
4. compte cible existant ;
5. plafond journalier ;
6. si les devises diffèrent, paire de devises supportée et fournisseur de taux disponible ;
7. solde suffisant, vérifié par Accounts au moment du débit.

**Routes du Gateway** (`src/MiniBank.Gateway/appsettings.json`) :

| Route | Chemin | Méthodes | Destination |
|---|---|---|---|
| `customers` | `/api/customers/**` | GET | Accounts |
| `accounts` | `/api/accounts/**` | GET | Accounts |
| `transfers` | `/api/transfers/**` | Toutes | Transfers |
| `fx` | `/api/fx/**` | GET | FxRates |
| `web` | Tout le reste (`Order` 1000) | Toutes | Web.Legacy |

Une bonne réponse signale aussi ce que le Gateway n'expose pas : le débit et le crédit d'Accounts, et l'administration de FxRates.

## Étape 6 — Consommation

Il n'y a pas de bonne réponse unique. L'écart entre les deux surfaces s'explique par :

- les fichiers lus par l'agent ;
- le modèle choisi ;
- la longueur des sessions ;
- les résultats d'outils, comme la sortie du build lancé par l'agent.
