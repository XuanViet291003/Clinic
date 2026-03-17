using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Consultation;
using ClinicBE.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class ConsultationController : APIControllerBase
    {
        private readonly ConsultationService _svConsultation;

        public ConsultationController(ConsultationService svConsultation)
        {
            _svConsultation = svConsultation;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ConsultationSearchRequestDTO data)
        {
            var response = await _svConsultation.SearchAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchByDoctor([FromQuery] ConsultationSearchRequestDTO data)
        {
            var response = await _svConsultation.SearchAsync(data, CurrentUserId, ERoleCode.Doctor.ToString());
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchByPatient([FromQuery] ConsultationSearchRequestDTO data)
        {
            var response = await _svConsultation.SearchAsync(data, CurrentUserId, ERoleCode.Patient.ToString());
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] ConsultationGetByIdRequestDTO data)
        {
            var response = await _svConsultation.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConsultationCreateRequestDTO data)
        {
            var response = await _svConsultation.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateByPatient([FromBody] ConsultationCreateByPatientRequestDTO data)
        {
            var response = await _svConsultation.CreateByPatientAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] ConsultationUpdateRequestDTO data)
        {
            var response = await _svConsultation.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] ConsultationDeleteRequestDTO data)
        {
            var response = await _svConsultation.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Approve([FromBody] ConsultationApproveRequestDTO data)
        {
            var response = await _svConsultation.ApproveAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsComplete([FromBody] ConsultationMarkAsCompleteRequestDTO data)
        {
            var response = await _svConsultation.MarkAsCompleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
