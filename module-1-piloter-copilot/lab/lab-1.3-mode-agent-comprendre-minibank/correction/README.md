# Lab 1.3 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

| Lot | Fichier | Usage |
|---|---|---|
| `architecture/` | `docs/architecture.md` | Une cartographie de MiniBank, vérifiée dans le code |

Le dossier du lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt.

Votre `docs/architecture.md` peut être organisé autrement et rester juste. Comparez-le avec la grille de la fiche, partie 4, plutôt que ligne à ligne avec celui-ci.

## Rattraper ce lab

**Prérequis :** MiniBank est un dépôt Git, avec son premier commit (correction du lab 1.2).

Les fichiers copiés remplacent les vôtres. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 1.3>/correction"
git status --short                       # n'affiche rien
cp -R "$CORRECTION/architecture/." .
git add docs/architecture.md
git commit -m "docs: architecture de MiniBank"
```

Une correction copiée vous permet de suivre le lab suivant ; elle ne valide pas ce lab.

## Étape 3 — Ce qu'on doit voir

Virement de 300 EUR de `ACC-0002` vers `ACC-0018` :

- frais de 2,00 EUR : 0,5 % donne 1,50, le minimum s'applique ;
- débit de 302,00 EUR ;
- crédit d'environ 256,5 GBP. Le taux EUR/GBP de référence est 0,855, avec une légère variation d'une minute à l'autre.

Trace du `POST /api/transfers`, dans l'ordre :

1. `gateway` reçoit la requête et la transmet à `transfers` ;
2. `transfers` reçoit `POST /api/transfers` ;
3. `transfers` appelle `accounts` : `GET api/accounts/ACC-0002`, puis `GET api/accounts/ACC-0018` ;
4. `transfers` appelle `fxrates` : `GET api/fx/rates/EUR/GBP`, avec le span interne `fx-provider.fetch-rates`, d'une latence simulée d'environ 15 ms ;
5. `transfers` appelle `accounts` : `POST api/accounts/ACC-0002/debit`, puis `POST api/accounts/ACC-0018/credit`.

Log structuré de `transfers` :

- message : `Transfer {TransferId} booked: {Amount} {Currency} from {Source} to {Target}, fee {Fee}` ;
- propriétés : `TransferId`, `Amount`, `Currency`, `Source`, `Target`, `Fee`, avec le lien vers la trace.

## Pour aller plus loin — métriques

Le compteur `MiniBank.Transfers` publie :

- `minibank.transfers.created` ;
- `minibank.transfers.rejected`, étiqueté par `reason` : un montant de 0 donne `InvalidAmount` ;
- l'histogramme `minibank.transfers.amount`.
