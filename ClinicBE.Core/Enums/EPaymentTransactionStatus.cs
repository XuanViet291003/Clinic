using System.ComponentModel;

namespace ClinicBE.Core.Enums
{
    public enum EPaymentTransactionStatus
    {
        [Description("Chờ xử lý")]
        PENDING,
        [Description("Thành công")]
        SUCCESS,
        [Description("Thất bại")]
        FAILED
    }
}

