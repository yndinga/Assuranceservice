using AssuranceService.Application.Assurances.Queries;
using AssuranceService.Application.Common;
using AssuranceService.Domain.Constants;
using AssuranceService.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AssuranceService.Api.Pdf;

public static class AssurancePdfEndpoints
{
    public static RouteGroupBuilder MapAssurancePdfEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/assurances/{id:guid}/certificat.pdf", async (
            Guid id, ICurrentUserService currentUser, AssuranceDbContext db,
            IMediator mediator, AssuranceCertificatePdf renderer, IPartenaireService partenaires, HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var organisation = currentUser.OrganisationCode.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(organisation))
                return Results.Unauthorized();

            // Apply the same organisation boundary as the assurance lists before loading details.
            var accessible = await db.Assurances.AsNoTracking().AnyAsync(a => a.Id == id &&
                (a.OCRE.ToUpper() == organisation || a.PCRE.ToUpper() == organisation ||
                 (a.Partenaire != null && a.Partenaire.ToUpper() == organisation) ||
                 (a.Intermediaire != null && a.Intermediaire.ToUpper() == organisation) ||
                 a.Visas.Any(v => v.Organisation.ToUpper() == organisation)), cancellationToken);
            if (!accessible)
                return Results.NotFound();

            var assurance = await mediator.Send(new GetAssuranceByIdQuery(id), cancellationToken);
            if (assurance is null)
                return Results.NotFound();
            if (!StatutAssuranceCodes.IsValide(assurance.Statut))
                return Results.Conflict(new { message = "Le certificat PDF est disponible uniquement pour une assurance ouverte." });

            var insurer = await partenaires.GetOrganisationAsync(assurance.AssureurId ?? string.Empty);
            if (insurer is null)
                return Results.Conflict(new { message = "Les coordonnées de l’assureur sont introuvables. Vérifiez sa fiche organisation." });

            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(renderer.Generate(assurance, insurer), "application/pdf", $"certificat-assurance-{id:N}.pdf");
        }).WithName("GetAssuranceCertificatePdf").Produces(200, contentType: "application/pdf")
          .Produces(401).Produces(404).Produces(409);
        return api;
    }
}
