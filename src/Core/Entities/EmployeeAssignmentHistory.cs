using System;

namespace IndemnitySystem.Core.Entities;

public class EmployeeAssignmentHistory
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int AppointedUnitId { get; set; }
    public OrganizationalUnit AppointedUnit { get; set; }

    public int AssignmentLocationId { get; set; }
    public OrganizationalUnit AssignmentLocation { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Notes { get; set; }
}
