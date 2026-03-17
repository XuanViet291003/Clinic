using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.ConsultationMeeting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class ConsultationMeetingController : APIControllerBase
    {
        private readonly ConsultationMeetingService _svConsultationMeeting;

        public ConsultationMeetingController(ConsultationMeetingService svConsultationMeeting)
        {
            _svConsultationMeeting = svConsultationMeeting;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ConsultationMeetingSearchRequestDTO data)
        {
            var response = await _svConsultationMeeting.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchNeedPaying([FromQuery] ConsultationMeetingSearchRequestDTO data)
        {
            var response = await _svConsultationMeeting.SearchNeedPayingAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] ConsultationMeetingGetByIdRequestDTO data)
        {
            var response = await _svConsultationMeeting.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConsultationMeetingCreateRequestDTO data)
        {
            var response = await _svConsultationMeeting.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] ConsultationMeetingUpdateRequestDTO data)
        {
            var response = await _svConsultationMeeting.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] ConsultationMeetingDeleteRequestDTO data)
        {
            var response = await _svConsultationMeeting.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Approve([FromBody] ConsultationMeetingApproveRequestDTO data)
        {
            var response = await _svConsultationMeeting.ApproveAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsProcessing([FromBody] ConsultationMeetingStartRequestDTO data)
        {
            var response = await _svConsultationMeeting.MarkAsProcessingAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsCompleted([FromBody] ConsultationMeetingStartRequestDTO data)
        {
            var response = await _svConsultationMeeting.MarkAsCompletedAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchToCreateInvoice([FromQuery] Guid? patientId)
        {
            var result = await _svConsultationMeeting.SearchToCreateInvoiceAsync(patientId);
            return Ok(result);
        }
    }
}
