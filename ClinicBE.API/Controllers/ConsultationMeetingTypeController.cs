using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.ConsultationMeetingType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class ConsultationMeetingTypeController : APIControllerBase
    {
        private readonly ConsultationMeetingTypeService _svConsultationMeetingType;

        public ConsultationMeetingTypeController(ConsultationMeetingTypeService svConsultationMeetingType)
        {
            _svConsultationMeetingType = svConsultationMeetingType;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ConsultationMeetingTypeSearchRequestDTO data)
        {
            var response = await _svConsultationMeetingType.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] ConsultationMeetingTypeGetByIdRequestDTO data)
        {
            var response = await _svConsultationMeetingType.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConsultationMeetingTypeCreateRequestDTO data)
        {
            var response = await _svConsultationMeetingType.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] ConsultationMeetingTypeUpdateRequestDTO data)
        {
            var response = await _svConsultationMeetingType.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] ConsultationMeetingTypeDeleteRequestDTO data)
        {
            var response = await _svConsultationMeetingType.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
