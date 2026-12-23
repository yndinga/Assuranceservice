# Numérotation des polices d'assurance

Le numéro est attribué lors de la première soumission, après les validations du dossier. Exemple : `AAC000001120926` correspond au sigle assureur `AAC`, au compteur `000001` et à une soumission le 12 septembre 2026.

La date est celle de la soumission en heure du Congo (UTC+1), au format JJMMAA. Elle ne dépend pas de la signature. Une nouvelle soumission conserve le numéro déjà attribué. Les numéros existants restent inchangés et le numéro de certificat est également attribué à la soumission (compteur global sur 6 chiffres + date AAMMJJ en heure du Congo). Les deux références sont enregistrées dans la même transaction que le statut et le visa en attente. La signature conserve ces numéros.

Pour une organisation identifiée par son code SEG, le service Organisations fournit le sigle. Celui-ci doit contenir exactement trois lettres ou chiffres et être propre à l'assureur. Le service ne tronque jamais un nom ou un code SEG pour fabriquer ce sigle. Un ancien code assureur déjà composé de trois caractères est accepté.

Chaque sigle possède son compteur continu, sans remise à zéro annuelle. À la première utilisation, le compteur reprend après le plus grand numéro historique conforme de cet assureur. La table `dbo.AssurancePolicyCounters` conserve ensuite la progression, même si une assurance est supprimée. À 999999, la création est refusée : aucun numéro n'est recyclé.

## Mise à jour de la base et déploiement

1. Sauvegarder MS_ASSURANCE.
2. Faire créer la table des compteurs avec `scripts/Ensure-AssurancePolicyCounters.sql` dans MS_ASSURANCE. Le script est réexécutable et ne modifie pas les assurances existantes. La migration EF `20261222170000_AddAssurancePolicyCounters` crée la même table ; ne pas lancer toutes les autres migrations en attente sans les examiner.
3. Vérifier dans Organisations que chaque assureur possède un sigle valide et distinct.
4. Publier et déployer AssuranceService, puis le portail pour actualiser le texte de confirmation.
5. Soumettre deux assurances du même assureur, puis une d'un autre assureur. Vérifier les compteurs et la date. Vérifier qu'une nouvelle soumission ne change pas un numéro existant.

La signature d'une ancienne assurance soumise sans numéro est bloquée avec un message explicite. Ces anciennes lignes doivent être régularisées avec leur véritable date de soumission avant signature ; la date du jour n'est pas utilisée comme remplacement implicite.

## Transactions et vérification

La réservation utilise une transaction SQL Server et un verrou applicatif partagé entre les instances du service. Compteur, numéro, état et visas sont enregistrés ensemble ; un échec annule l'ensemble. L'index unique existant sur NoPolice est conservé.

Les tests applicatifs vérifient le sigle, la date, les validations et la conservation du numéro. Le projet `tests/AssuranceService.PolicyNumber.SqlChecks` prépare une base LocalDB isolée pour contrôler les soumissions concurrentes, les reprises et l'annulation du compteur. Il accepte uniquement un nom `GuotPolicyChecks_` suivi d'un GUID sans tirets et supprime sa propre base à la fin. Il ne cible pas MS_ASSURANCE.

Sur le poste de préparation, LocalDB ne démarre pas : le contrôle SQL de concurrence n'a donc pas été exécuté. Il reste à le réaliser sur un poste de test disposant d'une instance LocalDB fonctionnelle avant publication. Aucune migration ni modification de données de production n'a été exécutée pendant cette préparation.
