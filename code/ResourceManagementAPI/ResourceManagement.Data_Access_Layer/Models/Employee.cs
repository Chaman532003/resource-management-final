using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Employee
{
    public string EmpId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public byte[]? EmpImg { get; set; }

    public byte[]? EmpPhoto { get; set; }

    public string? EmployeeType { get; set; }

    public string? DeptId { get; set; }

    public string? RoleId { get; set; }

    public string? Location { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? Status { get; set; }

    public byte[]? AadharCard { get; set; }

    public byte[]? Pancard { get; set; }

    public string? BankName { get; set; }

    public string? AccountNumber { get; set; }

    public string? Ifsccode { get; set; }

    public string? WorkStatus { get; set; }

    public string? AvailabilityStatus { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    public virtual Department? Dept { get; set; }

    public virtual ICollection<EmployeePerformance> EmployeePerformanceEmployees { get; set; } = new List<EmployeePerformance>();

    public virtual ICollection<EmployeePerformance> EmployeePerformanceEvaluatedByNavigations { get; set; } = new List<EmployeePerformance>();

    public virtual ICollection<EmployeeSkill> EmployeeSkillEmployees { get; set; } = new List<EmployeeSkill>();

    public virtual ICollection<EmployeeSkill> EmployeeSkillVerifiedByNavigations { get; set; } = new List<EmployeeSkill>();

    public virtual ICollection<InternPerformance> InternPerformanceEvaluatedByNavigations { get; set; } = new List<InternPerformance>();

    public virtual ICollection<InternPerformance> InternPerformanceInterns { get; set; } = new List<InternPerformance>();

    public virtual ICollection<LeaveRequest> LeaveRequestApprovedByNavigations { get; set; } = new List<LeaveRequest>();

    public virtual ICollection<LeaveRequest> LeaveRequestEmployees { get; set; } = new List<LeaveRequest>();

    public virtual ICollection<Payroll> PayrollEmployees { get; set; } = new List<Payroll>();

    public virtual ICollection<Payroll> PayrollProcessedByNavigations { get; set; } = new List<Payroll>();

    public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<Task> TaskAssignedByNavigations { get; set; } = new List<Task>();

    public virtual ICollection<Task> TaskAssignedToNavigations { get; set; } = new List<Task>();

    public virtual ICollection<Timesheet> TimesheetApprovedByNavigations { get; set; } = new List<Timesheet>();

    public virtual ICollection<Timesheet> TimesheetEmployees { get; set; } = new List<Timesheet>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
