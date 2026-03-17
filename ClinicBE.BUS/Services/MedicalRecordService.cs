using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.MedicalRecord;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class MedicalRecordService
    {
        private readonly MedicalRecordRepository _repoMedicalRecord;
        private readonly MedicalRecordDetailRepository _repoMedicalRecordDetail;
        private readonly UserRepository _repoUser;

        public MedicalRecordService
            (
                MedicalRecordRepository repoMedicalRecord,
                MedicalRecordDetailRepository repoMedicalRecordDetail,
                UserRepository repoUser)
        {
            _repoMedicalRecord = repoMedicalRecord;
            _repoMedicalRecordDetail = repoMedicalRecordDetail;
            _repoUser = repoUser;
        }

        public async Task<APIResponsePagination<MedicalRecordSearchResponseDTO>> SearchAsync(MedicalRecordSearchRequestDTO data)
        {
            var response = new APIResponsePagination<MedicalRecordSearchResponseDTO>();
            try
            {
                var userDict = await _repoUser.GetAll(true, false)
                    .Where(u => !u.IsDeleted)
                    .Select(u => new { u.Id, u.FullName })
                    .ToDictionaryAsync(u => u.Id, u => u.FullName);

                var query = _repoMedicalRecord.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Description.Contains(data.Keyword)
                );

                if (data.ConsultationMeetingId != null)
                {
                    query = query.Where(x => x.ConsultationMeetingId == data.ConsultationMeetingId);
                }

                if (data.PatientId != null && data.PatientId != Guid.Empty)
                {
                    query = query.Where(x => x.ConsultationMeeting != null && x.ConsultationMeeting.Consultation != null && x.ConsultationMeeting.Consultation.PatientId == data.PatientId);
                }

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new MedicalRecordSearchResponseDTO()
                    {
                        Id = x.Id,
                        ConsultationMeetingId = x.ConsultationMeetingId,
                        Description = x.Description,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                        // CreatedByName will be set after query
                    })
                    .ToListAsync();

                // Set CreatedByName for each record
                foreach (var item in response.Data)
                {
                    item.CreatedByName = userDict.TryGetValue(item.CreatedBy, out var name) ? name : string.Empty;
                }

                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<MedicalRecordGetByIdResponseDTO>> GetByIdAsync(MedicalRecordGetByIdRequestDTO data)
        {
            var response = new APIResponse<MedicalRecordGetByIdResponseDTO>();
            try
            {
                var medicalRecord = await _repoMedicalRecord.GetByIdAsync(data.Id);

                if (medicalRecord == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new MedicalRecordGetByIdResponseDTO();

                Utils.ObjectMapping(result, medicalRecord);

                response.Data = result;
                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<MedicalRecordCreateResponseDTO>> CreateAsync(MedicalRecordCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicalRecordCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecord = new MedicalRecord();

                medicalRecord.ConsultationMeetingId = data.ConsultationMeetingId;
                medicalRecord.Description = data.Description;

                await _repoMedicalRecord.AddAsync(medicalRecord, userId);
                await _repoMedicalRecord.SaveChangesAsync();


                foreach(var medicalRecordDetail in data.MedicalRecordDetails)
                {
                    var medicalRecordDetailEntity = new MedicalRecordDetail();
                    medicalRecordDetailEntity.MedicalRecordId = medicalRecord.Id;
                    medicalRecordDetailEntity.MedicalRecordEntryTypeId = medicalRecordDetail.MedicalRecordEntryTypeId;
                    medicalRecordDetailEntity.Value = medicalRecordDetail.Value;
                    medicalRecordDetailEntity.Description = medicalRecordDetail.Description;
                    await _repoMedicalRecordDetail.AddAsync(medicalRecordDetailEntity, userId);
                }
                await _repoMedicalRecordDetail.SaveChangesAsync();

                response.Data = new MedicalRecordCreateResponseDTO()
                {
                    Id = medicalRecord.Id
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

        public async Task<APIResponse> UpdateAsync(MedicalRecordUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecord = await _repoMedicalRecord.GetByIdAsync(data.Id);

                if (medicalRecord == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                medicalRecord.ConsultationMeetingId = data.ConsultationMeetingId;
                medicalRecord.Description = data.Description;

                _repoMedicalRecord.Update(medicalRecord);
                await _repoMedicalRecord.SaveChangesAsync();

                var existingDetails = _repoMedicalRecordDetail.GetAll().Where(x => x.MedicalRecordId == medicalRecord.Id).ToList();
                var requestDetails = data.MedicalRecordDetails;

                foreach (var detailDto in requestDetails)
                {
                    if (detailDto.Id.HasValue)
                    {
                        var existingDetail = existingDetails.FirstOrDefault(x => x.Id == detailDto.Id.Value);
                        if (existingDetail != null)
                        {
                            existingDetail.MedicalRecordEntryTypeId = detailDto.MedicalRecordEntryTypeId;
                            existingDetail.Value = detailDto.Value;
                            existingDetail.Description = detailDto.Description;
                            _repoMedicalRecordDetail.Update(existingDetail);
                        }
                    }
                    else
                    {
                        var newDetail = new MedicalRecordDetail
                        {
                            MedicalRecordId = medicalRecord.Id,
                            MedicalRecordEntryTypeId = detailDto.MedicalRecordEntryTypeId,
                            Value = detailDto.Value,
                            Description = detailDto.Description
                        };
                        await _repoMedicalRecordDetail.AddAsync(newDetail, userId);
                    }
                }

                var requestDetailIds = requestDetails.Where(d => d.Id.HasValue && d.Id != null).Select(d => d.Id!.Value).ToHashSet();
                foreach (var existingDetail in existingDetails)
                {
                    if (!requestDetailIds.Contains(existingDetail.Id))
                    {
                        _repoMedicalRecordDetail.DeleteById(existingDetail.Id, userId);
                    }
                }

                await _repoMedicalRecordDetail.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(MedicalRecordDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoMedicalRecord.DeleteById(data.Id, userId);
                await _repoMedicalRecord.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }
    }
}
