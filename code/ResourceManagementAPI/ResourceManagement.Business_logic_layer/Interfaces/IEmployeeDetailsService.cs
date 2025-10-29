using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces;

public interface IEmployeeDetailsService
{
    //  Profile
    Task<Employee?> GetMyProfileAsync(EmployeeIdDto dto);
    Task<string> CreateEmployeeAsync(EmployeeProfileDto dto);
    Task<bool> UpdateMyProfileAsync(EmployeeProfileDto dto);
    Task<bool> DeleteEmployeeAsync(EmployeeIdDto dto);
    Task<bool> UploadMyProfilePhotoAsync(ProfilePhotoUploadDto dto);

    // Payslips
    Task<IEnumerable<Payroll>> GetMyPayrollsAsync(EmployeeIdDto dto);
    Task<Payroll?> GetMyPayslipByIdAsync(PayslipRequestDto dto);
    Task<byte[]?> DownloadMyPayslipAsync(PayslipRequestDto dto);

    //  Documents
    Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(EmployeeIdDto dto);
    Task<byte[]?> DownloadMyDocumentAsync(DocumentRequestDto dto);
    Task<bool> UploadMyDocumentAsync(EmployeeDocumentUploadDto dto);

    //  Skills
    Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(EmployeeIdDto dto);
}