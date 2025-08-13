using System;

namespace IndemnitySystem.Core.Entities;

public class EmployeePositionHistory
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int PositionId { get; set; }
    public Position Position { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Notes { get; set; }
}
