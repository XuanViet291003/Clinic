using System.ComponentModel;

namespace ClinicBE.Core.Enums
{
    public enum EConsultationStatus
    {
        [Description("Chờ duyệt")]
        PENDING,
        [Description("Đã duyệt")]
        APPROVED,
        [Description("Hoàn thành")]
        COMPLETED,
        [Description("Đã hủy")]
        CANCELLED
    }
}
