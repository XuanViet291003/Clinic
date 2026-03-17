namespace ClinicBE.Core.DTOs.Entities.InvoiceDetail
{
    public class InvoiceDetailGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }
        public Guid? ConsultationMeetingId { get; set; }

        public decimal Price { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentStatusName { get; set; } = string.Empty;

        public bool AllowMarkAsPaid { get; set; }
        public bool AllowUpdate { get; set; }
        public bool AllowDelete { get; set; }

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
