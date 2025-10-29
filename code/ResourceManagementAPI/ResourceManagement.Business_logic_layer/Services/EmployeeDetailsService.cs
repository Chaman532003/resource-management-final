using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeeDetailsService : IEmployeeDetailsService
    {
        private readonly IEmployeeDetailsRepository _repository;

        public EmployeeDetailsService(IEmployeeDetailsRepository repository)
        {
            _repository = repository;
        }

        public async Task<Employee?> GetMyProfileAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.GetMyProfileAsync(dto);
        }

        public async Task<string> CreateEmployeeAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.CreateEmployeeAsync(dto);
        }

        public async Task<bool> DeleteEmployeeAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return false;
            return await _repository.DeleteEmployeeAsync(dto);
        }

        public async Task<bool> UpdateMyProfileAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.UpdateMyProfileAsync(dto);
        }

        public async Task<bool> UploadMyProfilePhotoAsync(ProfilePhotoUploadDto dto)
        {
            if (dto == null || dto.PhotoData == null || dto.PhotoData.Length == 0) return false;
            return await _repository.UploadMyProfilePhotoAsync(dto);
        }

        public async Task<IEnumerable<Payroll>> GetMyPayrollsAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.GetMyPayrollsAsync(dto);
        }

        public async Task<Payroll?> GetMyPayslipByIdAsync(PayslipRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.GetMyPayslipByIdAsync(dto);
        }

        public async Task<byte[]?> DownloadMyPayslipAsync(PayslipRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.DownloadMyPayslipAsync(dto);
        }

        public async Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.GetMyDocumentsAsync(dto);
        }

        public async Task<byte[]?> DownloadMyDocumentAsync(DocumentRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.DownloadMyDocumentAsync(dto);
        }

        public async Task<bool> UploadMyDocumentAsync(EmployeeDocumentUploadDto dto)
        {
            if (dto == null || dto.Document == null || dto.Document.Length == 0) return false;
            return await _repository.UploadMyDocumentAsync(dto);
        }

        public async Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.GetMySkillsAsync(dto);
        }
    }
}