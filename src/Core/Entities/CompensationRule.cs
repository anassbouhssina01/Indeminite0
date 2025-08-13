using System.ComponentModel.DataAnnotations.Schema;

namespace IndemnitySystem.Core.Entities;

public class CompensationRule
{
    public int Id { get; set; }

    public int CompensationTypeId { get; set; }
    public CompensationType CompensationType { get; set; }

    public int InstitutionId { get; set; }
    public Institution Institution { get; set; }

    public int? GradeId { get; set; }
    public Grade Grade { get; set; }

    public bool RequiresResponsibility { get; set; }
    public float? MinDistanceKm { get; set; }
    public bool? IsExternal { get; set; }
    public int? MaxDurationDays { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string Notes { get; set; }
}
