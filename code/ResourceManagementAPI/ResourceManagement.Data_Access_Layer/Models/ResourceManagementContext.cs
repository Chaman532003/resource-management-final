using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ResourceManagementContext : DbContext
{
    public ResourceManagementContext()
    {
    }

    public ResourceManagementContext(DbContextOptions<ResourceManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeStatus> EmployeeStatuses { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectAssignment> ProjectAssignments { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=LAPTOP-FAOLKJJ4;database=ResourceManagement;integrated security=true;trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__Alerts__4B8FB03A7F401B1E");

            entity.Property(e => e.AlertId)
                .ValueGeneratedNever()
                .HasColumnName("alert_id");
            entity.Property(e => e.AlertMsg)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("alert_msg");
            entity.Property(e => e.AlertType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("alert_type");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.IsRead).HasColumnName("is_read");

            entity.HasOne(d => d.Employee).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__Alerts__employee__4316F928");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Empid).HasName("PK__Employee__AF4CE865B07288DE");

            entity.Property(e => e.Empid)
                .ValueGeneratedNever()
                .HasColumnName("empid");
            entity.Property(e => e.CertificationExpiry).HasColumnName("certification_expiry");
            entity.Property(e => e.Dept)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("dept");
            entity.Property(e => e.EmployeeStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("employee_status");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("location");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");

            entity.HasOne(d => d.Role).WithMany(p => p.Employees)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__Employees__role___3A81B327");
        });

        modelBuilder.Entity<EmployeeStatus>(entity =>
        {
            entity.HasKey(e => e.Empid).HasName("PK__Employee__AF4CE865A47EED03");

            entity.ToTable("EmployeeStatus");

            entity.Property(e => e.Empid)
                .ValueGeneratedNever()
                .HasColumnName("empid");
            entity.Property(e => e.Role)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("role");
            entity.Property(e => e.Salary)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("salary");

            entity.HasOne(d => d.Emp).WithOne(p => p.EmployeeStatusNavigation)
                .HasForeignKey<EmployeeStatus>(d => d.Empid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeS__empid__4CA06362");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjId).HasName("PK__Projects__A04A0C2D2A2C8EAF");

            entity.Property(e => e.ProjId)
                .ValueGeneratedNever()
                .HasColumnName("proj_id");
            entity.Property(e => e.Dept)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("dept");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.ProjectDuration).HasColumnName("project_duration");

            entity.HasOne(d => d.Manager).WithMany(p => p.Projects)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__Projects__manage__403A8C7D");
        });

        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__ProjectA__BC799E1F9A896CCF");

            entity.ToTable("ProjectAssignment");

            entity.Property(e => e.ProjectId)
                .ValueGeneratedNever()
                .HasColumnName("project_id");
            entity.Property(e => e.AllocationDate).HasColumnName("allocation_date");
            entity.Property(e => e.BillingStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("billing_status");
            entity.Property(e => e.EmployeeBillingStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("employee_billing_status");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");

            entity.HasOne(d => d.Employee).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__ProjectAs__emplo__48CFD27E");

            entity.HasOne(d => d.Project).WithOne(p => p.ProjectAssignment)
                .HasForeignKey<ProjectAssignment>(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectAs__proje__49C3F6B7");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__Reports__779B7C580E36B222");

            entity.Property(e => e.ReportId)
                .ValueGeneratedNever()
                .HasColumnName("report_id");
            entity.Property(e => e.GeneratedAt).HasColumnName("generated_at");
            entity.Property(e => e.GeneratedBy)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("generated_by");
            entity.Property(e => e.Link)
                .HasColumnType("text")
                .HasColumnName("link");
            entity.Property(e => e.Type)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.GeneratedByNavigation).WithMany(p => p.Reports)
                .HasPrincipalKey(p => p.Role1)
                .HasForeignKey(d => d.GeneratedBy)
                .HasConstraintName("FK__Reports__generat__45F365D3");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__760965CCF8E7F1A1");

            entity.HasIndex(e => e.Role1, "UQ__Roles__863D214873199101").IsUnique();

            entity.Property(e => e.RoleId)
                .ValueGeneratedNever()
                .HasColumnName("role_id");
            entity.Property(e => e.Role1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("role");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Empid).HasName("PK__Users__AF4CE865AB35169A");

            entity.Property(e => e.Empid)
                .ValueGeneratedNever()
                .HasColumnName("empid");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.Emp).WithOne(p => p.User)
                .HasForeignKey<User>(d => d.Empid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__empid__3D5E1FD2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
