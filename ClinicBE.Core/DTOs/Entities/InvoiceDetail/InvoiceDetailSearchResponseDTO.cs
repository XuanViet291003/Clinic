namespace ClinicBE.Core.DTOs.Entities.InvoiceDetail
{
    public class InvoiceDetailSearchResponseDTO
    {
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }
        public Guid? ConsultationMeetingId { get; set; }

        public decimal Price { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentStatusName { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool AllowMarkAsPaid { get; set; }
        public bool AllowUpdate { get; set; }
        public bool AllowDelete { get; set; }
    }
}
