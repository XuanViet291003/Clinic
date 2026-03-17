
namespace ClinicBE.Core.DTOs.DigitalPayment
{
        public class DigitalPaymentCreatePaymentRequestDto
    {
        public Guid InvoiceId { get; set; }
        public string ReturnUrl { get; set; } = string.Empty;
        public string? OrderDescription { get; set; }
    }
}



