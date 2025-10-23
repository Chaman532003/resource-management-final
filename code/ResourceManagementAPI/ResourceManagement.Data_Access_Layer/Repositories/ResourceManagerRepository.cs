//using AutoMapper;
//using Microsoft.EntityFrameworkCore;
//using ResourceManagement.Data_Access_Layer.DTOs;
//using ResourceManagement.Data_Access_Layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace ResourceManagement.Data_Access_Layer.Repositories
//{
//    public class ResourceManagerRepository : IResourceManagerRepository
//    {
//        private readonly ResourceManagementDbContext _context;
//        private readonly IMapper _mapper;

//        public ResourceManagerRepository(ResourceManagementDbContext context, IMapper mapper)
//        {
//            _context = context;
//            _mapper = mapper;
//        }

//        // 1️⃣ Get all employees
//        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
//        {
//            return await _context.Employees
//                .Include(e => e.Dept)
//                .Include(e => e.Role)
//                .Include(e => e.ProjectAssignments!)
//                    .ThenInclude(pa => pa.Project)
//                .AsNoTracking()
//                .ToListAsync();
//        }

//        // 2️⃣ Get single employee details by ID
//        public async Task<Employee?> GetEmployeeByIdAsync(string empId)
//        {
//            if (string.IsNullOrWhiteSpace(empId))
//                return null;

//            return await _context.Employees
//                .Include(e => e.Dept)
//                .Include(e => e.Role)
//                .Include(e => e.ProjectAssignments!)
//                    .ThenInclude(pa => pa.Project)
//                .AsNoTracking()
//                .FirstOrDefaultAsync(e => e.EmpId == empId);
//        }

//        // 3️⃣ Get employees currently not assigned to any active project
//        public async Task<IEnumerable<Employee>> GetAvailableEmployeesAsync()
//        {
//            var activeAssignments = await _context.ProjectAssignments
//                .Select(pa => pa.EmployeeId)
//                .ToListAsync();

//            return await _context.Employees
//                .Where(e => !activeAssignments.Contains(e.EmpId))
//                .Include(e => e.Dept)
//                .Include(e => e.Role)
//                .AsNoTracking()
//                .ToListAsync();
//        }

//        // 4️⃣ Get all projects with assigned employees
//        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
//        {
//            return await _context.Projects
//                .Include(p => p.Assignments!)
//                    .ThenInclude(pa => pa.Employee)
//                .AsNoTracking()
//                .ToListAsync();
//        }

//        // 5️⃣ Get assignments of a specific project
//        public async Task<IEnumerable<ProjectAssignment>> GetProjectAssignmentsAsync(string projectId)
//        {
//            if (string.IsNullOrWhiteSpace(projectId))
//                return Enumerable.Empty<ProjectAssignment>();

//            return await _context.ProjectAssignments
//                .Include(pa => pa.Employee)
//                .Include(pa => pa.Project)
//                .Where(pa => pa.ProjectId == projectId)
//                .AsNoTracking()
//                .ToListAsync();
//        }

//        // 6️⃣ Assign employee to a project
//        public async Task<bool> AssignEmployeeToProjectAsync(ProjectAssignmentDto dto)
//        {
//            if (dto == null || string.IsNullOrEmpty(dto.EmployeeId) || string.IsNullOrEmpty(dto.ProjectId))
//                return false;

//            var alreadyAssigned = await _context.ProjectAssignments
//                .AnyAsync(pa => pa.EmployeeId == dto.EmployeeId && pa.ProjectId == dto.ProjectId);

//            if (alreadyAssigned)
//                return false;

//            var assignment = _mapper.Map<ProjectAssignment>(dto);
//            assignment.AssignmentId = Guid.NewGuid().ToString();
//            assignment.AssignedDate ??= DateTime.Now;

//            await _context.ProjectAssignments.AddAsync(assignment);
//            return await _context.SaveChangesAsync() > 0;
//        }

//        // 7️⃣ Remove employee from a project
//        public async Task<bool> RemoveEmployeeFromProjectAsync(string empId, string projectId)
//        {
//            if (string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(projectId))
//                return false;

//            var assignment = await _context.ProjectAssignments
//                .FirstOrDefaultAsync(pa => pa.EmployeeId == empId && pa.ProjectId == projectId);

//            if (assignment == null)
//                return false;

//            _context.ProjectAssignments.Remove(assignment);
//            return await _context.SaveChangesAsync() > 0;
//        }

//        // 8️⃣ Update assignment details (e.g., RoleInProject or EndDate)
//        public async Task<bool> UpdateAssignmentAsync(string assignmentId, ProjectAssignmentDto dto)
//        {
//            if (string.IsNullOrWhiteSpace(assignmentId) || dto == null)
//                return false;

//            var assignment = await _context.ProjectAssignments.FindAsync(assignmentId);
//            if (assignment == null)
//                return false;

//            _mapper.Map(dto, assignment);
//            return await _context.SaveChangesAsync() > 0;
//        }

//        // 9️⃣ Get unassigned projects (no employees yet)
//        public async Task<IEnumerable<Project>> GetUnassignedProjectsAsync()
//        {
//            var assignedProjectIds = await _context.ProjectAssignments
//                .Select(pa => pa.ProjectId)
//                .Distinct()
//                .ToListAsync();

//            return await _context.Projects
//                .Where(p => !assignedProjectIds.Contains(p.ProjectId))
//                .AsNoTracking()
//                .ToListAsync();
//        }

//        // 🔟 Get employees assigned to multiple projects (for analytics)
//        public async Task<IEnumerable<Employee>> GetMultiProjectEmployeesAsync()
//        {
//            var employeeIds = await _context.ProjectAssignments
//                .GroupBy(pa => pa.EmployeeId)
//                .Where(g => g.Count() > 1)
//                .Select(g => g.Key)
//                .ToListAsync();

//            return await _context.Employees
//                .Where(e => employeeIds.Contains(e.EmpId))
//                .Include(e => e.ProjectAssignments!)
//                    .ThenInclude(pa => pa.Project)
//                .AsNoTracking()
//                .ToListAsync();
//        }
//    }
//}
