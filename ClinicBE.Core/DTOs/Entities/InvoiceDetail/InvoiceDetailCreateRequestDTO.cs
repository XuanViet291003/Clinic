namespace ClinicBE.Core.DTOs.Entities.InvoiceDetail
{
    public class InvoiceDetailCreateRequestDTO
    {
        public Guid InvoiceId { get; set; }
        public Guid? ConsultationMeetingId { get; set; }

        public decimal Price { get; set; }
    }
}
