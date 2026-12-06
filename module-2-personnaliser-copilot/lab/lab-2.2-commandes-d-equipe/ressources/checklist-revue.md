# Check-list de revue de l'équipe MiniBank

La commande `/review-diff` applique cette check-list au diff de la branche par rapport à `main`, sans rien modifier. Chaque point reçoit un verdict : **OK**, **à corriger** ou **à discuter**.

1. **Périmètre.** Chaque changement sert l'issue de la branche. Tout le reste est signalé, même s'il semble une amélioration.
2. **Montants.** Les montants sont en `decimal`, et chaque arrondi est explicite.
3. **API.** L'endpoint est une minimal API dans `Endpoints/`, et la logique est dans le service applicatif. Le contrat existant est inchangé : aucun champ renommé ni supprimé.
4. **Erreurs.** Chaque erreur est un ProblemDetails, avec un titre en français et le code HTTP adapté.
5. **Tests.** Chaque comportement ajouté ou corrigé a son test, cas d'erreur compris, et les tests passent.
6. **Paquets.** Aucune version de paquet dans un `.csproj`.
7. **Sécurité.** Le diff n'ajoute aucun secret, jeton ni mot de passe.

Format de la réponse : un tableau à quatre colonnes (point, verdict, fichier et ligne, explication), puis une dernière ligne, « Prêt pour /ship » ou « À reprendre », avec la raison.
