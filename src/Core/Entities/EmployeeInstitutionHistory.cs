using System;

namespace IndemnitySystem.Core.Entities;

public class EmployeeInstitutionHistory
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int InstitutionId { get; set; }
    public Institution Institution { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Notes { get; set; }
}
