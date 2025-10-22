using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IEmployeeDetailsRepository
    {
        //  Profile
        Task<Employee?> GetMyProfileAsync(string empId);
<<<<<<< HEAD
        Task<bool> UpdateMyProfileAsync(string empId, EmployeeProfileDto dto);
=======
        Task<string> CreateEmployeeAsync(EmployeeProfileDto dto);
        Task<bool> UpdateMyProfileAsync(string empId, EmployeeProfileDto dto);
        Task<bool> DeleteEmployeeAsync(string empId);
>>>>>>> f4ebedec25dd4454731fee836c21cb00fda4cf9b
        Task<bool> UploadMyProfilePhotoAsync(string empId, byte[] photoData);

        //  Payslips
        Task<IEnumerable<Payroll>> GetMyPayrollsAsync(string empId);
        Task<Payroll?> GetMyPayslipByIdAsync(string empId, string payrollId);
        Task<byte[]?> DownloadMyPayslipAsync(string empId, string payrollId);

        //  Documents
        Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(string empId);
        Task<byte[]?> DownloadMyDocumentAsync(string empId, string documentType);
        Task<bool> UploadMyDocumentAsync(string empId, string documentType, byte[] document);

        //  Skills
        Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(string empId);
    }
}