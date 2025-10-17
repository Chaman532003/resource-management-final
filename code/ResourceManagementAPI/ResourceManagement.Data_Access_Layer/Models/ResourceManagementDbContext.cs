using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

<<<<<<< HEAD
namespace ResourceManagementAPI.Models;
=======
namespace ResourceManagement.Data_Access_Layer.Models;
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e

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

<<<<<<< HEAD
    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeePerformance> EmployeePerformances { get; set; }

    public virtual DbSet<EmployeeSkill> EmployeeSkills { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<InternPerformance> InternPerformances { get; set; }

    public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectAssignment> ProjectAssignments { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SkillMaster> SkillMasters { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<Timesheet> Timesheets { get; set; }

=======
    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeStatus> EmployeeStatuses { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<ResourceManager> ResourceManagers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
<<<<<<< HEAD
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-FAOLKJJ4;Initial Catalog=ResourceManagementDB;Integrated Security=True;Trustservercertificate=True;");
=======
        => optionsBuilder.UseSqlServer("Server=LAPTOP-FAOLKJJ4;Database=figmaProj;Integrated Security=True;TrustServerCertificate=True;");
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.AlertId).HasName("PK__Alert__EBB16A8DE5CA7B8F");

            entity.ToTable("Alert");

            entity.Property(e => e.AlertId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AlertType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.Message).HasMaxLength(500);

            entity.HasOne(d => d.Employee).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Alert__EmployeeI__17036CC0");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Departme__014881AE8EE460F7");

            entity.ToTable("Department");

            entity.HasIndex(e => e.DeptName, "UQ__Departme__5E508265D7789434").IsUnique();

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(250);
=======
            entity.HasIndex(e => e.EmployeeEmpid, "IX_Alerts_EmployeeEmpid");

            entity.Property(e => e.EmployeeEmpid).HasMaxLength(20);

            entity.HasOne(d => d.EmployeeEmp).WithMany(p => p.Alerts).HasForeignKey(d => d.EmployeeEmpid);
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
        });

        modelBuilder.Entity<Employee>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.EmpId).HasName("PK__Employee__AF2DBB9970C13909");

            entity.ToTable("Employee");

            entity.HasIndex(e => e.Email, "UQ__Employee__A9D10534EA1A15A9").IsUnique();

            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AccountNumber).HasMaxLength(30);
            entity.Property(e => e.AvailabilityStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Available");
            entity.Property(e => e.BankName).HasMaxLength(100);
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .HasDefaultValue("India");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EmployeeType).HasMaxLength(50);
            entity.Property(e => e.Ifsccode)
                .HasMaxLength(20)
                .HasColumnName("IFSCCode");
            entity.Property(e => e.JoiningDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Pancard).HasColumnName("PANCard");
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");
            entity.Property(e => e.WorkStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Office");

            entity.HasOne(d => d.Dept).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_Employee_Department");

            entity.HasOne(d => d.Role).WithMany(p => p.Employees)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_Employee_Role");
        });

        modelBuilder.Entity<EmployeePerformance>(entity =>
        {
            entity.HasKey(e => e.EmpPerfId).HasName("PK__Employee__9C01BB3B57F9F45C");

            entity.ToTable("EmployeePerformance");

            entity.Property(e => e.EmpPerfId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CommToClient).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EvaluatedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Feedback).HasMaxLength(500);
            entity.Property(e => e.ProjectDelivery).HasMaxLength(20);
            entity.Property(e => e.Quarter).HasMaxLength(10);
            entity.Property(e => e.Teamwork).HasMaxLength(20);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeePerformanceEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeP__Emplo__0C85DE4D");

            entity.HasOne(d => d.EvaluatedByNavigation).WithMany(p => p.EmployeePerformanceEvaluatedByNavigations)
                .HasForeignKey(d => d.EvaluatedBy)
                .HasConstraintName("FK__EmployeeP__Evalu__0D7A0286");
        });

        modelBuilder.Entity<EmployeeSkill>(entity =>
        {
            entity.HasKey(e => e.EmpSkillId).HasName("PK__Employee__726FF0926C369AE6");

            entity.ToTable("EmployeeSkill");

            entity.Property(e => e.EmpSkillId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CertificationPdf).HasColumnName("CertificationPDF");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProficiencyLevel).HasMaxLength(50);
            entity.Property(e => e.SkillId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSkillEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeS__Emplo__534D60F1");

            entity.HasOne(d => d.Skill).WithMany(p => p.EmployeeSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmployeeS__Skill__5441852A");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.EmployeeSkillVerifiedByNavigations)
                .HasForeignKey(d => d.VerifiedBy)
                .HasConstraintName("FK__EmployeeS__Verif__5535A963");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.HolidayId).HasName("PK__Holiday__2D35D57A6EED05BB");

            entity.ToTable("Holiday");

            entity.Property(e => e.HolidayId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasDefaultValue("India");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasDefaultValue("Admin");
            entity.Property(e => e.HolidayName).HasMaxLength(200);
        });

        modelBuilder.Entity<InternPerformance>(entity =>
        {
            entity.HasKey(e => e.PerfId).HasName("PK__InternPe__277808ED3EA4AA52");

            entity.ToTable("InternPerformance");

            entity.Property(e => e.PerfId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AttendanceScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CommToClient).HasMaxLength(20);
            entity.Property(e => e.EvaluatedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EvaluationDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Feedback).HasMaxLength(500);
            entity.Property(e => e.InternId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OverallScore)
                .HasComputedColumnSql("(([TechnicalScore]+[AttendanceScore])/(2))", true)
                .HasColumnType("decimal(10, 6)");
            entity.Property(e => e.Recommendation).HasMaxLength(100);
            entity.Property(e => e.TechnicalScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.EvaluatedByNavigation).WithMany(p => p.InternPerformanceEvaluatedByNavigations)
                .HasForeignKey(d => d.EvaluatedBy)
                .HasConstraintName("FK__InternPer__Evalu__05D8E0BE");

            entity.HasOne(d => d.Intern).WithMany(p => p.InternPerformanceInterns)
                .HasForeignKey(d => d.InternId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__InternPer__Inter__04E4BC85");
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__LeaveReq__796DB9593B6C2212");

            entity.ToTable("LeaveRequest");

            entity.Property(e => e.LeaveId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AppliedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.LeaveRequestApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__LeaveRequ__Appro__778AC167");

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveRequestEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LeaveRequ__Emplo__76969D2E");
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__Payroll__99DFC6722DEC3602");

            entity.ToTable("Payroll");

            entity.Property(e => e.PayrollId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Bonus)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Deductions)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NetPay)
                .HasComputedColumnSql("(([BasicSalary]+[Bonus])-[Deductions])", true)
                .HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProcessedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcessedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.PayrollEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payroll__Employe__7D439ABD");

            entity.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.PayrollProcessedByNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK__Payroll__Process__7E37BEF6");
=======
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
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
        });

        modelBuilder.Entity<Project>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ProjId).HasName("PK__Project__16212A1CDCF8A005");

            entity.ToTable("Project");

            entity.Property(e => e.ProjId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ManagerId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Planned");

            entity.HasOne(d => d.Dept).WithMany(p => p.Projects)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK__Project__DeptId__59063A47");

            entity.HasOne(d => d.Manager).WithMany(p => p.Projects)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__Project__Manager__59FA5E80");
        });

        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__ProjectA__32499E77ED16B07A");

            entity.ToTable("ProjectAssignment");

            entity.HasIndex(e => new { e.ProjectId, e.EmployeeId }, "UQ_ProjectAssignment").IsUnique();

            entity.Property(e => e.AssignmentId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AllocationDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProjectId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Employee).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectAs__Emplo__60A75C0F");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectAs__Proje__5FB337D6");
