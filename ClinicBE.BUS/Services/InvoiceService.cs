using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Invoice;
using ClinicBE.Core.DTOs.Entities.InvoiceDetail;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class InvoiceService
    {
        private readonly InvoiceRepository _repoInvoice;
        private readonly InvoiceDetailRepository _repoInvoiceDetail;

        public InvoiceService
            (
                InvoiceRepository repoInvoice,
                InvoiceDetailRepository repoInvoiceDetail
            )
        {
            _repoInvoice = repoInvoice;
            _repoInvoiceDetail = repoInvoiceDetail;
        }

        public async Task<APIResponsePagination<InvoiceSearchResponseDTO>> SearchAsync(InvoiceSearchRequestDTO data)
        {
            var response = new APIResponsePagination<InvoiceSearchResponseDTO>();
            try
            {
                var query = _repoInvoice.GetAll(true, false);

                query = query.Where(x =>
                    (string.IsNullOrEmpty(data.Keyword)
                        || x.Description.Contains(data.Keyword)
                        || (x.Patient != null && x.Patient.FullName.Contains(data.Keyword)))
                );

                if (data.PatientId != null && data.PatientId != Guid.Empty)
                {
                    query = query.Where(x => x.PatientId == data.PatientId);
                }

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;

                var invoices = await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Include(x => x.InvoiceDetails)
                    .ThenInclude(d => d.ConsultationMeeting)
                    .ThenInclude(m => m.Consultation)
                    .ToListAsync();

                response.Data = new List<InvoiceSearchResponseDTO>();
                foreach (var invoice in invoices)
                {
                    var dto = new InvoiceSearchResponseDTO
                    {
                        Id = invoice.Id,
                        PatientId = invoice.PatientId,
                        TotalPrice = invoice.TotalPrice,
                        Description = invoice.Description,
                        CreatedOn = invoice.CreatedOn,
                        CreatedBy = invoice.CreatedBy,
                        PatientName = invoice.Patient == null ? "" : invoice.Patient.FullName,
                    };

                    // AllowPaying and AllowMarkAsPaid logic
                    var unpaidDetails = invoice.InvoiceDetails
                        .Where(detail =>
                            detail.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString()
                            && !detail.IsDeleted
                            && detail.ConsultationMeeting != null
                            && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                            && !detail.ConsultationMeeting.IsDeleted
                            && detail.ConsultationMeeting.Consultation != null
                            && !detail.ConsultationMeeting.Consultation.IsDeleted
                            && invoice != null && !invoice.IsDeleted
                        ).ToList();

                    var editableDetails = invoice.InvoiceDetails
                        .Where(detail =>
                            !detail.IsDeleted
                            && detail.ConsultationMeeting != null
                            && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                            && !detail.ConsultationMeeting.IsDeleted
                            && detail.ConsultationMeeting.Consultation != null
                            && !detail.ConsultationMeeting.Consultation.IsDeleted
                            && invoice != null && !invoice.IsDeleted
                        ).ToList();

                    dto.AllowPaying = unpaidDetails.Any();
                    dto.AllowMarkAsPaid = unpaidDetails.Any();
                    dto.AllowUpdate = editableDetails.Any();
                    dto.AllowDelete = editableDetails.Any();
                    // IsPaid logic: true if all relevant invoice details are paid
                    var relevantDetails = invoice.InvoiceDetails
                        .Where(detail =>
                            !detail.IsDeleted
                            && detail.ConsultationMeeting != null
                            && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                            && !detail.ConsultationMeeting.IsDeleted
                            && detail.ConsultationMeeting.Consultation != null
                            && !detail.ConsultationMeeting.Consultation.IsDeleted
                            && invoice != null && !invoice.IsDeleted
                        ).ToList();
                    dto.IsPaid = relevantDetails.All(detail => detail.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.PAID.ToString());
                    response.Data.Add(dto);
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

        public async Task<APIResponse<InvoiceGetByIdResponseDTO>> GetByIdAsync(InvoiceGetByIdRequestDTO data)
        {
            var response = new APIResponse<InvoiceGetByIdResponseDTO>();
            try
            {
                var invoice = await _repoInvoice.GetAll(true, false)
                    .Include(x => x.Patient)
                    .FirstOrDefaultAsync(x => x.Id == data.Id);

                if (invoice == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new InvoiceGetByIdResponseDTO();

                Utils.ObjectMapping(result, invoice);
                result.PatientName = invoice.Patient?.FullName ?? "";

                var invoiceDetails = await _repoInvoiceDetail.GetAll(true, false)
                    .Include(x => x.ConsultationMeeting).ThenInclude(m => m.Consultation)
                    .Where(x => x.InvoiceId == invoice.Id)
                    .ToListAsync();

                result.InvoiceDetails = invoiceDetails.Select(x => new InvoiceDetailGetByIdResponseDTO
                {
                    Id = x.Id,
                    InvoiceId = x.InvoiceId,
                    ConsultationMeetingId = x.ConsultationMeetingId,
                    Price = x.Price,
                    CreatedOn = x.CreatedOn,
                    CreatedBy = x.CreatedBy
                }).ToList();

                var unpaidDetails = invoiceDetails
                    .Where(detail =>
                        detail.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString()
                        && !detail.IsDeleted
                        && detail.ConsultationMeeting != null
                        && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                        && !detail.ConsultationMeeting.IsDeleted
                        && detail.ConsultationMeeting.Consultation != null
                        && !detail.ConsultationMeeting.Consultation.IsDeleted
                        && invoice != null && !invoice.IsDeleted
                    ).ToList();

                var editableDetails = invoiceDetails
                    .Where(detail =>
                        !detail.IsDeleted
                        && detail.ConsultationMeeting != null
                        && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                        && !detail.ConsultationMeeting.IsDeleted
                        && detail.ConsultationMeeting.Consultation != null
                        && !detail.ConsultationMeeting.Consultation.IsDeleted
                        && invoice != null && !invoice.IsDeleted
                    ).ToList();

                result.AllowPaying = unpaidDetails.Any();
                result.AllowMarkAsPaid = unpaidDetails.Any();
                result.AllowUpdate = editableDetails.Any();
                result.AllowDelete = editableDetails.Any();
                // IsPaid logic: true if all relevant invoice details are paid
                var relevantDetails = invoiceDetails
                    .Where(detail =>
                        !detail.IsDeleted
                        && detail.ConsultationMeeting != null
                        && detail.ConsultationMeeting.Status == ClinicBE.Core.Enums.EConsultationMeetingStatus.COMPLETED.ToString()
                        && !detail.ConsultationMeeting.IsDeleted
                        && detail.ConsultationMeeting.Consultation != null
                        && !detail.ConsultationMeeting.Consultation.IsDeleted
                        && invoice != null && !invoice.IsDeleted
                    ).ToList();
                result.IsPaid = relevantDetails.All(detail => detail.PaymentStatus == ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.PAID.ToString());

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

        public async Task<APIResponse<InvoiceCreateResponseDTO>> CreateAsync(InvoiceCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<InvoiceCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var invoice = new Invoice();

                invoice.PatientId = data.PatientId;
                invoice.TotalPrice = data.InvoiceDetails.Select(id => id.Price).Sum();
                invoice.Description = data.Description;

                await _repoInvoice.AddAsync(invoice, userId);
                await _repoInvoice.SaveChangesAsync();

                foreach (var invoiceDetail in data.InvoiceDetails)
                {
                    var detail = new InvoiceDetail();
                    detail.InvoiceId = invoice.Id;
                    detail.ConsultationMeetingId = invoiceDetail.ConsultationMeetingId;
                    detail.Price = invoiceDetail.Price;
                    detail.PaymentStatus = ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.UNPAID.ToString();
                    await _repoInvoiceDetail.AddAsync(detail, userId);
                }

                await _repoInvoiceDetail.SaveChangesAsync();

                response.Data = new InvoiceCreateResponseDTO()
                {
                    Id = invoice.Id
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

        public async Task<APIResponse> UpdateAsync(InvoiceUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var invoice = await _repoInvoice.GetByIdAsync(data.Id);

                if (invoice == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                invoice.TotalPrice = data.InvoiceDetails.Select(id => id.Price).Sum();
                invoice.Description = data.Description;

                _repoInvoice.Update(invoice);
                await _repoInvoice.SaveChangesAsync();

                var listInvoiceDetails = await _repoInvoiceDetail.GetByInvoiceId(data.Id).ToListAsync();

                foreach (var invoiceDetail in listInvoiceDetails)
                {
                    var updatedInvoiceDetail = data.InvoiceDetails.FirstOrDefault(id => id.Id == invoiceDetail.Id);
                    if (updatedInvoiceDetail != null)
                    {
                        invoiceDetail.ConsultationMeetingId = updatedInvoiceDetail.ConsultationMeetingId;
                        invoiceDetail.Price = updatedInvoiceDetail.Price;
                        _repoInvoiceDetail.Update(invoiceDetail);
                    }
                    else
                    {
                        _repoInvoiceDetail.Delete(invoiceDetail);
                    }
                }

                foreach (var invoiceDetail in data.InvoiceDetails.Where(id => id.Id == null))
                {
                    var newInvoiceDetail = new InvoiceDetail();
                    newInvoiceDetail.InvoiceId = invoice.Id;
                    newInvoiceDetail.ConsultationMeetingId = invoiceDetail.ConsultationMeetingId;
                    newInvoiceDetail.Price = invoiceDetail.Price;
                    await _repoInvoiceDetail.AddAsync(newInvoiceDetail, userId);
                }

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(InvoiceDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoInvoice.DeleteById(data.Id, userId);
                await _repoInvoice.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> MarkAsPaidAsync(Guid invoiceId, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var details = _repoInvoiceDetail.GetByInvoiceId(invoiceId, true, false).ToList();
                if (!details.Any())
                {
                    response.Message = "Không tìm thấy chi tiết nào cho hóa đơn này.";
                    return response;
                }
                foreach (var detail in details)
                {
                    detail.PaymentStatus = ClinicBE.Core.Enums.EInvoiceDetailPaymentStatus.PAID.ToString();
                    _repoInvoiceDetail.Update(detail);
                }
                await _repoInvoiceDetail.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = "Tất cả chi tiết trong hóa đơn đã được đánh dấu là đã thanh toán.";
            }
            catch
            {
                response.Message = "Đánh dấu đã thanh toán thất bại.";
            }
            return response;
        }
    }
}
