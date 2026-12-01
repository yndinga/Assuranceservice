using System;

namespace ReferentielService.Contracts;

public record EntityEvent<T>(string Action, Guid Id, T Payload);
