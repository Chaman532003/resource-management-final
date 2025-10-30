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
        public async Task<IActionResult> GetById(GenericArgument arg)
        {
            var result = await _payrollService.GetPayRollByIdAsync(arg.argument);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet("employee-payroll")]
        public async Task<IActionResult> GetByEmployee(GenericArgument arg)
        {
            var result = await _payrollService.GetPayRollByEmployeeIdAsync(arg.argument);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PayrollDto dto)
        {
            var result = await _payrollService.CreatePayRollAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.PayrollId }, result);
        }

        [HttpPut("payroll")]
        public async Task<IActionResult> Update([FromBody] PayrollDto dto)
        {
            var result = await _payrollService.UpdatePayRollAsync(dto);
            return Ok(result);
        }


        [HttpDelete("payroll")]
        public async Task<IActionResult> Delete(GenericArgument arg)
        {
            await _payrollService.DeletePayRollAsync(arg.argument);
            return NoContent();
        }
    }
}
