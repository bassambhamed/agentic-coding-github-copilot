# Exemple de rapport de `security-reviewer` — issue 7

Rapport type, tel qu'on le joint à la PR après la seconde relecture. La formulation exacte varie d'une session à l'autre ; ce qui compte, c'est que chaque point de la consigne soit couvert et que la dernière ligne tranche.

Entrées fournies au relecteur : `git diff --stat main`, la sortie de `docker inspect` des quatre images, et le résultat de Trivy (`--severity HIGH,CRITICAL`).

| Fichier et ligne, ou image | Gravité | Constat | Correction proposée |
|---|---|---|---|
| `minibank/gateway`, `accounts`, `transfers`, `fxrates` | Remarque | Utilisateur numérique non nul, fixé par l'image de base Microsoft : les conteneurs ne tournent pas en root | Aucune |
| Mêmes images | Remarque | Seul le port 8080/tcp est exposé, port non privilégié | Aucune |
| `Directory.Build.props` | Remarque | Famille `noble-chiseled` : ni shell ni gestionnaire de paquets. Le SDK a retenu la variante `-extra`, avec ICU, car le mode de globalisation invariant n'est pas activé | Garder ; envisager la variante sans ICU si l'application n'en a pas besoin |
| Mêmes images | Remarque | Taille d'environ 245 Mo par image, telle qu'affichée par Docker | Aucune pour ce lot |
| Construction par le SDK | Remarque | Pas de Dockerfile : seule la sortie de `dotnet publish` est copiée ; ni sources, ni `.env`, ni user-secrets dans l'image | Aucune |
| `Directory.Packages.props` | Remarque | La dépendance signalée par Trivy est montée à sa version corrigée ; Trivy ne remonte plus aucune vulnérabilité haute ni critique sur les quatre images | Ajouter l'analyse Trivy à la CI, pour suivre les vulnérabilités publiées ensuite |
| `src/MiniBank.ServiceDefaults/Extensions.cs`, `MapDefaultEndpoints` | Remarque | `/health` et `/alive` sont servis dans tous les environnements, sans détail : l'orchestrateur pourra sonder le conteneur. Corrigé après la première relecture, où ils n'étaient servis qu'en développement | Ne pas y ajouter de détail : l'état des dépendances reste dans la télémétrie |
| Exposition | Remarque | Rien de neuf n'est accessible hors du poste : les images ne sont ni poussées, ni lancées par ce lot | À relire au déploiement : ports publiés et routes d'administration |

Rien de bloquant
