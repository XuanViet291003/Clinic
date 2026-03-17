using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.MedicalRecordDetail;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class MedicalRecordDetailService
    {
        private readonly MedicalRecordDetailRepository _repoMedicalRecordDetail;

        public MedicalRecordDetailService
            (
                MedicalRecordDetailRepository repoMedicalRecordDetail
            )
        {
            _repoMedicalRecordDetail = repoMedicalRecordDetail;
        }

        public async Task<APIResponsePagination<MedicalRecordDetailSearchResponseDTO>> SearchAsync(MedicalRecordDetailSearchRequestDTO data)
        {
            var response = new APIResponsePagination<MedicalRecordDetailSearchResponseDTO>();
            try
            {
                var query = _repoMedicalRecordDetail.GetAll(true, false);

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Value.Contains(data.Keyword)
                    || x.Description.Contains(data.Keyword)
                    || (x.MedicalRecordEntryType != null && x.MedicalRecordEntryType.Name.Contains(data.Keyword))
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new MedicalRecordDetailSearchResponseDTO()
                    {
                        Id = x.Id,
                        MedicalRecordId = x.MedicalRecordId,
                        MedicalRecordEntryTypeId = x.MedicalRecordEntryTypeId,
                        Value = x.Value,
                        Description = x.Description,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                        MedicalRecordEntryTypeName = x.MedicalRecordEntryType == null ? "" : x.MedicalRecordEntryType.Name,
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<MedicalRecordDetailGetByIdResponseDTO>> GetByIdAsync(MedicalRecordDetailGetByIdRequestDTO data)
        {
            var response = new APIResponse<MedicalRecordDetailGetByIdResponseDTO>();
            try
            {
                var medicalRecordDetail = await _repoMedicalRecordDetail.GetAll(true, false)
                    .Include(x => x.MedicalRecordEntryType)
                    .FirstOrDefaultAsync(x => x.Id == data.Id);

                if (medicalRecordDetail == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new MedicalRecordDetailGetByIdResponseDTO();

                Utils.ObjectMapping(result, medicalRecordDetail);
                result.MedicalRecordEntryTypeName = medicalRecordDetail.MedicalRecordEntryType?.Name ?? "";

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

        public async Task<APIResponse<MedicalRecordDetailCreateResponseDTO>> CreateAsync(MedicalRecordDetailCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicalRecordDetailCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecordDetail = new MedicalRecordDetail();

                medicalRecordDetail.MedicalRecordId = data.MedicalRecordId;
                medicalRecordDetail.MedicalRecordEntryTypeId = data.MedicalRecordEntryTypeId;
                medicalRecordDetail.Value = data.Value;
                medicalRecordDetail.Description = data.Description;

                await _repoMedicalRecordDetail.AddAsync(medicalRecordDetail, userId);
                _repoMedicalRecordDetail.SaveChanges();

                response.Data = new MedicalRecordDetailCreateResponseDTO()
                {
                    Id = medicalRecordDetail.Id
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

        public async Task<APIResponse<MedicalRecordDetailUpdateResponseDTO>> UpdateAsync(MedicalRecordDetailUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicalRecordDetailUpdateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecordDetail = await _repoMedicalRecordDetail.GetByIdAsync(data.Id);

                if (medicalRecordDetail == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                medicalRecordDetail.MedicalRecordId = data.MedicalRecordId;
                medicalRecordDetail.MedicalRecordEntryTypeId = data.MedicalRecordEntryTypeId;
                medicalRecordDetail.Value = data.Value;
                medicalRecordDetail.Description = data.Description;

                _repoMedicalRecordDetail.Update(medicalRecordDetail);
                await _repoMedicalRecordDetail.SaveChangesAsync();

                response.Data = new MedicalRecordDetailUpdateResponseDTO()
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

        public async Task<APIResponse> DeleteAsync(MedicalRecordDetailDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoMedicalRecordDetail.DeleteById(data.Id, userId);
                await _repoMedicalRecordDetail.SaveChangesAsync();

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
