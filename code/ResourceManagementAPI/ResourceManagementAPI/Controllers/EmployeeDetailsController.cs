using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeDetailsController : ControllerBase
    {
        private readonly IEmployeeDetailsService _service;
        private readonly IMapper _mapper;

        public EmployeeDetailsController(IEmployeeDetailsService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("{empId}/profile")]
        public async Task<IActionResult> GetMyProfile(string empId)
        {
            var employee = await _service.GetMyProfileAsync(empId);
            if (employee == null) return NotFound();

            var profileDto = _mapper.Map<EmployeeProfileDto>(employee);
            return Ok(profileDto);
        }

<<<<<<< HEAD
=======
        [HttpPost("profile")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var empId = await _service.CreateEmployeeAsync(dto);
            return CreatedAtAction(nameof(GetMyProfile), new { empId }, new { EmpId = empId });
        }

        [HttpDelete("{empId}")]
        public async Task<IActionResult> DeleteEmployee(string empId)
        {
            var result = await _service.DeleteEmployeeAsync(empId);
            return result ? NoContent() : NotFound();
        }

>>>>>>> f4ebedec25dd4454731fee836c21cb00fda4cf9b
        [HttpPut("{empId}/profile")]
        public async Task<IActionResult> UpdateMyProfile(string empId, [FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateMyProfileAsync(empId, dto);
            return result ? Ok() : BadRequest();
        }

        [HttpPost("{empId}/profile/photo")]
        public async Task<IActionResult> UploadMyProfilePhoto(string empId, IFormFile photo)
        {
            if (photo == null || photo.Length == 0) return BadRequest("No photo provided");

            using var memoryStream = new MemoryStream();
            await photo.CopyToAsync(memoryStream);
            var photoData = memoryStream.ToArray();

            var result = await _service.UploadMyProfilePhotoAsync(empId, photoData);
            return result ? Ok() : BadRequest();
        }

        [HttpGet("{empId}/payrolls")]
        public async Task<IActionResult> GetMyPayrolls(string empId)
        {
            var payrolls = await _service.GetMyPayrollsAsync(empId);
            var payrollDtos = _mapper.Map<IEnumerable<PayrollDto>>(payrolls);
            return Ok(payrollDtos);
        }

        [HttpGet("{empId}/payrolls/{payrollId}")]
        public async Task<IActionResult> GetMyPayslipById(string empId, string payrollId)
        {
            var payroll = await _service.GetMyPayslipByIdAsync(empId, payrollId);
            if (payroll == null) return NotFound();

            var payrollDto = _mapper.Map<PayrollDto>(payroll);
            return Ok(payrollDto);
        }

        [HttpGet("{empId}/payrolls/{payrollId}/download")]
        public async Task<IActionResult> DownloadMyPayslip(string empId, string payrollId)
        {
            var pdfData = await _service.DownloadMyPayslipAsync(empId, payrollId);
            if (pdfData == null) return NotFound();

            return File(pdfData, "application/pdf", $"payslip_{payrollId}.pdf");
        }

        [HttpGet("{empId}/documents")]
        public async Task<IActionResult> GetMyDocuments(string empId)
        {
            var documents = await _service.GetMyDocumentsAsync(empId);
            return Ok(documents);
        }

        [HttpGet("{empId}/documents/{documentType}/download")]
        public async Task<IActionResult> DownloadMyDocument(string empId, string documentType)
        {
            var documentData = await _service.DownloadMyDocumentAsync(empId, documentType);
            if (documentData == null) return NotFound();

            return File(documentData, "application/octet-stream", $"{documentType}.pdf");
        }

        [HttpPost("{empId}/documents/{documentType}")]
        public async Task<IActionResult> UploadMyDocument(string empId, string documentType, IFormFile document)
        {
            if (document == null || document.Length == 0) return BadRequest("No document provided");

            using var memoryStream = new MemoryStream();
            await document.CopyToAsync(memoryStream);
            var documentData = memoryStream.ToArray();

            var result = await _service.UploadMyDocumentAsync(empId, documentType, documentData);
            return result ? Ok() : BadRequest();
        }

        [HttpGet("{empId}/skills")]
        public async Task<IActionResult> GetMySkills(string empId)
        {
            var skills = await _service.GetMySkillsAsync(empId);
            var skillDtos = _mapper.Map<IEnumerable<SkillDto>>(skills);
            return Ok(skillDtos);
        }
    }
}