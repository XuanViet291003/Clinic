using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.InvoiceDetail;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class InvoiceDetailService
    {
        private readonly InvoiceDetailRepository _repoInvoiceDetail;

        public InvoiceDetailService
            (
                InvoiceDetailRepository repoInvoiceDetail
            )
        {
            _repoInvoiceDetail = repoInvoiceDetail;
        }

        public async Task<APIResponsePagination<InvoiceDetailSearchResponseDTO>> SearchAsync(InvoiceDetailSearchRequestDTO data)
        {
            var response = new APIResponsePagination<InvoiceDetailSearchResponseDTO>();
            try
            {
                var query = _repoInvoiceDetail.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                var details = await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Include(x => x.Invoice)
                    .Include(x => x.ConsultationMeeting).ThenInclude(m => m.Consultation)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .ToListAsync();
                response.Data = new List<InvoiceDetailSearchResponseDTO>();
                foreach (var x in details)
                {
                    var dto = new InvoiceDetailSearchResponseDTO
                    {
                        Id = x.Id,
                        InvoiceId = x.InvoiceId,
                        ConsultationMeetingId = x.ConsultationMeetingId,
                        Price = x.Price,
                        PaymentStatus = x.PaymentStatus,
                        PaymentStatusName = string.Empty,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                    };
                    bool isUnpaid = x.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString();
                    var meeting = x.ConsultationMeeting;
                    var consultation = meeting?.Consultation;
                    var invoice = x.Invoice;
                    bool parentNotDeleted = (invoice != null && !invoice.IsDeleted) && (meeting == null || !meeting.IsDeleted) && (consultation == null || !consultation.IsDeleted);
                    dto.AllowMarkAsPaid = isUnpaid && parentNotDeleted;
                    dto.AllowUpdate = isUnpaid && parentNotDeleted;
                    dto.AllowDelete = isUnpaid && parentNotDeleted;
                    response.Data.Add(dto);
                }

                foreach (var item in response.Data)
                {
                    if (Enum.TryParse<ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus>(item.PaymentStatus, out var statusEnum))
                    {
                        item.PaymentStatusName = ClinicBE.Core.Shared.Utils.EnumGetDescription(statusEnum);
                    }
                }
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<InvoiceDetailGetByIdResponseDTO>> GetByIdAsync(InvoiceDetailGetByIdRequestDTO data)
        {
            var response = new APIResponse<InvoiceDetailGetByIdResponseDTO>();
            try
            {
                var invoiceDetail = await _repoInvoiceDetail.GetByIdAsync(data.Id);

                if (invoiceDetail == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new InvoiceDetailGetByIdResponseDTO();
                Utils.ObjectMapping(result, invoiceDetail);
                if (Enum.TryParse<ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus>(result.PaymentStatus, out var statusEnum))
                {
                    result.PaymentStatusName = ClinicBE.Core.Shared.Utils.EnumGetDescription(statusEnum);
                }
                var meeting = invoiceDetail.ConsultationMeeting;
                var consultation = meeting?.Consultation;
                var invoice = invoiceDetail.Invoice;
                bool isUnpaid = invoiceDetail.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString();
                bool parentNotDeleted = (invoice != null && !invoice.IsDeleted) && (meeting == null || !meeting.IsDeleted) && (consultation == null || !consultation.IsDeleted);
                result.AllowMarkAsPaid = isUnpaid && parentNotDeleted;
                result.AllowUpdate = isUnpaid && parentNotDeleted;
                result.AllowDelete = isUnpaid && parentNotDeleted;
                response.Data = result;
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<InvoiceDetailCreateResponseDTO>> CreateAsync(InvoiceDetailCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<InvoiceDetailCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var invoiceDetail = new InvoiceDetail();

                invoiceDetail.InvoiceId = data.InvoiceId;
                invoiceDetail.ConsultationMeetingId = data.ConsultationMeetingId;
                invoiceDetail.Price = data.Price;
                invoiceDetail.PaymentStatus = ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString();

                await _repoInvoiceDetail.AddAsync(invoiceDetail, userId);
                _repoInvoiceDetail.SaveChanges();

                response.Data = new InvoiceDetailCreateResponseDTO()
                {
                    Id = invoiceDetail.Id
                };
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.CreateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.CreateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse<InvoiceDetailUpdateResponseDTO>> UpdateAsync(InvoiceDetailUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<InvoiceDetailUpdateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var invoiceDetail = await _repoInvoiceDetail.GetByIdAsync(data.Id);

                if (invoiceDetail == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                invoiceDetail.InvoiceId = data.InvoiceId;
                invoiceDetail.ConsultationMeetingId = data.ConsultationMeetingId;
                invoiceDetail.Price = data.Price;

                _repoInvoiceDetail.Update(invoiceDetail);
                await _repoInvoiceDetail.SaveChangesAsync();

                response.Data = new InvoiceDetailUpdateResponseDTO()
                {
                    Id = data.Id,
                };
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(InvoiceDetailDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoInvoiceDetail.DeleteById(data.Id, userId);
                await _repoInvoiceDetail.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> MarkAsPaidAsync(Guid invoiceDetailId, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var detail = await _repoInvoiceDetail.GetByIdAsync(invoiceDetailId);
                if (detail == null)
                {
                    response.Message = "Không tìm thấy chi tiết hóa đơn.";
                    return response;
                }
                detail.PaymentStatus = ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.PAID.ToString();
                _repoInvoiceDetail.Update(detail);
                await _repoInvoiceDetail.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = "Chi tiết hóa đơn đã được đánh dấu là đã thanh toán.";
            }
            catch
            {
                response.Message = "Đánh dấu đã thanh toán thất bại.";
            }
            return response;
        }
    }
}
