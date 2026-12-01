using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;

namespace AssuranceService.Application.Assurances.Commands;

internal static class AssuranceTransportSourceFactory
{
    public static AssuranceTransportSource Create(
        Assurance assurance,
        Guid declarationId,
        DeclarationCommandeSource commande,
        string user,
        DateTime now)
    {
        return new AssuranceTransportSource
        {
            Id = Guid.NewGuid(),
            AssuranceId = assurance.Id,
            DeclarationId = declarationId,
            SourceCommandeId = commande.Id,
            Incoterm = Normalize(commande.Incoterm),
            Devise = Normalize(commande.Devise),
            PaysDebarquement = Normalize(commande.PaysDebarquement),
            PaysDestination = Normalize(commande.PaysDestination),
            DestinationFinale = Normalize(commande.DestinationFinale),
            BureauDouane = Normalize(commande.BureauDouane),
            UniteDeChargement = Normalize(commande.UniteDeChargement),
            FretDevise = commande.FretDevise,
            FretFCFA = commande.FretFCFA,
            AssuranceDevise = commande.AssuranceDevise,
            AssuranceFCFA = commande.AssuranceFCFA,
            AutresChargesDevise = commande.AutresChargesDevise,
            AutresChargesFCFA = commande.AutresChargesFCFA,
            Assurance = assurance,
            CreerPar = user,
            ModifierPar = user,
            CreerLe = now,
            ModifierLe = now
        };
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
