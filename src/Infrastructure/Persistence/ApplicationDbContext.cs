using IndemnitySystem.Core.Entities;
using IndemnitySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using IndemnitySystem.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace IndemnitySystem.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Employee and Organizational Structure
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<OrganizationalUnit> OrganizationalUnits => Set<OrganizationalUnit>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Affiliation> Affiliations => Set<Affiliation>();
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<EmployeeAssignmentHistory> EmployeeAssignmentHistories => Set<EmployeeAssignmentHistory>();
    public DbSet<EmployeeGradeHistory> EmployeeGradeHistories => Set<EmployeeGradeHistory>();
    public DbSet<EmployeePositionHistory> EmployeePositionHistories => Set<EmployeePositionHistory>();
    public DbSet<EmployeeInstitutionHistory> EmployeeInstitutionHistories => Set<EmployeeInstitutionHistory>();

    // Compensation
    public DbSet<CompensationType> CompensationTypes => Set<CompensationType>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<CompensationRule> CompensationRules => Set<CompensationRule>();
    public DbSet<EmployeeCompensation> EmployeeCompensations => Set<EmployeeCompensation>();
    public DbSet<Holiday> Holidays => Set<Holiday>();

    // Registry Office
    public DbSet<RegistryEntry> RegistryEntries => Set<RegistryEntry>();
    public DbSet<RegistryMovement> RegistryMovements => Set<RegistryMovement>();
    public DbSet<SignatureTracking> SignatureTrackings => Set<SignatureTracking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // --- OrganizationalUnit ---
        modelBuilder.Entity<OrganizationalUnit>()
            .HasOne(u => u.ParentUnit)
            .WithMany(u => u.ChildUnits)
            .HasForeignKey(u => u.ParentUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Employee ---
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Affiliation)
            .WithMany()
            .HasForeignKey(e => e.AffiliationId);

        // --- Employee History Tables ---
        modelBuilder.Entity<EmployeeAssignmentHistory>()
            .HasOne(h => h.AppointedUnit)
            .WithMany()
            .HasForeignKey(h => h.AppointedUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EmployeeAssignmentHistory>()
            .HasOne(h => h.AssignmentLocation)
            .WithMany()
            .HasForeignKey(h => h.AssignmentLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Compensation ---
        modelBuilder.Entity<EmployeeCompensation>()
            .HasOne(c => c.OriginCity)
            .WithMany()
            .HasForeignKey(c => c.OriginCityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EmployeeCompensation>()
            .HasOne(c => c.DestinationCity)
            .WithMany()
            .HasForeignKey(c => c.DestinationCityId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Registry ---
        modelBuilder.Entity<RegistryMovement>()
            .HasOne(m => m.FromUnit)
            .WithMany()
            .HasForeignKey(m => m.FromUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RegistryMovement>()
            .HasOne(m => m.ToUnit)
            .WithMany()
            .HasForeignKey(m => m.ToUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
