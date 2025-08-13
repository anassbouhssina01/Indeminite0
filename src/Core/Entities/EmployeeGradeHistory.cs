using System;

namespace IndemnitySystem.Core.Entities;

public class EmployeeGradeHistory
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int GradeId { get; set; }
    public Grade Grade { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Notes { get; set; }
}
