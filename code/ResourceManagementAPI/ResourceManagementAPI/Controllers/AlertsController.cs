using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertController : ControllerBase
    {
        private readonly IAlertsService _service;
        private readonly IMapper _mapper;

        public AlertController(IAlertsService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAlerts()
        {
            var alerts = await _service.GetAllAlertsAsync();
            var dtoList = _mapper.Map<IEnumerable<AlertsDto>>(alerts);
            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAlertById(string id)
        {
            var alert = await _service.GetAlertByIdAsync(id);
            if (alert == null) return NotFound("Alert not found");

            var dto = _mapper.Map<AlertsDto>(alert);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddAlert([FromBody] AlertsDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var alert = _mapper.Map<Alert>(dto);
            var result = await _service.AddAlertAsync(alert);

            return result ? Ok("Alert added successfully") : BadRequest("Failed to add alert");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlert(string id)
        {
            var result = await _service.DeleteAlertAsync(id);
            return result ? Ok("Alert deleted successfully") : NotFound("Alert not found");
        }
    }
}
