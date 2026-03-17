using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.MedicalRecord;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class MedicalRecordController : APIControllerBase
    {
        private readonly MedicalRecordService _svMedicalRecord;

        public MedicalRecordController(MedicalRecordService svMedicalRecord)
        {
            _svMedicalRecord = svMedicalRecord;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] MedicalRecordSearchRequestDTO data)
        {
            var response = await _svMedicalRecord.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] MedicalRecordGetByIdRequestDTO data)
        {
            var response = await _svMedicalRecord.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicalRecordCreateRequestDTO data)
        {
            var response = await _svMedicalRecord.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] MedicalRecordUpdateRequestDTO data)
        {
            var response = await _svMedicalRecord.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] MedicalRecordDeleteRequestDTO data)
        {
            var response = await _svMedicalRecord.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
