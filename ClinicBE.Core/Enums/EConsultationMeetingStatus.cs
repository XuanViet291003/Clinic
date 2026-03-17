using System.ComponentModel;

namespace ClinicBE.Core.Enums
{
    public enum EConsultationMeetingStatus
    {
        [Description("Chờ duyệt")]
        PENDING,
        [Description("Chờ khám")] // Đã duyệt/Chờ khám
        APPROVED,
        [Description("Đang khám")]
        IN_PROGRESS,
        [Description("Đã khám")]
        COMPLETED,
        [Description("Đã hủy")]
        CANCELLED
    }
}