=======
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
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
        });

        modelBuilder.Entity<Role>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.RoleId).HasName("PK__Role__8AFACE1A85C9AC2C");

            entity.ToTable("Role");

            entity.HasIndex(e => e.RoleName, "UQ__Role__8A2B6160D1C2C484").IsUnique();

            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(100);
        });

        modelBuilder.Entity<SkillMaster>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("PK__SkillMas__DFA0918731065E38");

            entity.ToTable("SkillMaster");

            entity.HasIndex(e => e.SkillName, "UQ__SkillMas__B63C657131BD014B").IsUnique();

            entity.Property(e => e.SkillId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SkillName).HasMaxLength(100);
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PK__Task__7C6949B13063A345");

            entity.ToTable("Task");

            entity.Property(e => e.TaskId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AssignedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AssignedTo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EstimatedHours).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoggedHours)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Priority)
                .HasMaxLength(20)
                .HasDefaultValue("Normal");
            entity.Property(e => e.ProjectId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.TaskAssignedByNavigations)
                .HasForeignKey(d => d.AssignedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Task__AssignedBy__693CA210");

            entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.TaskAssignedToNavigations)
                .HasForeignKey(d => d.AssignedTo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Task__AssignedTo__68487DD7");

            entity.HasOne(d => d.Project).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Task__ProjectId__6754599E");
        });

        modelBuilder.Entity<Timesheet>(entity =>
        {
            entity.HasKey(e => e.TimesheetId).HasName("PK__Timeshee__848CBE2DC608347C");

            entity.ToTable("Timesheet");

            entity.Property(e => e.TimesheetId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApprovalStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HoursWorked).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ProjectId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TaskId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.TimesheetApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK__Timesheet__Appro__71D1E811");

            entity.HasOne(d => d.Employee).WithMany(p => p.TimesheetEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Timesheet__Emplo__6EF57B66");

            entity.HasOne(d => d.Project).WithMany(p => p.Timesheets)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Timesheet__Proje__6FE99F9F");

            entity.HasOne(d => d.Task).WithMany(p => p.Timesheets)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK__Timesheet__TaskI__70DDC3D8");
=======
            entity.Property(e => e.OrgRole).HasMaxLength(50);
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
        });

        modelBuilder.Entity<User>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4CA9786166");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E4D3395E2B").IsUnique();

            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Emp).WithMany(p => p.Users)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Employee");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Role");
=======
            entity.HasIndex(e => e.Empid, "IX_Users_Empid")
                .IsUnique()
                .HasFilter("([Empid] IS NOT NULL)");

            entity.Property(e => e.Empid).HasMaxLength(20);
            entity.Property(e => e.Password).HasMaxLength(20);

            entity.HasOne(d => d.Emp).WithOne(p => p.User).HasForeignKey<User>(d => d.Empid);
>>>>>>> 1873b38b79e52cb72d9edb18089c1d7be278038e
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
