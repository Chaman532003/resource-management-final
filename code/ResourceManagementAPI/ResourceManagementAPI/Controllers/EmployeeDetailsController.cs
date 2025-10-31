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

        public EmployeeDetailsController(IEmployeeDetailsService service)
        {
            _service = service;
        }

       

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyProfile([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _service.GetMyProfileAsync(dto);
            return employee is not null ? Ok(employee) : NotFound();
        }

        [HttpPost("profile")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empId = await _service.CreateEmployeeAsync(dto);
            return Ok(new { EmpId = empId });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] EmployeeProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _service.UpdateMyProfileAsync(dto);
            return success ? Ok() : BadRequest();
        }

        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteEmployee([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var deleted = await _service.DeleteEmployeeAsync(dto);
            return deleted ? NoContent() : NotFound();
        }

        [HttpPost("profile/photo")]
        public async Task<IActionResult> UploadMyProfilePhoto([FromBody] ProfilePhotoUploadDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var uploaded = await _service.UploadMyProfilePhotoAsync(dto);
            return uploaded ? Ok() : BadRequest();
        }

        

        [HttpGet("payrolls")]
        public async Task<IActionResult> GetMyPayrolls([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var payrolls = await _service.GetMyPayrollsAsync(dto);
            return Ok(payrolls);
        }

        [HttpGet("payrolls/get")]
        public async Task<IActionResult> GetMyPayslipById([FromBody] PayslipRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var payslip = await _service.GetMyPayslipByIdAsync(dto);
            return payslip is not null ? Ok(payslip) : NotFound();
        }

        [HttpPost("payrolls/download")]
        public async Task<IActionResult> DownloadMyPayslip([FromBody] PayslipRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var pdf = await _service.DownloadMyPayslipAsync(dto);
            return pdf is not null
                ? File(pdf, "application/pdf", "payslip.pdf")
                : NotFound();
        }

       

        [HttpGet("documents")]
        public async Task<IActionResult> GetMyDocuments([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var docs = await _service.GetMyDocumentsAsync(dto);
            return Ok(docs);
        }

        [HttpPost("documents/download")]
        public async Task<IActionResult> DownloadMyDocument([FromBody] DocumentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var data = await _service.DownloadMyDocumentAsync(dto);
            return data is not null
                ? File(data, "application/octet-stream", "document.pdf")
                : NotFound();
        }

        [HttpPost("documents/upload")]
        public async Task<IActionResult> UploadMyDocument([FromBody] EmployeeDocumentUploadDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var uploaded = await _service.UploadMyDocumentAsync(dto);
            return uploaded ? Ok() : BadRequest();
        }


        [HttpGet("skills")]
        public async Task<IActionResult> GetMySkills([FromBody] EmployeeIdDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var skills = await _service.GetMySkillsAsync(dto);
            return Ok(skills);
        }
    }
}
