using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.MedicalRecordEntryType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class MedicalRecordEntryTypeController : APIControllerBase
    {
        private readonly MedicalRecordEntryTypeService _svMedicalRecordEntryType;

        public MedicalRecordEntryTypeController(MedicalRecordEntryTypeService svMedicalRecordEntryType)
        {
            _svMedicalRecordEntryType = svMedicalRecordEntryType;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] MedicalRecordEntryTypeSearchRequestDTO data)
        {
            var response = await _svMedicalRecordEntryType.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] MedicalRecordEntryTypeGetByIdRequestDTO data)
        {
            var response = await _svMedicalRecordEntryType.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicalRecordEntryTypeCreateRequestDTO data)
        {
            var response = await _svMedicalRecordEntryType.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] MedicalRecordEntryTypeUpdateRequestDTO data)
        {
            var response = await _svMedicalRecordEntryType.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] MedicalRecordEntryTypeDeleteRequestDTO data)
        {
            var response = await _svMedicalRecordEntryType.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
