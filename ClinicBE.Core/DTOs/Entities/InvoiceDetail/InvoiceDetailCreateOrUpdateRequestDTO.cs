namespace ClinicBE.Core.DTOs.Entities.InvoiceDetail
{
    public class InvoiceDetailCreateOrUpdateRequestDTO
    {
        public Guid? Id { get; set; }

        public Guid? InvoiceId { get; set; }
        public Guid? ConsultationMeetingId { get; set; }

        public decimal Price { get; set; }
    }
}
