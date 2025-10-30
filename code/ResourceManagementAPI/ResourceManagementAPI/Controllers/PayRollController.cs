using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayRollService _payrollService;

        public PayrollController(IPayRollService payrollService)
        {
            _payrollService = payrollService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _payrollService.GetAllPayRollAsync();
            return Ok(result);
        }

        [HttpGet("payroll")]
        public async Task<IActionResult> GetById([FromBody] GenericArgument arg)
        {
            var result = await _payrollService.GetPayRollByIdAsync(arg.argument);
            if (result == null)
                return NotFound($"Payroll with ID {arg.argument} not found.");

            return Ok(result);
        }

        [HttpGet("employee-payroll")]
        public async Task<IActionResult> GetByEmployee([FromBody] GenericArgument arg)
        {
            var result = await _payrollService.GetPayRollByEmployeeIdAsync(arg.argument);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PayrollDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid payroll data.");

            var created = await _payrollService.CreatePayRollAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.PayrollId }, created);
        }

        [HttpPut("payroll")]
        public async Task<IActionResult> Update([FromBody] PayrollDto dto)
        {
            var updated = await _payrollService.UpdatePayRollAsync(dto);
            if (updated == null)
                return NotFound($"Payroll with ID {dto.PayrollId} not found.");

            return Ok(updated);
        }

        [HttpDelete("payroll")]
        public async Task<IActionResult> Delete([FromBody] GenericArgument arg)
        {
            var deleted = await _payrollService.DeletePayRollAsync(arg.argument);
            if (!deleted)
                return NotFound($"Payroll with ID {arg.argument} not found.");

            return Ok($"Payroll with ID {arg.argument} deleted successfully.");
        }
    }
}
