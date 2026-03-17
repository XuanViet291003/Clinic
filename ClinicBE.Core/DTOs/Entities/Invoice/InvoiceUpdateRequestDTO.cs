using ClinicBE.Core.DTOs.Entities.InvoiceDetail;

namespace ClinicBE.Core.DTOs.Entities.Invoice
{
    public class InvoiceUpdateRequestDTO
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public string Description { get; set; } = string.Empty;

        public List<InvoiceDetailCreateOrUpdateRequestDTO> InvoiceDetails { get; set; } = new List<InvoiceDetailCreateOrUpdateRequestDTO>();
    }
}
