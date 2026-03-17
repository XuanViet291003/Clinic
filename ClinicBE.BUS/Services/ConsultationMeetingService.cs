using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.ConsultationMeeting;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Enums;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class ConsultationMeetingService
    {
        private readonly ConsultationMeetingRepository _repoConsultationMeeting;
        private readonly UserRepository _repoUser;
        private readonly ConsultationMeetingTypeRepository _repoConsultationMeetingType;
        public ConsultationMeetingService(
            ConsultationMeetingRepository repoConsultationMeeting,
            UserRepository repoUser,
            ConsultationMeetingTypeRepository repoConsultationMeetingType)
        {
            _repoConsultationMeeting = repoConsultationMeeting;
            _repoUser = repoUser;
            _repoConsultationMeetingType = repoConsultationMeetingType;
        }

        public async Task<APIResponsePagination<ConsultationMeetingSearchResponseDTO>> SearchAsync(ConsultationMeetingSearchRequestDTO data)
        {
            var response = new APIResponsePagination<ConsultationMeetingSearchResponseDTO>();
            try
            {
                var query = _repoConsultationMeeting.GetAll(true, false);

                if (!string.IsNullOrEmpty(data.Keyword))
                {
                    query = query.Where(x =>
                        x.Description.Contains(data.Keyword)
                        || (x.Doctor != null && x.Doctor.FullName.Contains(data.Keyword))
                        || (x.ConsultationMeetingType != null && x.ConsultationMeetingType.Name.Contains(data.Keyword))
                    );
                }

                if (data.DoctorId != null)
                {
                    query = query.Where(x => x.DoctorId == data.DoctorId);
                }

                if (data.PatientId != null)
                {
                    query = query.Where(x => x.Consultation != null && x.Consultation.PatientId == data.PatientId);
                }

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new ConsultationMeetingSearchResponseDTO()
                    {
                        Id = x.Id,
                        ConsultationMeetingTypeId = x.ConsultationMeetingTypeId,
                        ConsultationId = x.ConsultationId,
                        DoctorId = x.DoctorId,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        Description = x.Description,
                        Price = x.Price,
                        Status = x.Status,
                        DoctorName = x.Doctor == null ? "" : x.Doctor.FullName,
                        ConsultationMeetingTypeName = x.ConsultationMeetingType == null ? "" : x.ConsultationMeetingType.Name,
                        StatusName = string.Empty,
                    })
                    .ToListAsync();

                foreach (var item in response.Data)
                {
                    if (Enum.TryParse<EConsultationMeetingStatus>(item.Status, out var statusEnum))
                    {
                        item.StatusName = Utils.EnumGetDescription(statusEnum);
                        item.AllowMarkAsProcessing = statusEnum == EConsultationMeetingStatus.APPROVED;
                        item.AllowMarkAsCompleted = statusEnum == EConsultationMeetingStatus.IN_PROGRESS;
                        item.AllowUpdate = statusEnum == EConsultationMeetingStatus.PENDING;
                        item.AllowDelete = statusEnum == EConsultationMeetingStatus.PENDING;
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

        public async Task<APIResponsePagination<ConsultationMeetingSearchResponseDTO>> SearchNeedPayingAsync(ConsultationMeetingSearchRequestDTO data)
        {
            var response = new APIResponsePagination<ConsultationMeetingSearchResponseDTO>();
            try
            {
                var query = _repoConsultationMeeting.GetAll(true, false);

                query = query
                    .Where(
                        x =>
                            x.Status == EConsultationMeetingStatus.COMPLETED.ToString()
                            && !x.InvoiceDetails.Any(d => !d.IsDeleted && d.Invoice != null && !d.Invoice.IsDeleted)
                    );

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Description.Contains(data.Keyword)
                    || (x.Doctor != null && x.Doctor.FullName.Contains(data.Keyword))
                    || (x.ConsultationMeetingType != null && x.ConsultationMeetingType.Name.Contains(data.Keyword))
                );

                if (data.DoctorId != null)
                {
                    query = query.Where(x => x.DoctorId == data.DoctorId);
                }

                if (data.PatientId != null)
                {
                    query = query.Where(x => x.Consultation != null && x.Consultation.PatientId == data.PatientId);
                }

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new ConsultationMeetingSearchResponseDTO()
                    {
                        Id = x.Id,
                        ConsultationId = x.ConsultationId,
                        DoctorId = x.DoctorId,
                        ConsultationMeetingTypeId = x.ConsultationMeetingTypeId,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        Description = x.Description,
                        Price = x.Price,
                        Status = x.Status,
                        DoctorName = x.Doctor == null ? "" : x.Doctor.FullName,
                        ConsultationMeetingTypeName = x.ConsultationMeetingType == null ? "" : x.ConsultationMeetingType.Name,
                        StatusName = string.Empty,
                    })
                    .ToListAsync();

                foreach (var item in response.Data)
                {
                    if (Enum.TryParse<EConsultationMeetingStatus>(item.Status, out var statusEnum))
                    {
                        item.StatusName = Utils.EnumGetDescription(statusEnum);
                        item.AllowMarkAsProcessing = statusEnum == EConsultationMeetingStatus.APPROVED;
                        item.AllowMarkAsCompleted = statusEnum == EConsultationMeetingStatus.IN_PROGRESS;
                        item.AllowUpdate = statusEnum == EConsultationMeetingStatus.PENDING;
                        item.AllowDelete = statusEnum == EConsultationMeetingStatus.PENDING;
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

        public async Task<APIResponse<ConsultationMeetingGetByIdResponseDTO>> GetByIdAsync(ConsultationMeetingGetByIdRequestDTO data)
        {
            var response = new APIResponse<ConsultationMeetingGetByIdResponseDTO>();
            try
            {
                var consultationMeeting = await _repoConsultationMeeting.GetAll(true, false)
                    .Include(x => x.Doctor)
                    .Include(x => x.Consultation)
                        .ThenInclude(c => c.Patient)
                    .Include(x => x.ConsultationMeetingType)
                    .FirstOrDefaultAsync(x => x.Id == data.Id);

                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new ConsultationMeetingGetByIdResponseDTO();

                Utils.ObjectMapping(result, consultationMeeting);
                result.DoctorName = consultationMeeting.Doctor?.FullName ?? "";
                result.PatientName = consultationMeeting.Consultation?.Patient?.FullName ?? "";
                result.ConsultationMeetingTypeName = consultationMeeting.ConsultationMeetingType?.Name ?? "";

                if (Enum.TryParse<EConsultationMeetingStatus>(result.Status, out var statusEnum))
                {
                    result.StatusName = Utils.EnumGetDescription(statusEnum);
                    result.AllowMarkAsProcessing = statusEnum == EConsultationMeetingStatus.APPROVED;
                    result.AllowMarkAsCompleted = statusEnum == EConsultationMeetingStatus.IN_PROGRESS;
                    result.AllowUpdate = statusEnum == EConsultationMeetingStatus.PENDING;
                    result.AllowDelete = statusEnum == EConsultationMeetingStatus.PENDING;
                }
                // PaymentStatusName logic removed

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

        public async Task<APIResponse<ConsultationMeetingCreateResponseDTO>> CreateAsync(ConsultationMeetingCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<ConsultationMeetingCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultationMeeting = new ConsultationMeeting();

                consultationMeeting.ConsultationMeetingTypeId = data.ConsultationMeetingTypeId;
                consultationMeeting.ConsultationId = data.ConsultationId;
                consultationMeeting.DoctorId = data.DoctorId;
                consultationMeeting.FromDate = data.FromDate;
                consultationMeeting.ToDate = data.ToDate;
                consultationMeeting.Description = data.Description;
                consultationMeeting.Price = data.Price;
                consultationMeeting.Status = EConsultationMeetingStatus.PENDING.ToString();

                await _repoConsultationMeeting.AddAsync(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();

                response.Data = new ConsultationMeetingCreateResponseDTO()
                {
                    Id = consultationMeeting.Id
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

        public async Task<APIResponse> UpdateAsync(ConsultationMeetingUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultationMeeting = await _repoConsultationMeeting.GetByIdAsync(data.Id);

                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                consultationMeeting.ConsultationMeetingTypeId = data.ConsultationMeetingTypeId;
                consultationMeeting.ConsultationId = data.ConsultationId;
                consultationMeeting.DoctorId = data.DoctorId;
                consultationMeeting.FromDate = data.FromDate;
                consultationMeeting.ToDate = data.ToDate;
                consultationMeeting.Description = data.Description;
                consultationMeeting.Price = data.Price;

                _repoConsultationMeeting.Update(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(ConsultationMeetingDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultationMeeting = await _repoConsultationMeeting.GetByIdAsync(data.Id);

                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                _repoConsultationMeeting.Delete(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> ApproveAsync(ConsultationMeetingApproveRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultationMeeting = await _repoConsultationMeeting.GetByIdAsync(data.Id);
                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                if (
                    consultationMeeting.Status == EConsultationMeetingStatus.CANCELLED.ToString()
                    || consultationMeeting.Status == EConsultationMeetingStatus.APPROVED.ToString()
                    || consultationMeeting.Status == EConsultationMeetingStatus.COMPLETED.ToString()
                )
                {
                    var statusName = Utils.GetEnumByName<EConsultationMeetingStatus>(consultationMeeting.Status)?.EnumGetDescription() ?? string.Empty;
                    response.Message = $"Không thể duyệt bản ghi có trạng thái {statusName}";
                    return response;
                }

                consultationMeeting.Status = data.IsApproved ? EConsultationMeetingStatus.APPROVED.ToString() : EConsultationMeetingStatus.CANCELLED.ToString();
                _repoConsultationMeeting.Update(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.ApproveSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ApproveFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> MarkAsProcessingAsync(ConsultationMeetingStartRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var consultationMeeting = await _repoConsultationMeeting.GetByIdAsync(data.Id);
                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                if (consultationMeeting.Status != EConsultationMeetingStatus.APPROVED.ToString())
                {
                    var statusName = Utils.GetEnumByName<EConsultationMeetingStatus>(consultationMeeting.Status)?.EnumGetDescription() ?? string.Empty;
                    response.Message = $"Chỉ có thể chuyển trạng thái từ 'Chờ khám' sang 'Đang khám'. Trạng thái hiện tại: {statusName}";
                    return response;
                }
                consultationMeeting.Status = EConsultationMeetingStatus.IN_PROGRESS.ToString();
                _repoConsultationMeeting.Update(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = "Chuyển trạng thái thành 'Đang khám' thành công.";
            }
            catch
            {
                response.Message = "Chuyển trạng thái thành 'Đang khám' thất bại.";
            }
            return response;
        }

        public async Task<APIResponse> MarkAsCompletedAsync(ConsultationMeetingStartRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var consultationMeeting = await _repoConsultationMeeting.GetByIdAsync(data.Id);
                if (consultationMeeting == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                if (consultationMeeting.Status != EConsultationMeetingStatus.IN_PROGRESS.ToString())
                {
                    var statusName = Utils.GetEnumByName<EConsultationMeetingStatus>(consultationMeeting.Status)?.EnumGetDescription() ?? string.Empty;
                    response.Message = $"Chỉ có thể chuyển trạng thái từ 'Đang khám' sang 'Đã khám'. Trạng thái hiện tại: {statusName}";
                    return response;
                }
                consultationMeeting.Status = EConsultationMeetingStatus.COMPLETED.ToString();
                _repoConsultationMeeting.Update(consultationMeeting);
                await _repoConsultationMeeting.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = "Chuyển trạng thái thành 'Đã khám' thành công.";
            }
            catch
            {
                response.Message = "Chuyển trạng thái thành 'Đã khám' thất bại.";
            }
            return response;
        }

        public async Task<APIResponse<List<ConsultationMeetingSearchResponseDTO>>> SearchToCreateInvoiceAsync(Guid? patientId)
        {
            var response = new APIResponse<List<ConsultationMeetingSearchResponseDTO>>();
            try
            {
                var query = _repoConsultationMeeting.GetAll(true, false)
                    .Where(x => x.Status == EConsultationMeetingStatus.COMPLETED.ToString() && !x.IsDeleted);

                if (patientId != null && patientId != Guid.Empty)
                {
                    query = query.Where(x => x.Consultation != null && x.Consultation.PatientId == patientId);
                }

                query = query.Where(x => !x.InvoiceDetails.Any(d => !d.IsDeleted && d.Invoice != null && !d.Invoice.IsDeleted));

                var result = await query.Select(x => new ConsultationMeetingSearchResponseDTO
                {
                    Id = x.Id,
                    ConsultationId = x.ConsultationId,
                    DoctorId = x.DoctorId,
                    ConsultationMeetingTypeId = x.ConsultationMeetingTypeId,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    Description = x.Description,
                    Price = x.Price,
                    Status = x.Status,
                    DoctorName = x.Doctor != null ? x.Doctor.FullName : string.Empty,
                    ConsultationMeetingTypeName = x.ConsultationMeetingType != null ? x.ConsultationMeetingType.Name : string.Empty,
                    StatusName = string.Empty,
                }).ToListAsync();

                foreach (var item in result)
                {
                    if (Enum.TryParse<EConsultationMeetingStatus>(item.Status, out var statusEnum))
                    {
                        item.StatusName = Utils.EnumGetDescription(statusEnum);
                    }
                }

                response.Data = result;
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
            }
            return response;
        }
    }
}
