using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ResourceManagementDbContext : DbContext
{
    public ResourceManagementDbContext()
    {
    }

    public ResourceManagementDbContext(DbContextOptions<ResourceManagementDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeStatus> EmployeeStatuses { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<ResourceManager> ResourceManagers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-FAOLKJJ4;Database=figmaProj;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasIndex(e => e.EmployeeEmpid, "IX_Alerts_EmployeeEmpid");

            entity.Property(e => e.EmployeeEmpid).HasMaxLength(20);

            entity.HasOne(d => d.EmployeeEmp).WithMany(p => p.Alerts).HasForeignKey(d => d.EmployeeEmpid);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Empid);

            entity.HasIndex(e => e.ProjectProjId, "IX_Employees_ProjectProjId");

            entity.HasIndex(e => e.ResourceManagerId, "IX_Employees_ResourceManagerId");

            entity.HasIndex(e => e.RoleId, "IX_Employees_RoleId");

            entity.Property(e => e.Empid).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Dept).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.ProjectProj).WithMany(p => p.Employees).HasForeignKey(d => d.ProjectProjId);

            entity.HasOne(d => d.ResourceManager).WithMany(p => p.Employees).HasForeignKey(d => d.ResourceManagerId);

            entity.HasOne(d => d.Role).WithMany(p => p.Employees).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<EmployeeStatus>(entity =>
        {
            entity.HasKey(e => e.EmpStatusId);

            entity.ToTable("EmployeeStatus");

            entity.HasIndex(e => e.Empid, "IX_EmployeeStatus_Empid")
                .IsUnique()
                .HasFilter("([Empid] IS NOT NULL)");

            entity.Property(e => e.Empid).HasMaxLength(20);

            entity.HasOne(d => d.Emp).WithOne(p => p.EmployeeStatus).HasForeignKey<EmployeeStatus>(d => d.Empid);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjId);

            entity.HasIndex(e => e.ManagerId, "IX_Projects_ManagerId")
                .IsUnique()
                .HasFilter("([ManagerId] IS NOT NULL)");

            entity.Property(e => e.Dept).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.Manager).WithOne(p => p.Project).HasForeignKey<Project>(d => d.ManagerId);

            entity.HasMany(d => d.ResourceManagers).WithMany(p => p.Projs)
                .UsingEntity<Dictionary<string, object>>(
                    "ProjectResource",
                    r => r.HasOne<ResourceManager>().WithMany().HasForeignKey("ResourceManagerId"),
                    l => l.HasOne<Project>().WithMany().HasForeignKey("ProjId"),
                    j =>
                    {
                        j.HasKey("ProjId", "ResourceManagerId");
                        j.ToTable("ProjectResource");
                        j.HasIndex(new[] { "ResourceManagerId" }, "IX_ProjectResource_ResourceManagerId");
                    });
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasIndex(e => e.GeneratedByNavigationRoleId, "IX_Reports_GeneratedByNavigationRoleId");

            entity.HasOne(d => d.GeneratedByNavigationRole).WithMany(p => p.Reports).HasForeignKey(d => d.GeneratedByNavigationRoleId);
        });

        modelBuilder.Entity<ResourceManager>(entity =>
        {
            entity.ToTable("ResourceManager");

            entity.HasOne(d => d.ResourceManagerNavigation).WithOne(p => p.ResourceManager).HasForeignKey<ResourceManager>(d => d.ResourceManagerId);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.OrgRole).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Empid, "IX_Users_Empid")
                .IsUnique()
                .HasFilter("([Empid] IS NOT NULL)");

            entity.Property(e => e.Empid).HasMaxLength(20);
            entity.Property(e => e.Password).HasMaxLength(20);

            entity.HasOne(d => d.Emp).WithOne(p => p.User).HasForeignKey<User>(d => d.Empid);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
