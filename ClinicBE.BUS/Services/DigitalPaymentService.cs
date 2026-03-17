using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.DigitalPayment;
using ClinicBE.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ClinicBE.BUS.Services
{
    public class DigitalPaymentService
    {
        private readonly PaymentTransactionRepository _repoPaymentTransaction;
        private readonly InvoiceDetailRepository _repoInvoiceDetail;
        public DigitalPaymentService(PaymentTransactionRepository repoPaymentTransaction, InvoiceDetailRepository repoInvoiceDetail)
        {
            _repoPaymentTransaction = repoPaymentTransaction;
            _repoInvoiceDetail = repoInvoiceDetail;
        }

        public string CreatePaymentUrl(decimal amount, string orderId, string orderInfo, string clientIp)
        {
            var paymentParams = new SortedDictionary<string, string>
            {
                { "vnp_Version", DefaultDigitalPaymentConfig.Version },
                { "vnp_Command", DefaultDigitalPaymentConfig.Command },
                { "vnp_TmnCode", DefaultDigitalPaymentConfig.TmnCode },
                { "vnp_Amount", ((long)(amount * 100)).ToString() },
                { "vnp_CurrCode", DefaultDigitalPaymentConfig.CurrCode },
                { "vnp_TxnRef", orderId },
                { "vnp_OrderInfo", orderInfo },
                { "vnp_OrderType", "other" },
                { "vnp_Locale", "vn" },
                { "vnp_ReturnUrl", DefaultDigitalPaymentConfig.ReturnUrl },
                { "vnp_IpAddr", clientIp },
                { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") }
            };

            var query = new StringBuilder();
            var hashData = new StringBuilder();
            foreach (var kv in paymentParams)
            {
                if (query.Length > 0)
                {
                    query.Append("&");
                    hashData.Append("&");
                }
                query.Append(kv.Key + "=" + HttpUtility.UrlEncode(kv.Value));
                hashData.Append(kv.Key + "=" + kv.Value);
            }

            string secureHash = HmacSha512(DefaultDigitalPaymentConfig.HashSecret, hashData.ToString());
            query.Append("&vnp_SecureHash=" + secureHash);

            return DefaultDigitalPaymentConfig.PaymentUrl + "?" + query;
        }


        private string HmacSha512(string key, string input)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(input);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLower();
            }
        }

        public DigitalPaymentCreatePaymentResponseDto CreatePaymentUrlForInvoice(DigitalPaymentCreatePaymentRequestDto request, decimal amount, string clientIp)
        {
            var transactionId = Guid.NewGuid().ToString();
            var url = CreatePaymentUrl(amount, request.InvoiceId.ToString(), request.OrderDescription ?? $"Thanh toán hóa đơn {request.InvoiceId}", clientIp);
            // Save transaction to DB (pending)
            var transaction = new ClinicBE.Core.Entities.PaymentTransaction
            {
                Id = Guid.NewGuid(),
                InvoiceId = request.InvoiceId,
                PaymentGateway = "DIGITAL_PAYMENT",
                TransactionId = transactionId,
                Amount = amount,
                Status = ClinicBE.Core.Enums.EPaymentTransactionStatus.PENDING,
                CreatedOn = DateTime.UtcNow
            };
            _repoPaymentTransaction.AddAsync(transaction);
            _repoPaymentTransaction.SaveChanges();
            return new DigitalPaymentCreatePaymentResponseDto
            {
                PaymentUrl = url,
                TransactionId = transactionId
            };
        }

        public async Task<object> HandleDigitalPaymentCallbackAsync(DigitalPaymentCallbackRequestDto data)
        {
            var transaction = _repoPaymentTransaction.GetAll().FirstOrDefault(x => x.TransactionId == data.vnp_TxnRef);
            if (transaction == null)
                return new { success = false, message = "Không tìm thấy giao dịch." };

            if (transaction.Status == ClinicBE.Core.Enums.EPaymentTransactionStatus.SUCCESS)
                return new { success = true, message = "Giao dịch đã được xử lý." };

            if (data.vnp_ResponseCode == "00")
            {
                transaction.Status = ClinicBE.Core.Enums.EPaymentTransactionStatus.SUCCESS;
                transaction.PaidOn = DateTime.UtcNow;
                _repoPaymentTransaction.Update(transaction);
                _repoPaymentTransaction.SaveChanges();
                // Mark invoice and details as paid
                await MarkAsPaidByDigitalPaymentAsync(transaction.InvoiceId, transaction.TransactionId);
                return new { success = true, message = "Thanh toán thành công." };
            }
            else
            {
                transaction.Status = ClinicBE.Core.Enums.EPaymentTransactionStatus.FAILED;
                transaction.ErrorMessage = $"Payment Response: {data.vnp_ResponseCode}";
                _repoPaymentTransaction.Update(transaction);
                _repoPaymentTransaction.SaveChanges();
                return new { success = false, message = "Thanh toán thất bại." };
            }
        }

        public async Task MarkAsPaidByDigitalPaymentAsync(Guid invoiceId, string transactionId)
        {
            var details = _repoInvoiceDetail.GetByInvoiceId(invoiceId, true, false).ToList();
            foreach (var detail in details)
            {
                detail.PaymentStatus = ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.PAID.ToString();
                _repoInvoiceDetail.Update(detail);
            }
            await _repoInvoiceDetail.SaveChangesAsync();
        }
    }
}
