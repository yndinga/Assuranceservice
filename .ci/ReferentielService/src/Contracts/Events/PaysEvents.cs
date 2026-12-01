namespace ReferentielService.Contracts;

public record PaysCreated(Guid CorrelationId, Guid PaysId, string Code, string Nom, bool Actif);
public record PaysUpdated(Guid CorrelationId, Guid PaysId, string Code, string Nom, bool Actif);
public record PaysDeleted(Guid CorrelationId, Guid PaysId, string Code);
