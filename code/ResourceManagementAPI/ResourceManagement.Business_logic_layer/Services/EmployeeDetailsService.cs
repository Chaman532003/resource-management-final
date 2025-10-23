using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeeDetailsService 
    {
        private readonly IEmployeeDetailsRepository _repository;

        public EmployeeDetailsService(IEmployeeDetailsRepository repository)
        {
            _repository = repository;
        }

        public async Task<Employee?> GetMyProfileAsync(string empId)
        {
            return await _repository.GetMyProfileAsync(empId);
        }

<<<<<<< HEAD
=======

>>>>>>> f2b7effa82edb5368cef61462ee81c1998e59432
        public async Task<string> CreateEmployeeAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.CreateEmployeeAsync(dto);
        }

        public async Task<bool> DeleteEmployeeAsync(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId)) return false;
            return await _repository.DeleteEmployeeAsync(empId);
        }

        public async Task<bool> UpdateMyProfileAsync(string empId, EmployeeProfileDto dto)
        {
            return await _repository.UpdateMyProfileAsync(empId, dto);
        }

        public async Task<bool> UploadMyProfilePhotoAsync(string empId, byte[] photoData)
        {
            if (photoData == null || photoData.Length == 0) return false;
            return await _repository.UploadMyProfilePhotoAsync(empId, photoData);
        }

        public async Task<IEnumerable<Payroll>> GetMyPayrollsAsync(string empId)
        {
            return await _repository.GetMyPayrollsAsync(empId);
        }

        public async Task<Payroll?> GetMyPayslipByIdAsync(string empId, string payrollId)
        {
            return await _repository.GetMyPayslipByIdAsync(empId, payrollId);
        }

        public async Task<byte[]?> DownloadMyPayslipAsync(string empId, string payrollId)
        {
            return await _repository.DownloadMyPayslipAsync(empId, payrollId);
        }

        public async Task<IEnumerable<DocumentDto>> GetMyDocumentsAsync(string empId)
        {
            return await _repository.GetMyDocumentsAsync(empId);
        }

        public async Task<byte[]?> DownloadMyDocumentAsync(string empId, string documentType)
        {
            return await _repository.DownloadMyDocumentAsync(empId, documentType);
        }

        public async Task<bool> UploadMyDocumentAsync(string empId, string documentType, byte[] document)
        {
            if (document == null || document.Length == 0) return false;
            return await _repository.UploadMyDocumentAsync(empId, documentType, document);
        }

        public async Task<IEnumerable<EmployeeSkill>> GetMySkillsAsync(string empId)
        {
            return await _repository.GetMySkillsAsync(empId);
        }
    }
}