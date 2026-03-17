using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Medicine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class MedicineController : APIControllerBase
    {
        private readonly MedicineService _svMedicine;

        public MedicineController(MedicineService svMedicine)
        {
            _svMedicine = svMedicine;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] MedicineSearchRequestDTO data)
        {
            var response = await _svMedicine.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] MedicineGetByIdRequestDTO data)
        {
            var response = await _svMedicine.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicineCreateRequestDTO data)
        {
            var response = await _svMedicine.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] MedicineUpdateRequestDTO data)
        {
            var response = await _svMedicine.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] MedicineDeleteRequestDTO data)
        {
            var response = await _svMedicine.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
