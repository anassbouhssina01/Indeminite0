using System;
using System.Collections.Generic;

namespace IndemnitySystem.Core.Entities;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public DateTime DateOfBirth { get; set; }

    public int AffiliationId { get; set; }
    public Affiliation Affiliation { get; set; }

    // Navigation properties for history records
    public ICollection<EmployeeAssignmentHistory> AssignmentHistory { get; set; } = new List<EmployeeAssignmentHistory>();
    public ICollection<EmployeeGradeHistory> GradeHistory { get; set; } = new List<EmployeeGradeHistory>();
    public ICollection<EmployeePositionHistory> PositionHistory { get; set; } = new List<EmployeePositionHistory>();
    public ICollection<EmployeeInstitutionHistory> InstitutionHistory { get; set; } = new List<EmployeeInstitutionHistory>();
    public ICollection<EmployeeCompensation> Compensations { get; set; } = new List<EmployeeCompensation>();
}
