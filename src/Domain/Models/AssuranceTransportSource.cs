using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AssuranceService.Domain.Models.Commons;

namespace AssuranceService.Domain.Models;

/// <summary>
/// Copie technique des informations de la commande DI nécessaires au transport.
/// Cette entité n'est volontairement pas exposée dans les DTO publics Assurance.
/// </summary>
[Table("AssuranceTransportSources")]
public class AssuranceTransportSource : BaseModel
{
    public Guid AssuranceId { get; set; }
    public Guid DeclarationId { get; set; }
    public Guid SourceCommandeId { get; set; }

    [MaxLength(10)] public string? Incoterm { get; set; }
    [MaxLength(50)] public string? Devise { get; set; }
    [MaxLength(50)] public string? PaysDebarquement { get; set; }
    [MaxLength(50)] public string? PaysDestination { get; set; }
    [MaxLength(250)] public string? DestinationFinale { get; set; }
    [MaxLength(50)] public string? BureauDouane { get; set; }
    [MaxLength(20)] public string? UniteDeChargement { get; set; }

    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }

    public virtual Assurance Assurance { get; set; } = null!;
}
