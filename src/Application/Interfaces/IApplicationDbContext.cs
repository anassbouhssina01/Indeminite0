using IndemnitySystem.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace IndemnitySystem.Application.Interfaces;

public interface IApplicationDbContext
{
    // Employee and Organizational Structure
    DbSet<Employee> Employees { get; }
    DbSet<OrganizationalUnit> OrganizationalUnits { get; }
    DbSet<Grade> Grades { get; }
    DbSet<Position> Positions { get; }
    DbSet<Affiliation> Affiliations { get; }
    DbSet<Institution> Institutions { get; }
    DbSet<EmployeeAssignmentHistory> EmployeeAssignmentHistories { get; }
    DbSet<EmployeeGradeHistory> EmployeeGradeHistories { get; }
    DbSet<EmployeePositionHistory> EmployeePositionHistories { get; }
    DbSet<EmployeeInstitutionHistory> EmployeeInstitutionHistories { get; }

    // Compensation
    DbSet<CompensationType> CompensationTypes { get; }
    DbSet<City> Cities { get; }
    DbSet<CompensationRule> CompensationRules { get; }
    DbSet<EmployeeCompensation> EmployeeCompensations { get; }
    DbSet<Holiday> Holidays { get; }

    // Registry Office
    DbSet<RegistryEntry> RegistryEntries { get; }
    DbSet<RegistryMovement> RegistryMovements { get; }
    DbSet<SignatureTracking> SignatureTrackings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
