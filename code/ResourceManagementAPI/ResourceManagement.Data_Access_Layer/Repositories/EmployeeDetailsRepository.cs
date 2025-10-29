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

        public async Task<Employee?> GetMyProfileAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return null;

            return await _context.Employees
                .Include(e => e.Dept)
                .Include(e => e.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmpId == dto.EmpId);
        }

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

        public async Task<bool> DeleteEmployeeAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return false;

            var employee = await _context.Employees.FindAsync(dto.EmpId);
            if (employee == null) return false;

            employee.Status = "Inactive";
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateMyProfileAsync(EmployeeProfileDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return false;

            var employee = await _context.Employees.FirstOrDefaultAsync(em => em.EmpId == dto.EmpId);
            if (employee == null) return false;

            _context.Employees.Update(employee);
            _mapper.Map(dto, employee);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UploadMyProfilePhotoAsync(ProfilePhotoUploadDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId) || dto.PhotoData == null || dto.PhotoData.Length == 0)
                return false;

            var employee = await _context.Employees.FindAsync(dto.EmpId);
            if (employee == null) return false;

            employee.EmpPhoto = dto.PhotoData;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Payroll>> GetMyPayrollsAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return Enumerable.Empty<Payroll>();

            return await _context.Payrolls
                .Where(p => p.EmployeeId == dto.EmpId)
                .OrderByDescending(p => p.ProcessedDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Payroll?> GetMyPayslipByIdAsync(PayslipRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId) || string.IsNullOrWhiteSpace(dto.PayrollId))
                return null;

            return await _context.Payrolls
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PayrollId == dto.PayrollId && p.EmployeeId == dto.EmpId);
        }

        public async Task<byte[]?> DownloadMyPayslipAsync(PayslipRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId) || string.IsNullOrWhiteSpace(dto.PayrollId))
                return null;

            var payroll = await GetMyPayslipByIdAsync(dto);
            return payroll != null ? GeneratePayslipPdf(payroll) : null;
        }

        public async Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return Enumerable.Empty<DocumentDto>();

            var employee = await _context.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmpId == dto.EmpId);
            if (employee == null) return Enumerable.Empty<DocumentDto>();

            var documents = new List<DocumentDto>();

            if (employee.AadharCard != null)
                documents.Add(new DocumentDto
                {
                    DocumentType = DocumentTypes.AadharCard,
                    FileName = DocumentNames.AadharCardDisplay,
                    UploadedDate = DateTime.Now
                });

            if (employee.Pancard != null)
                documents.Add(new DocumentDto
                {
                    DocumentType = DocumentTypes.Pancard,
                    FileName = DocumentNames.PancardDisplay,
                    UploadedDate = DateTime.Now
                });

            return documents;
        }

        public async Task<byte[]?> DownloadMyDocumentAsync(DocumentRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId) || string.IsNullOrWhiteSpace(dto.DocumentType))
                return null;

            var employee = await _context.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmpId == dto.EmpId);
            if (employee == null) return null;

            return dto.DocumentType switch
            {
                DocumentTypes.AadharCard => employee.AadharCard,
                DocumentTypes.Pancard => employee.Pancard,
                _ => null
            };
        }

        public async Task<bool> UploadMyDocumentAsync(EmployeeDocumentUploadDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId) ||
                string.IsNullOrWhiteSpace(dto.DocumentType) ||
                dto.Document == null || dto.Document.Length == 0)
                return false;

            var employee = await _context.Employees.FindAsync(dto.EmpId);
            if (employee == null) return false;

            switch (dto.DocumentType)
            {
                case DocumentTypes.AadharCard:
                    employee.AadharCard = dto.Document;
                    break;
                case DocumentTypes.Pancard:
                    employee.Pancard = dto.Document;
                    break;
                default:
                    return false;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return Enumerable.Empty<EmployeeSkill>();

            return await _context.EmployeeSkills
                .Include(es => es.Skill)
                .Where(es => es.EmployeeId == dto.EmpId)
                .AsNoTracking()
                .ToListAsync();
        }

        private byte[] GeneratePayslipPdf(Payroll payroll)
        {
            var content = $"Payroll ID: {payroll.PayrollId}\nBasic Salary: {payroll.BasicSalary}\nNet Pay: {payroll.NetPay}";
            return System.Text.Encoding.UTF8.GetBytes(content);
        }
    }
}