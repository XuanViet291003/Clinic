using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Invoice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class InvoiceController : APIControllerBase
    {
        private readonly InvoiceService _svInvoice;

        public InvoiceController(InvoiceService svInvoice)
        {
            _svInvoice = svInvoice;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] InvoiceSearchRequestDTO data)
        {
            var response = await _svInvoice.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] InvoiceGetByIdRequestDTO data)
        {
            var response = await _svInvoice.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoiceCreateRequestDTO data)
        {
            var response = await _svInvoice.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] InvoiceUpdateRequestDTO data)
        {
            var response = await _svInvoice.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] InvoiceDeleteRequestDTO data)
        {
            var response = await _svInvoice.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsPaid([FromBody] InvoiceMarkAsPaidRequestDTO data)
        {
            var response = await _svInvoice.MarkAsPaidAsync(data.InvoiceId, CurrentUserId);
            return Ok(response);
        }
    }
}
