using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;

namespace AssuranceService.Application.Services;

public class NumeroGeneratorService(IAssuranceRepository repository, IPartenaireService partenaires) : INumeroGeneratorService
{
    public async Task AssignNumbersOnSubmissionAsync(Assurance assurance, DateTime submittedAtUtc, CancellationToken cancellationToken)
    {
        string? prefix = null;
        if (string.IsNullOrWhiteSpace(assurance.NoPolice))
        {
            var code = assurance.Partenaire?.Trim();
            if (string.IsNullOrWhiteSpace(code)) throw new InvalidOperationException("Assureur requis pour attribuer le numero de police.");
            if (code.StartsWith("SEG", StringComparison.OrdinalIgnoreCase))
            {
                var organisation = await partenaires.GetOrganisationAsync(code);
                code = organisation?.Sigle;
                if (string.IsNullOrWhiteSpace(code)) throw new InvalidOperationException("Le code court de l assureur est manquant. Renseignez son sigle metier (exemple : AAC).");
            }
            prefix = AssurancePolicyNumber.Prefix(code);
        }
        await repository.AssignNumbersAndSaveAsync(assurance, prefix, submittedAtUtc, cancellationToken);
    }

}
