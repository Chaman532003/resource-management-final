using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Constants;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class EmployeeDetailsRepository : IEmployeeDetailsRepository
    {
        private readonly ResourceManagementDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeDetailsRepository(ResourceManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Employee?> GetMyProfileAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return null;
            
            return await _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmpId == empId);
        }

<<<<<<< HEAD
=======

>>>>>>> f2b7effa82edb5368cef61462ee81c1998e59432
        public async Task<string> CreateEmployeeAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            
            var empId = $"EMP{DateTime.Now:yyyyMMddHHmmss}";
            var employee = _mapper.Map<Employee>(dto);
            employee.EmpId = empId;
            employee.Status = "Active";
            employee.JoiningDate = DateOnly.FromDateTime(DateTime.Now);
            
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return empId;
        }

        public async Task<bool> DeleteEmployeeAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return false;
            
            var employee = await _context.Employees.FindAsync(empId);
            if (employee == null) return false;
            
            employee.Status = "Inactive";
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateMyProfileAsync(string empId, EmployeeProfileDto dto)
        {
            if (string.IsNullOrWhiteSpace(empId) || dto == null) return false;
            
            var employee = await _context.Employees.FindAsync(empId);
            if (employee == null) return false;

            _mapper.Map(dto, employee);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UploadMyProfilePhotoAsync(string empId, byte[] photoData)
        {
            if (string.IsNullOrWhiteSpace(empId) || photoData == null || photoData.Length == 0) return false;
            
            var employee = await _context.Employees.FindAsync(empId);
            if (employee == null) return false;

            employee.EmpPhoto = photoData;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Payroll>> GetMyPayrollsAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return Enumerable.Empty<Payroll>();
            
            return await _context.Payrolls
                .Where(p => p.EmployeeId == empId)
                .OrderByDescending(p => p.ProcessedDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Payroll?> GetMyPayslipByIdAsync(string empId, string payrollId)
        {
            if (string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(payrollId)) return null;
            
            return await _context.Payrolls
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PayrollId == payrollId && p.EmployeeId == empId);
        }

        public async Task<byte[]?> DownloadMyPayslipAsync(string empId, string payrollId)
        {
            if (string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(payrollId)) return null;
            
            var payroll = await GetMyPayslipByIdAsync(empId, payrollId);
            return payroll != null ? GeneratePayslipPdf(payroll) : null;
        }

        public async Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return Enumerable.Empty<DocumentDto>();
            
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmpId == empId);
            if (employee == null) return Enumerable.Empty<DocumentDto>();

            var documents = new List<DocumentDto>();
            
            if (employee.AadharCard != null)
                documents.Add(new DocumentDto { DocumentType = DocumentTypes.AadharCard, FileName = DocumentNames.AadharCardDisplay, UploadedDate = DateTime.Now });
            
            if (employee.Pancard != null)
                documents.Add(new DocumentDto { DocumentType = DocumentTypes.Pancard, FileName = DocumentNames.PancardDisplay, UploadedDate = DateTime.Now });

            return documents;
        }

        public async Task<byte[]?> DownloadMyDocumentAsync(string empId, string documentType)
        {
            if (string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(documentType)) return null;
            
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmpId == empId);
            if (employee == null) return null;

            return documentType switch
            {
                DocumentTypes.AadharCard => employee.AadharCard,
                DocumentTypes.Pancard => employee.Pancard,
                _ => null
            };
        }

        public async Task<bool> UploadMyDocumentAsync(string empId, string documentType, byte[] document)
        {
            if (string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(documentType) || document == null || document.Length == 0) return false;
            
            var employee = await _context.Employees.FindAsync(empId);
            if (employee == null) return false;

            switch (documentType)
            {
                case DocumentTypes.AadharCard:
                    employee.AadharCard = document;
                    break;
                case DocumentTypes.Pancard:
                    employee.Pancard = document;
                    break;
                default:
                    return false;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return Enumerable.Empty<EmployeeSkill>();
            
            return await _context.EmployeeSkills
                .Include(es => es.Skill)
                .Where(es => es.EmployeeId == empId)
                .AsNoTracking()
                .ToListAsync();
        }

        private byte[] GeneratePayslipPdf(Payroll payroll)
        {
<<<<<<< HEAD
=======
<<<<<<< HEAD
=======

>>>>>>> f2b7effa82edb5368cef61462ee81c1998e59432
>>>>>>> 320db5384e80e37263958a420692b5f6e099b7ca
            var content = $"Payroll ID: {payroll.PayrollId}\nBasic Salary: {payroll.BasicSalary}\nNet Pay: {payroll.NetPay}";
            return System.Text.Encoding.UTF8.GetBytes(content);
        }

       
    }
}