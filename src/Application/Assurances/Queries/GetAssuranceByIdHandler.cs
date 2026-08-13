using AssuranceService.Application.Common;
using AssuranceService.Application.DTOs;
using MediatR;

namespace AssuranceService.Application.Assurances.Queries;

public class GetAssuranceByIdHandler : IRequestHandler<GetAssuranceByIdQuery, AssuranceDetailDto?>
{
    private readonly IAssuranceRepository _assuranceRepository;
    private readonly IDeclarationDossierClient _declarationClient;

    public GetAssuranceByIdHandler(
        IAssuranceRepository assuranceRepository,
        IDeclarationDossierClient declarationClient)
    {
        _assuranceRepository = assuranceRepository;
        _declarationClient = declarationClient;
    }

    public async Task<AssuranceDetailDto?> Handle(GetAssuranceByIdQuery request, CancellationToken cancellationToken)
    {
        var assurance = await _assuranceRepository.GetByIdAsync(request.Id);
        if (assurance is null)
            return null;

        var detail = assurance.ToDetailDto();
        if (detail.Lignes.Count > 0 || string.IsNullOrWhiteSpace(assurance.NoFacture))
            return detail;

        return await RestoreLegacySourceLineAsync(detail, assurance.NoFacture, assurance.ImportateurNIU, assurance.ImportateurNom, cancellationToken);
    }

    private async Task<AssuranceDetailDto> RestoreLegacySourceLineAsync(
        AssuranceDetailDto detail,
        string noFacture,
        string? importateurNiu,
        string? importateurNom,
        CancellationToken cancellationToken)
    {
        var dossiers = await _declarationClient.GetDossiersAsync(cancellationToken);
        var candidates = dossiers.Where(dossier =>
                SameValue(dossier.ImportateurNIU, importateurNiu)
                || SameValue(dossier.ImportateurNom, importateurNom))
            .ToArray();

        var detailed = await Task.WhenAll(candidates.Select(dossier =>
            _declarationClient.GetDossierAsync(dossier.Id, cancellationToken)));
        var source = detailed
            .Where(dossier => dossier is not null)
            .SelectMany(dossier => dossier!.Commandes.Select(commande => new { Dossier = dossier, Commande = commande }))
            .FirstOrDefault(item => SameValue(item.Commande.NoFacture, noFacture));
        var line = source?.Commande.LignesCommandes
            .OrderBy(item => item.NoLigne == 0 ? int.MaxValue : item.NoLigne)
            .FirstOrDefault();

        if (source is null || line is null)
            return detail;

        return detail with
        {
            Declarations = new List<AssuranceDeclarationDto>
            {
                new()
                {
                    DeclarationId = source.Dossier.Id,
                    NumeroDI = source.Dossier.NoDossier,
                    PaysEmbarquementCode = Normalize(source.Commande.PaysEmbarquement ?? source.Commande.PaysProvenance),
                    PortEmbarquementCode = ResolveEmbarquementCode(source.Dossier.ModeDeTransport, source.Commande)
                }
            },
            Lignes = new List<AssuranceLigneDto>
            {
                new()
                {
                    DeclarationId = source.Dossier.Id,
                    SourceCommandeId = source.Commande.Id,
                    SourceLigneDIId = line.Id,
                    NoLigne = line.NoLigne,
                    PositionTarifaire = line.PositionTarifaire ?? string.Empty,
                    Designation = line.Designation ?? string.Empty,
                    Marque = line.Marque ?? string.Empty,
                    Colisage = line.Colisage ?? string.Empty,
                    Quantite = line.Quantite,
                    MasseBrute = line.MasseBrute,
                    MasseNette = line.MasseNette,
                    Volume = line.Volume,
                    PrixUnitaire = line.PrixUnitaire,
                    ValeurDevise = line.ValeurDevise,
                    ValeurXAF = line.ValeurFCFA,
                    Devise = source.Commande.Devise,
                    UniteStatistique = line.UniteStatistique,
                    PaysOrigine = line.PaysOrigine,
                    EstPartielle = false
                }
            }
        };
    }

    private static string ResolveEmbarquementCode(string? mode, DeclarationCommandeSource commande)
    {
        var normalizedMode = mode?.Trim().ToUpperInvariant();
        return Normalize(normalizedMode switch
        {
            "AR" => commande.AeroportEmbarquement,
            "RO" => commande.RouteNationale,
            "FL" => commande.FleuveEmbarquement ?? commande.PortEmbarquement,
            _ => commande.PortEmbarquement
        });
    }

    private static bool SameValue(string? left, string? right) =>
        !string.IsNullOrWhiteSpace(left)
        && !string.IsNullOrWhiteSpace(right)
        && string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string? value) => value?.Trim().ToUpperInvariant() ?? string.Empty;
}


