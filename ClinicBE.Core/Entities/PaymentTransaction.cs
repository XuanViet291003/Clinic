using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    public class PaymentTransaction
    {
        [Key]
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Invoice Invoice { get; set; }

        public string PaymentGateway { get; set; } = "DIGITAL_PAYMENT";
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public ClinicBE.Core.Enums.EPaymentTransactionStatus Status { get; set; } = ClinicBE.Core.Enums.EPaymentTransactionStatus.PENDING;
        public string? ErrorMessage { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? PaidOn { get; set; }
    }
}


