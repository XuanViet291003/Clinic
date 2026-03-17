using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.InvoiceDetail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class InvoiceDetailController : APIControllerBase
    {
        private readonly InvoiceDetailService _svInvoiceDetail;

        public InvoiceDetailController(InvoiceDetailService svInvoiceDetail)
        {
            _svInvoiceDetail = svInvoiceDetail;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] InvoiceDetailSearchRequestDTO data)
        {
            var response = await _svInvoiceDetail.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] InvoiceDetailGetByIdRequestDTO data)
        {
            var response = await _svInvoiceDetail.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoiceDetailCreateRequestDTO data)
        {
            var response = await _svInvoiceDetail.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] InvoiceDetailUpdateRequestDTO data)
        {
            var response = await _svInvoiceDetail.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] InvoiceDetailDeleteRequestDTO data)
        {
            var response = await _svInvoiceDetail.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsPaid([FromBody] InvoiceDetailMarkAsPaidRequestDTO data)
        {
            var response = await _svInvoiceDetail.MarkAsPaidAsync(data.InvoiceDetailId, CurrentUserId);
            return Ok(response);
        }
    }
}
