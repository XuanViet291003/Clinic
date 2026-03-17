using System.ComponentModel;

namespace ClinicBE.Core.Enums
{
    public enum EInvoiceDetailPaymentStatus
    {
        [Description("Chưa thanh toán")]
        UNPAID,
        [Description("Đã thanh toán")]
        PAID
    }
}
