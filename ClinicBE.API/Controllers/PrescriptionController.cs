using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Prescription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class PrescriptionController : APIControllerBase
    {
        private readonly PrescriptionService _svPrescription;


        public PrescriptionController(PrescriptionService svPrescription)
        {
            _svPrescription = svPrescription;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] PrescriptionSearchRequestDTO data)
        {
            var response = await _svPrescription.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] PrescriptionGetByIdRequestDTO data)
        {
            var response = await _svPrescription.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PrescriptionCreateRequestDTO data)
        {
            var response = await _svPrescription.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] PrescriptionUpdateRequestDTO data)
        {
            var response = await _svPrescription.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] PrescriptionDeleteRequestDTO data)
        {
            var response = await _svPrescription.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult PrintReport([FromQuery] Guid prescriptionId)
        {
            if (prescriptionId == Guid.Empty)
                return BadRequest("Invalid prescriptionId");

            var pdfBytes = _svPrescription.PrintReport(prescriptionId);
            if (pdfBytes == null)
                return NotFound();

            var fileName = $"Prescription_{prescriptionId}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
