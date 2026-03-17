using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.MedicalRecordDetail;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MedicalRecordDetailController : APIControllerBase
    {
        private readonly MedicalRecordDetailService _svMedicalRecordDetail;

        public MedicalRecordDetailController(MedicalRecordDetailService svMedicalRecordDetail)
        {
            _svMedicalRecordDetail = svMedicalRecordDetail;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] MedicalRecordDetailSearchRequestDTO data)
        {
            var response = await _svMedicalRecordDetail.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] MedicalRecordDetailGetByIdRequestDTO data)
        {
            var response = await _svMedicalRecordDetail.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicalRecordDetailCreateRequestDTO data)
        {
            var response = await _svMedicalRecordDetail.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] MedicalRecordDetailUpdateRequestDTO data)
        {
            var response = await _svMedicalRecordDetail.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] MedicalRecordDetailDeleteRequestDTO data)
        {
            var response = await _svMedicalRecordDetail.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
