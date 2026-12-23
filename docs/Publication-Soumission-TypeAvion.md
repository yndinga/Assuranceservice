# Mise a jour Assurance : soumission et type avion

1. Sauvegarder MS_ASSURANCE.
2. Dans SSMS, ouvrir MS_ASSURANCE et executer `scripts/Prepare-SubmissionNumbers-Aircraft.sql`. Il cree le compteur par assureur et ajoute Aeriens.TypeAvion. Il ne modifie aucun dossier existant.
3. Dans Portainer, redeployer AssuranceService et seg-portail en activant le retelechargement des images.
4. Soumettre un brouillon complet avec au moins un fichier joint : NoPolice et NumeroCert doivent etre renseignes. La signature conserve les deux references.
5. Sur un brouillon aerien, renseigner Type avion, enregistrer et rouvrir la fiche.

Les anciens dossiers deja soumis sans numero ne sont pas renumerotes automatiquement. Les types d avion perdus par l ancienne version ne sont pas reconstitues automatiquement.
