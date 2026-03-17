using ClinicBE.Core.DTOs.Entities.InvoiceDetail;

namespace ClinicBE.Core.DTOs.Entities.Invoice
{
    public class InvoiceGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public decimal TotalPrice { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public List<InvoiceDetailGetByIdResponseDTO> InvoiceDetails { get; set; } = new List<InvoiceDetailGetByIdResponseDTO>();
        public bool AllowPaying { get; set; }
        public bool AllowMarkAsPaid { get; set; }
        public bool AllowUpdate { get; set; }
        public bool AllowDelete { get; set; }
        public bool IsPaid { get; set; }
    }
}
