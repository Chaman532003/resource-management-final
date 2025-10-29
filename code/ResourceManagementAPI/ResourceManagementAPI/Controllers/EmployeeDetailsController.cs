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

        [HttpPost("profile/get")]
        public async Task<IActionResult> GetMyProfile([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employee = await _service.GetMyProfileAsync(dto);
            if (employee == null) return NotFound();

            return Ok(employee);
        }

        [HttpPost("profile")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var empId = await _service.CreateEmployeeAsync(dto);
            return Ok(new { EmpId = empId });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateMyProfileAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteEmployee([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.DeleteEmployeeAsync(dto);
            return result ? NoContent() : NotFound();
        }

        [HttpPost("profile/photo")]
        public async Task<IActionResult> UploadMyProfilePhoto([FromBody] ProfilePhotoUploadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UploadMyProfilePhotoAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpPost("payrolls")]
        public async Task<IActionResult> GetMyPayrolls([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var payrolls = await _service.GetMyPayrollsAsync(dto);
            return Ok(payrolls);
        }

        [HttpPost("payrolls/get")]
        public async Task<IActionResult> GetMyPayslipById([FromBody] PayslipRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var payroll = await _service.GetMyPayslipByIdAsync(dto);
            if (payroll == null) return NotFound();

            return Ok(payroll);
        }

        [HttpPost("payrolls/download")]
        public async Task<IActionResult> DownloadMyPayslip([FromBody] PayslipRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var pdfData = await _service.DownloadMyPayslipAsync(dto);
            if (pdfData == null) return NotFound();

            return File(pdfData, "application/pdf", $"payslip.pdf");
        }

        [HttpPost("documents")]
        public async Task<IActionResult> GetMyDocuments([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var documents = await _service.GetMyDocumentsAsync(dto);
            return Ok(documents);
        }

        [HttpPost("documents/download")]
        public async Task<IActionResult> DownloadMyDocument([FromBody] DocumentRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var documentData = await _service.DownloadMyDocumentAsync(dto);
            if (documentData == null) return NotFound();

            return File(documentData, "application/octet-stream", "document.pdf");
        }

        [HttpPost("documents/upload")]
        public async Task<IActionResult> UploadMyDocument([FromBody] EmployeeDocumentUploadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UploadMyDocumentAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpPost("skills")]
        public async Task<IActionResult> GetMySkills([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var skills = await _service.GetMySkillsAsync(dto);
            return Ok(skills);
        }
    }
}