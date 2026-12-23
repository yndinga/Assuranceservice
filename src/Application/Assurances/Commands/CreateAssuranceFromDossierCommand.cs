using AssuranceService.Application.DTOs;
using MediatR;

namespace AssuranceService.Application.Assurances.Commands;

public sealed record CreateAssuranceFromDossierCommand(
    Guid DossierId,
    string? TypeContrat,
    string? Garantie,
    string? Assureur,
    string? Intermediaire,
    string? TypePartenaire,
    string? Duree,
    string? NomTransporteur,
    string? Transit,
    string? Nature,
    string? Specificites,
    string? Conditionnement,
    string? DescriptionConditionnement,
    string? Marque,
    string? UniteStatistique,
    string? NumeroBL,
    string? NomNavire,
    string? TypeNavire,
    string? NumeroLTA,
    string? NumeroLV) : IRequest<AssuranceDetailDto>
{
    public string? TypeAvion { get; init; }
}
