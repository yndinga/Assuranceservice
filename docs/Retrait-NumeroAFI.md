# Retrait de NumeroAFI

Le champ technique NumeroAFI (AFI suivi de l'identifiant sans tirets) est retiré du modèle, des DTO, des recherches et des écrans. NoPolice, NumeroCert, les identifiants d'assurance et les relations restent conservés.

La migration EF `20261221190000_RemoveNumeroAFI` supprime l'index associé, l'éventuelle valeur par défaut et la colonne. Les anciennes migrations restent inchangées pour conserver l'historique. Le schéma de création au démarrage ne recrée plus cette colonne.

Avant déploiement, sauvegarder la base assurance. Publier le service et le portail compatibles ensemble. La colonne doit être supprimée avant de reprendre les créations avec le nouveau service : une ancienne colonne NumeroAFI NOT NULL empêcherait les insertions.

Si les migrations au démarrage sont activées, la nouvelle migration effectue cette suppression. Si elles sont désactivées, exécuter `scripts/Remove-NumeroAFI.sql` dans la base assurance cible, puis démarrer la nouvelle version. Ce script est idempotent et ne supprime aucune ligne d'assurance. Il ne touche pas aux numéros de police et de certificat.

Un retour à l'ancienne version applicative nécessite d'abord la migration EF inverse. Celle-ci régénère les anciennes références AFI à partir des identifiants ; les éventuelles anciennes valeurs AFI personnalisées ne sont pas récupérées par cette régénération, seule la sauvegarde les conserve.

Le portail utilise les numéros de police/certificat. Le lien d'authentification fourni par l'API reste utilisable ; le lien externe déduit de NumeroAFI a été retiré, sans inventer une URL de remplacement.

Aucune modification de base distante n'a été exécutée pendant cette préparation.
