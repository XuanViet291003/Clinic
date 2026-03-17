
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.DigitalPayment;
using ClinicBE.DAL.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DigitalPaymentController : ControllerBase
    {
        private readonly DigitalPaymentService _digitalPaymentService;
        private readonly InvoiceRepository _repoInvoice;

        public DigitalPaymentController(DigitalPaymentService digitalPaymentService, InvoiceRepository repoInvoice)
        {
            _digitalPaymentService = digitalPaymentService;
            _repoInvoice = repoInvoice;
        }

        [HttpGet]
        public IActionResult CreateTestPayment(decimal amount, string orderId, string orderInfo)
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            var url = _digitalPaymentService.CreatePaymentUrl(amount, orderId, orderInfo, clientIp);
            return Ok(new { paymentUrl = url });
        }

        [HttpPost]
        public IActionResult CreatePaymentUrl([FromBody] DigitalPaymentCreatePaymentRequestDto data)
        {
            var invoice = _repoInvoice.GetById(data.InvoiceId);
            if (invoice == null)
                return NotFound("Không tìm thấy hóa đơn.");
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            var result = _digitalPaymentService.CreatePaymentUrlForInvoice(data, invoice.TotalPrice, clientIp);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> PaymentReturn([FromQuery] DigitalPaymentCallbackRequestDto data)
        {
            // Validate and process payment return
            var result = await _digitalPaymentService.HandleDigitalPaymentCallbackAsync(data);
            // Optionally, redirect to a result page or return JSON
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> PaymentIpn([FromForm] DigitalPaymentCallbackRequestDto data)
        {
            // Validate and process payment IPN
            var result = await _digitalPaymentService.HandleDigitalPaymentCallbackAsync(data);
            return Ok(result);
        }
    }
}
