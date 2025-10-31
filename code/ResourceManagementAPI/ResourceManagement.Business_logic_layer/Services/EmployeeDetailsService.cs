using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeeDetailsService : IEmployeeDetailsService
    {
        private readonly IEmployeeDetailsRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeDetailsService(IEmployeeDetailsRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public EmployeeDetailsService(IEmployeeDetailsRepository repository)
        {
            _repository = repository;
            
        }

        public async Task<EmployeeProfileDto?> GetMyProfileAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var employee = await _repository.GetMyProfileAsync(dto);
            return _mapper.Map<EmployeeProfileDto?>(employee);
        }

        public async Task<string> CreateEmployeeAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.CreateEmployeeAsync(dto);
        }

        public async Task<bool> UpdateMyProfileAsync(EmployeeProfileDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return await _repository.UpdateMyProfileAsync(dto);
        }

        public async Task<bool> DeleteEmployeeAsync(EmployeeIdDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.EmpId)) return false;
            return await _repository.DeleteEmployeeAsync(dto);
        }

        public async Task<bool> UploadMyProfilePhotoAsync(ProfilePhotoUploadDto dto)
        {
            if (dto?.PhotoData == null || dto.PhotoData.Length == 0) return false;
            return await _repository.UploadMyProfilePhotoAsync(dto);
        }

        
        public async Task<IEnumerable<PayrollDto>> GetMyPayrollsAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var payrolls = await _repository.GetMyPayrollsAsync(dto);
            return _mapper.Map<IEnumerable<PayrollDto>>(payrolls);
        }

        public async Task<PayrollDto?> GetMyPayslipByIdAsync(PayslipRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var payroll = await _repository.GetMyPayslipByIdAsync(dto);
            return _mapper.Map<PayrollDto?>(payroll);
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
            if (dto?.Document == null || dto.Document.Length == 0) return false;
            return await _repository.UploadMyDocumentAsync(dto);
        }

        public async Task<IEnumerable<EmployeeSkillDto>> GetMySkillsAsync(EmployeeIdDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var skills = await _repository.GetMySkillsAsync(dto);
            return _mapper.Map<IEnumerable<EmployeeSkillDto>>(skills);
        }
    }
}
