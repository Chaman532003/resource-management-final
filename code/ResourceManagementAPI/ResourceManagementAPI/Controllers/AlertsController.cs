using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertController : ControllerBase
    {
        private readonly IAlertsService _service;

        public AlertController(IAlertsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAlerts()
        {
            var dtoList = await _service.GetAllAlertsAsync();
            return Ok(dtoList);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetAlertByAlertId([FromBody] GenericArgument request)
        {
            if (request == null || string.IsNullOrEmpty(request.argument))
                return BadRequest("AlertId is required.");

            var dto = await _service.GetAlertByAlertIdAsync(request.argument);
            if (dto == null)
                return NotFound("Alert not found.");

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddAlert([FromBody] AlertsDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAlertAsync(dto);
            return result ? Ok("Alert added successfully") : BadRequest("Failed to add alert");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAlertByAlertId([FromBody] GenericArgument request)
        {
            if (request == null || string.IsNullOrEmpty(request.argument))
                return BadRequest("AlertId is required.");

            var result = await _service.DeleteAlertByAlertIdAsync(request.argument);
            return result ? Ok("Alert deleted successfully.") : NotFound("Alert not found.");
        }
    }
}
