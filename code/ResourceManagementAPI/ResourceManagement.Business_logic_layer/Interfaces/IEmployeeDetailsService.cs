using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IEmployeeDetailsService
    {
        // Profile
        Task<EmployeeProfileDto?> GetMyProfileAsync(EmployeeIdDto dto);
        Task<string> CreateEmployeeAsync(EmployeeProfileDto dto);
        Task<bool> UpdateMyProfileAsync(EmployeeProfileDto dto);
        Task<bool> DeleteEmployeeAsync(EmployeeIdDto dto);
        Task<bool> UploadMyProfilePhotoAsync(ProfilePhotoUploadDto dto);

        // Payrolls
        Task<IEnumerable<PayrollDto>> GetMyPayrollsAsync(EmployeeIdDto dto);
        Task<PayrollDto?> GetMyPayslipByIdAsync(PayslipRequestDto dto);
        Task<byte[]?> DownloadMyPayslipAsync(PayslipRequestDto dto);

        // Documents
        Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(EmployeeIdDto dto);
        Task<byte[]?> DownloadMyDocumentAsync(DocumentRequestDto dto);
        Task<bool> UploadMyDocumentAsync(EmployeeDocumentUploadDto dto);

        // Skills
        Task<IEnumerable<EmployeeSkillDto>> GetMySkillsAsync(EmployeeIdDto dto);
    }
}
