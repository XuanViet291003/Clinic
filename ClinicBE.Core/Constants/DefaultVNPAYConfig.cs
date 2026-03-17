namespace ClinicBE.Core.Constants
{
    public static class DefaultDigitalPaymentConfig
    {
        public const string TmnCode = "VNPAY_TMNCODE_TEST";
        public const string HashSecret = "VNPAY_HASHSECRET_TEST"; 
        public const string PaymentUrl = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html"; 
        public const string ReturnUrl = "https://localhost:5001/api/digitalpayment/return"; 
        public const string Version = "2.1.0";
        public const string Command = "pay";
        public const string CurrCode = "VND";
    }
}
