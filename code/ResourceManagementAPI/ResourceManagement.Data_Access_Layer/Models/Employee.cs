using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagementAPI.Models;
using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Employee
{
    public string EmpId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] EmpImg { get; set; }
    public byte[] EmpPhoto { get; set; }
    public string EmployeeType { get; set; }
    public string DeptId { get; set; }
    public string RoleId { get; set; }
    public string Location { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string Status { get; set; }
    public byte[] AadharCard { get; set; }
    public byte[] PANCard { get; set; }
    public string BankName { get; set; }
    public string AccountNumber { get; set; }
    public string IFSCCode { get; set; }
    public string WorkStatus { get; set; }
    public string AvailabilityStatus { get; set; }
    public DateTime JoiningDate { get; set; }

    // Navigation
    public Department Department { get; set; }
    public Role Role { get; set; }

    public ICollection<User> Users { get; set; }
    public ICollection<EmployeeSkill> EmployeeSkills { get; set; }
    public ICollection<Project> ManagedProjects { get; set; }
    public ICollection<ProjectAssignment> ProjectAssignments { get; set; }
    public ICollection<Task> AssignedTasks { get; set; }
    public ICollection<Task> CreatedTasks { get; set; }
    public ICollection<Timesheet> Timesheets { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; }
    public ICollection<Payroll> Payrolls { get; set; }
    public ICollection<InternPerformance> InternPerformances { get; set; }
    public ICollection<EmployeePerformance> EmployeePerformances { get; set; }
    public ICollection<Alert> Alerts { get; set; }
}
