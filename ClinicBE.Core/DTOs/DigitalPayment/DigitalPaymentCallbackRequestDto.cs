
namespace ClinicBE.Core.DTOs.DigitalPayment
{
    public class DigitalPaymentCallbackRequestDto
    {
        public string vnp_TxnRef { get; set; } = string.Empty;
        public string vnp_TransactionNo { get; set; } = string.Empty;
        public string vnp_ResponseCode { get; set; } = string.Empty;
        public string vnp_SecureHash { get; set; } = string.Empty;
        public string vnp_OrderInfo { get; set; } = string.Empty;
        public string vnp_PayDate { get; set; } = string.Empty;
        public string vnp_Amount { get; set; } = string.Empty;
        // Add other payment fields as needed
    }
}



