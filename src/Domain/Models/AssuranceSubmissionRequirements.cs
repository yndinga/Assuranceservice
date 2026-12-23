using AssuranceService.Domain.Constants;
namespace AssuranceService.Domain.Models;

public static class AssuranceSubmissionRequirements
{
    public static void Validate(Assurance assurance)
    {
        var errors = new List<string>();
        void Required(string? value, string label) { if (string.IsNullOrWhiteSpace(value)) errors.Add(label); }
        Required(assurance.ImportateurNom,"Importateur");
        Required(assurance.TypeContrat,"Type de contrat");
        Required(assurance.Partenaire,"Assureur");
        if ((assurance.DureeJours ?? (int.TryParse(assurance.Duree,out var days) ? days : 0)) <= 0)
            errors.Add("Duree en jours strictement positive");
        if (!assurance.GarantieId.HasValue || assurance.GarantieId == Guid.Empty) errors.Add("Garantie");
        var mode=ModeDeTransportCodes.Normalize(assurance.ModeDeTransport);
        if (mode is not ("MA" or "FL" or "AR" or "RO")) errors.Add("Mode de transport valide");
        var voyage=assurance.Voyage;
        if (mode=="MA") {
            Required(voyage?.Maritime?.PortEmbarquementCode,"Port d embarquement");
            Required(voyage?.Maritime?.NomNavire,"Nom du navire");
            Required(voyage?.Maritime?.TypeNavire,"Type de navire");
        }
        if (mode=="FL") {
            Required(voyage?.Fluvial?.PortEmbarquementCode,"Port d embarquement");
            Required(voyage?.Fluvial?.NomNavire,"Nom du navire");
            Required(voyage?.Fluvial?.TypeNavire,"Type de navire");
        }
        if (mode=="AR") Required(voyage?.Aerien?.AeroportEmbarquementCode,"Aeroport d embarquement");
        if (mode=="RO") Required(voyage?.Routier?.RouteNationaleCode,"Route nationale");
        if (errors.Count>0) throw new InvalidOperationException("Champs obligatoires manquants ou invalides : "+string.Join(", ",errors)+".");
    }
}
