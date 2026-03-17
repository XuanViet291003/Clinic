using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Consultation;
using ClinicBE.Core.DTOs.Entities.ConsultationMeeting;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Enums;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class ConsultationService
    {
        private readonly ConsultationRepository _repoConsultation;
        private readonly ConsultationMeetingRepository _repoConsultationMeeting;
        private readonly ConsultationMeetingTypeRepository _repoConsultationMeetingType;
        public ConsultationService
            (
                ConsultationRepository repoConsultation,
                ConsultationMeetingRepository repoConsultationMeeting,
                ConsultationMeetingTypeRepository repoConsultationMeetingType
            )
        {
            _repoConsultation = repoConsultation;
            _repoConsultationMeeting = repoConsultationMeeting;
            _repoConsultationMeetingType = repoConsultationMeetingType;
        }

        public async Task<APIResponsePagination<ConsultationSearchResponseDTO>> SearchAsync(ConsultationSearchRequestDTO data, Guid? userId, string roleCode = "")
        {
            var response = new APIResponsePagination<ConsultationSearchResponseDTO>();
            try
            {
                if (userId == null && (roleCode == ERoleCode.Doctor.ToString() || roleCode == ERoleCode.Patient.ToString()))
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var query = _repoConsultation.GetAll(true, false);

                query = query.Where(x =>
                    (data.DoctorId == null || x.DoctorId == data.DoctorId)
                    && (data.PatientId == null || x.PatientId == data.PatientId)
                    && (data.CreatedBy == null || x.CreatedBy == data.CreatedBy)
                );

                if (roleCode == ERoleCode.Doctor.ToString())
                {
                    query = query.Where(x => x.DoctorId == userId || x.CreatedBy == userId);
                }

                if (roleCode == ERoleCode.Patient.ToString())
                {
                    query = query.Where(x => x.PatientId == userId || x.CreatedBy == userId);
                }

                if (!string.IsNullOrEmpty(data.Keyword))
                {
                    query = query.Where(x =>
                        x.Title.Contains(data.Keyword)
                        || x.Description.Contains(data.Keyword)
                        || (x.Doctor != null && x.Doctor.FullName.Contains(data.Keyword))
                        || (x.Patient != null && x.Patient.FullName.Contains(data.Keyword))
                    );
                }

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new ConsultationSearchResponseDTO()
                    {
                        Id = x.Id,
                        PatientId = x.PatientId,
                        DoctorId = x.DoctorId,
                        Title = x.Title,
                        Description = x.Description,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                        Status = x.Status,
                        PatientName = x.Patient == null ? "" : x.Patient.FullName,
                        DoctorName = x.Doctor == null ? "" : x.Doctor.FullName,
                        StatusName = string.Empty,
                        AllowUpdate = x.Status == EConsultationStatus.PENDING.ToString(),
                        AllowApprove = x.Status == EConsultationStatus.PENDING.ToString(),
                        AllowMarkAsComplete = x.Status == EConsultationStatus.APPROVED.ToString(),
                    })
                    .ToListAsync();

                foreach (var item in response.Data)
                {
                    if (!string.IsNullOrEmpty(item.Status) && Enum.TryParse<EConsultationStatus>(item.Status, out var statusEnum))
                    {
                        item.StatusName = Utils.EnumGetDescription(statusEnum);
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

        public async Task<APIResponse<ConsultationGetByIdResponseDTO>> GetByIdAsync(ConsultationGetByIdRequestDTO data)
        {
            var response = new APIResponse<ConsultationGetByIdResponseDTO>();
            try
            {
                var consultation = await _repoConsultation.GetByIdAsync(data.Id);

                if (consultation == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }


                var result = new ConsultationGetByIdResponseDTO();
                Utils.ObjectMapping(result, consultation);
                result.DoctorName = consultation.Doctor?.FullName ?? string.Empty;
                result.PatientName = consultation.Patient?.FullName ?? string.Empty;
                result.Status = consultation.Status;
                result.ConsultationMeetings =
                    await _repoConsultationMeeting
                    .GetByConsultationId(result.Id, true, false)
                    .Select(cm => new ConsultationMeetingGetByIdResponseDTO
                    {
                        Id = cm.Id,
                        ConsultationId = cm.ConsultationId,
                        DoctorId = cm.DoctorId,
                        FromDate = cm.FromDate,
                        ToDate = cm.ToDate,
                        Description = cm.Description,
                        Status = cm.Status,
                        PatientName = result.PatientName,
                        DoctorName = cm.Doctor == null ? "" : cm.Doctor.FullName,
                        StatusName = string.Empty,
                        AllowUpdate = cm.Status == EConsultationMeetingStatus.PENDING.ToString(),
                        AllowMarkAsProcessing = cm.Status == EConsultationMeetingStatus.APPROVED.ToString(),
                        AllowMarkAsCompleted = cm.Status == EConsultationMeetingStatus.IN_PROGRESS.ToString(),
                        AllowDelete = cm.Status == EConsultationMeetingStatus.PENDING.ToString(),
                    }).ToListAsync();

                result.StatusName = !string.IsNullOrEmpty(result.Status) && Enum.TryParse<EConsultationStatus>(result.Status, out var statusEnum)
                    ? Utils.EnumGetDescription(statusEnum)
                    : string.Empty;
                foreach (var item in result.ConsultationMeetings)
                {
                    if (!string.IsNullOrEmpty(item.Status) && Enum.TryParse<EConsultationMeetingStatus>(item.Status, out var meetingStatusEnum))
                    {
                        item.StatusName = Utils.EnumGetDescription(meetingStatusEnum);
                    }
                }
                result.AllowUpdate = result.Status == EConsultationStatus.PENDING.ToString();
                result.AllowApprove = result.Status == EConsultationStatus.PENDING.ToString();
                result.AllowMarkAsComplete = result.Status == EConsultationStatus.APPROVED.ToString();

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

        public async Task<APIResponse<ConsultationCreateResponseDTO>> CreateAsync(ConsultationCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<ConsultationCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultation = new Consultation();

                consultation.PatientId = data.PatientId;
                consultation.DoctorId = data.DoctorId;

                consultation.Title = data.Title;
                consultation.Description = data.Description;

                consultation.Status = EConsultationStatus.PENDING.ToString();

                await _repoConsultation.AddAsync(consultation, userId);
                _repoConsultation.SaveChanges();

                foreach (var cMeeting in data.ConsultationMeetings)
                {
                    var meeting = new ConsultationMeeting()
                    {
                        ConsultationId = consultation.Id,
                        DoctorId = cMeeting.DoctorId,
                        FromDate = cMeeting.FromDate,
                        ToDate = cMeeting.ToDate,
                        Description = cMeeting.Description,
                        Status = EConsultationMeetingStatus.PENDING.ToString(),
                    };
                    await _repoConsultationMeeting.AddAsync(meeting, userId);
                }
                _repoConsultationMeeting.SaveChanges();

                response.Data = new ConsultationCreateResponseDTO()
                {
                    Id = consultation.Id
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

        public async Task<APIResponse<ConsultationCreateResponseDTO>> CreateByPatientAsync(ConsultationCreateByPatientRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<ConsultationCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultation = new Consultation();

                consultation.PatientId = userId ?? Guid.Empty;

                consultation.Title = data.Title;
                consultation.Description = data.Description;

                consultation.Status = EConsultationStatus.PENDING.ToString();

                await _repoConsultation.AddAsync(consultation, userId);
                _repoConsultation.SaveChanges();

                ConsultationMeetingType? cMeetingType = null;
                if (data.ConsultationMeetingTypeId != null)
                {
                    cMeetingType = await _repoConsultationMeetingType.GetByIdAsync(data.ConsultationMeetingTypeId.Value);
                    if (cMeetingType == null)
                    {
                        response.Message = "Loại lịch khám không tồn tại. Xin vui lòng kiểm tra dữ liệu và thử lại sau";
                        return response;
                    }
                }

                var meeting = new ConsultationMeeting()
                {
                    ConsultationId = consultation.Id,
                    ConsultationMeetingTypeId = data.ConsultationMeetingTypeId,
                    FromDate = data.FromDate,
                    ToDate = (cMeetingType != null && data.FromDate != null) ? data.FromDate.Value.AddMinutes(cMeetingType.DurationInMinutes) : null,
                    Description = data.Description,
                    Price = cMeetingType?.Price ?? 0,
                    Status = EConsultationMeetingStatus.PENDING.ToString(),
                };
                await _repoConsultationMeeting.AddAsync(meeting, userId);

                _repoConsultationMeeting.SaveChanges();

                response.Data = new ConsultationCreateResponseDTO()
                {
                    Id = consultation.Id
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

        public async Task<APIResponse> UpdateAsync(ConsultationUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultation = await _repoConsultation.GetByIdAsync(data.Id);

                if (consultation == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                consultation.DoctorId = data.DoctorId;

                consultation.Title = data.Title;
                consultation.Description = data.Description;

                _repoConsultation.Update(consultation);
                await _repoConsultation.SaveChangesAsync();

                var listCMeeting = await _repoConsultationMeeting.GetByConsultationId(data.Id).ToListAsync();

                foreach (var cMeeting in listCMeeting)
                {
                    var updatedCMeeting = data.ConsultationMeetings.FirstOrDefault(cm => cm.Id == cMeeting.Id);
                    if (updatedCMeeting != null && cMeeting.Status != EConsultationMeetingStatus.COMPLETED.ToString())
                    {
                        cMeeting.ConsultationMeetingTypeId = updatedCMeeting.ConsultationMeetingTypeId;
                        cMeeting.DoctorId = updatedCMeeting.DoctorId;
                        cMeeting.FromDate = updatedCMeeting.FromDate;
                        cMeeting.ToDate = updatedCMeeting.ToDate;
                        cMeeting.Description = updatedCMeeting.Description;
                        cMeeting.Price = updatedCMeeting.Price;
                        _repoConsultationMeeting.Update(cMeeting);
                    }
                    else
                    {
                        _repoConsultationMeeting.Delete(cMeeting, userId);
                    }
                }

                foreach (var cMeeting in data.ConsultationMeetings.Where(cm => cm.Id == null))
                {
                    var meeting = new ConsultationMeeting()
                    {
                        ConsultationId = consultation.Id,
                        ConsultationMeetingTypeId = cMeeting.ConsultationMeetingTypeId,
                        DoctorId = cMeeting.DoctorId,
                        FromDate = cMeeting.FromDate,
                        ToDate = cMeeting.ToDate,
                        Description = cMeeting.Description,
                        Price = cMeeting.Price,
                        Status = EConsultationMeetingStatus.PENDING.ToString(),
                    };
                    await _repoConsultationMeeting.AddAsync(meeting, userId);
                }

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

        public async Task<APIResponse> DeleteAsync(ConsultationDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoConsultation.DeleteById(data.Id, userId);
                await _repoConsultation.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> ApproveAsync(ConsultationApproveRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultation = await _repoConsultation.GetByIdAsync(data.Id);

                if (consultation == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                if (
                    consultation.Status == EConsultationStatus.CANCELLED.ToString()
                    || consultation.Status == EConsultationStatus.APPROVED.ToString()
                    || consultation.Status == EConsultationStatus.COMPLETED.ToString()
                    || consultation.Status == EConsultationStatus.CANCELLED.ToString()
                )
                {
                    var statusName = Utils.GetEnumByName<EConsultationStatus>(consultation.Status)?.EnumGetDescription()
                    ?? string.Empty;
                    response.Message = string.Format("Không thể duyệt bản ghi có trạng thái {0}", statusName);
                    return response;
                }

                consultation.Status = data.IsApproved ? EConsultationStatus.APPROVED.ToString() : EConsultationStatus.CANCELLED.ToString();
                _repoConsultation.Update(consultation);
                await _repoConsultation.SaveChangesAsync();

                var listCMeeting = await _repoConsultationMeeting.GetByConsultationId(data.Id).ToListAsync();
                foreach (var cMeeting in listCMeeting)
                {
                    cMeeting.Status = data.IsApproved ? EConsultationMeetingStatus.APPROVED.ToString() : EConsultationMeetingStatus.CANCELLED.ToString();
                    _repoConsultationMeeting.Update(cMeeting);
                }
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

        public async Task<APIResponse<object>> MarkAsCompleteAsync(ConsultationMarkAsCompleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<object>();
            try
            {
                var consultation = await _repoConsultation.GetByIdAsync(data.Id);
                if (consultation == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                if (consultation.Status == EConsultationStatus.COMPLETED.ToString())
                {
                    response.Message = "Lịch khám đã được hoàn thành.";
                    return response;
                }
                consultation.Status = EConsultationStatus.COMPLETED.ToString();
                _repoConsultation.Update(consultation);
                await _repoConsultation.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = "Đã đánh dấu lịch khám là hoàn thành.";
            }
            catch
            {
                response.Message = "Không thể đánh dấu lịch khám là hoàn thành.";
            }
            return response;
        }
    }
}
