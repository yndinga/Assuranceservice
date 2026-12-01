namespace ReferentielService.Contracts;

// Événements typés Created / Updated / Deleted pour chaque entité référentiel.
// PayloadJson contient le snapshot JSON complet de l'entité au moment de l'événement.

public record AeroportCreated(Guid Id, string Code, string PayloadJson);
public record AeroportUpdated(Guid Id, string Code, string PayloadJson);
public record AeroportDeleted(Guid Id, string Code);

public record BureauDouanesCreated(Guid Id, string Code, string PayloadJson);
public record BureauDouanesUpdated(Guid Id, string Code, string PayloadJson);
public record BureauDouanesDeleted(Guid Id, string Code);

public record CarnetAdresseCreated(Guid Id, string Code, string PayloadJson);
public record CarnetAdresseUpdated(Guid Id, string Code, string PayloadJson);
public record CarnetAdresseDeleted(Guid Id, string Code);

public record CategorieTarifaireCreated(Guid Id, string Code, string PayloadJson);
public record CategorieTarifaireUpdated(Guid Id, string Code, string PayloadJson);
public record CategorieTarifaireDeleted(Guid Id, string Code);

public record ChapitreTarifaireCreated(Guid Id, string Code, string PayloadJson);
public record ChapitreTarifaireUpdated(Guid Id, string Code, string PayloadJson);
public record ChapitreTarifaireDeleted(Guid Id, string Code);

public record CorridorCreated(Guid Id, string Code, string PayloadJson);
public record CorridorUpdated(Guid Id, string Code, string PayloadJson);
public record CorridorDeleted(Guid Id, string Code);

public record DepartementCreated(Guid Id, string Code, string PayloadJson);
public record DepartementUpdated(Guid Id, string Code, string PayloadJson);
public record DepartementDeleted(Guid Id, string Code);

public record DeviseCreated(Guid Id, string Code, string PayloadJson);
public record DeviseUpdated(Guid Id, string Code, string PayloadJson);
public record DeviseDeleted(Guid Id, string Code);

public record EtatCreated(Guid Id, string Code, string PayloadJson);
public record EtatUpdated(Guid Id, string Code, string PayloadJson);
public record EtatDeleted(Guid Id, string Code);

public record DivisionTarifaireCreated(Guid Id, string Code, string PayloadJson);
public record DivisionTarifaireUpdated(Guid Id, string Code, string PayloadJson);
public record DivisionTarifaireDeleted(Guid Id, string Code);

public record IncotermCreated(Guid Id, string Code, string PayloadJson);
public record IncotermUpdated(Guid Id, string Code, string PayloadJson);
public record IncotermDeleted(Guid Id, string Code);

public record IncotermsModeDeTransportsCreated(Guid Id, string Code, string PayloadJson);
public record IncotermsModeDeTransportsUpdated(Guid Id, string Code, string PayloadJson);
public record IncotermsModeDeTransportsDeleted(Guid Id, string Code);

public record ModeDeTransportsCreated(Guid Id, string Code, string PayloadJson);
public record ModeDeTransportsUpdated(Guid Id, string Code, string PayloadJson);
public record ModeDeTransportsDeleted(Guid Id, string Code);

public record PortCreated(Guid Id, string Code, string PayloadJson);
public record PortUpdated(Guid Id, string Code, string PayloadJson);
public record PortDeleted(Guid Id, string Code);

public record PositionTarifaireCreated(Guid Id, string Code, string PayloadJson);
public record PositionTarifaireUpdated(Guid Id, string Code, string PayloadJson);
public record PositionTarifaireDeleted(Guid Id, string Code);

public record RelationFournisseurCreated(Guid Id, string Code, string PayloadJson);
public record RelationFournisseurUpdated(Guid Id, string Code, string PayloadJson);
public record RelationFournisseurDeleted(Guid Id, string Code);

public record RoutageVisaCreated(Guid Id, string Code, string PayloadJson);
public record RoutageVisaUpdated(Guid Id, string Code, string PayloadJson);
public record RoutageVisaDeleted(Guid Id, string Code);

public record RouteCreated(Guid Id, string Code, string PayloadJson);
public record RouteUpdated(Guid Id, string Code, string PayloadJson);
public record RouteDeleted(Guid Id, string Code);

public record RouteNationaleCreated(Guid Id, string Code, string PayloadJson);
public record RouteNationaleUpdated(Guid Id, string Code, string PayloadJson);
public record RouteNationaleDeleted(Guid Id, string Code);

public record SectionCreated(Guid Id, string Code, string PayloadJson);
public record SectionUpdated(Guid Id, string Code, string PayloadJson);
public record SectionDeleted(Guid Id, string Code);

public record SectionTarifaireCreated(Guid Id, string Code, string PayloadJson);
public record SectionTarifaireUpdated(Guid Id, string Code, string PayloadJson);
public record SectionTarifaireDeleted(Guid Id, string Code);

public record TauxDeChangeCreated(Guid Id, string Code, string PayloadJson);
public record TauxDeChangeUpdated(Guid Id, string Code, string PayloadJson);
public record TauxDeChangeDeleted(Guid Id, string Code);

public record TronconCreated(Guid Id, string Code, string PayloadJson);
public record TronconUpdated(Guid Id, string Code, string PayloadJson);
public record TronconDeleted(Guid Id, string Code);

public record TypeTransportCreated(Guid Id, string Code, string PayloadJson);
public record TypeTransportUpdated(Guid Id, string Code, string PayloadJson);
public record TypeTransportDeleted(Guid Id, string Code);

public record UniteDeChargementCreated(Guid Id, string Code, string PayloadJson);
public record UniteDeChargementUpdated(Guid Id, string Code, string PayloadJson);
public record UniteDeChargementDeleted(Guid Id, string Code);

public record UniteStatistiqueCreated(Guid Id, string Code, string PayloadJson);
public record UniteStatistiqueUpdated(Guid Id, string Code, string PayloadJson);
public record UniteStatistiqueDeleted(Guid Id, string Code);
