using AssuranceService.Domain.Models;

namespace AssuranceService.Application.Common;

public interface INumeroGeneratorService
{
    /// <summary>Attribue NoPolice (compteur par assureur + JJMMAA) et NumeroCert (compteur global + AAMMJJ) a la soumission.</summary>
    Task AssignNumbersOnSubmissionAsync(Assurance assurance, DateTime submittedAtUtc, CancellationToken cancellationToken);
}
