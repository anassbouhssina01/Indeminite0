using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndemnitySystem.Core.Entities;

public class EmployeeCompensation
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int CompensationTypeId { get; set; }
    public CompensationType CompensationType { get; set; }

    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }

    public int OriginCityId { get; set; }
    public City OriginCity { get; set; }

    public int DestinationCityId { get; set; }
    public City DestinationCity { get; set; }

    public double DistanceKm { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal AmountGranted { get; set; }
    public string Currency { get; set; }
    public string Justification { get; set; }
    public string Notes { get; set; }
}
