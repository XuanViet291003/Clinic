using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.MedicalRecordEntryType;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class MedicalRecordEntryTypeService
    {
        private readonly MedicalRecordEntryTypeRepository _repoMedicalRecordEntryType;

        public MedicalRecordEntryTypeService
            (
                MedicalRecordEntryTypeRepository repoMedicalRecordEntryType
            )
        {
            _repoMedicalRecordEntryType = repoMedicalRecordEntryType;
        }

        public async Task<APIResponsePagination<MedicalRecordEntryTypeSearchResponseDTO>> SearchAsync(MedicalRecordEntryTypeSearchRequestDTO data)
        {
            var response = new APIResponsePagination<MedicalRecordEntryTypeSearchResponseDTO>();
            try
            {
                var query = _repoMedicalRecordEntryType.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Code.Contains(data.Keyword)
                    || x.Name.Contains(data.Keyword)
                    || x.DefaultUnit.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.Name)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new MedicalRecordEntryTypeSearchResponseDTO()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        DefaultUnit = x.DefaultUnit,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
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

        public async Task<APIResponse<MedicalRecordEntryTypeGetByIdResponseDTO>> GetByIdAsync(MedicalRecordEntryTypeGetByIdRequestDTO data)
        {
            var response = new APIResponse<MedicalRecordEntryTypeGetByIdResponseDTO>();
            try
            {
                var medicalRecordEntryType = await _repoMedicalRecordEntryType.GetByIdAsync(data.Id);

                if (medicalRecordEntryType == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new MedicalRecordEntryTypeGetByIdResponseDTO();

                Utils.ObjectMapping(result, medicalRecordEntryType);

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

        public async Task<APIResponse<MedicalRecordEntryTypeCreateResponseDTO>> CreateAsync(MedicalRecordEntryTypeCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicalRecordEntryTypeCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecordEntryType = new MedicalRecordEntryType();

                medicalRecordEntryType.Code = data.Code;
                medicalRecordEntryType.Name = data.Name;
                medicalRecordEntryType.DefaultUnit = data.DefaultUnit;

                await _repoMedicalRecordEntryType.AddAsync(medicalRecordEntryType, userId);
                _repoMedicalRecordEntryType.SaveChanges();

                response.Data = new MedicalRecordEntryTypeCreateResponseDTO()
                {
                    Id = medicalRecordEntryType.Id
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

        public async Task<APIResponse<MedicalRecordEntryTypeUpdateResponseDTO>> UpdateAsync(MedicalRecordEntryTypeUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<MedicalRecordEntryTypeUpdateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var medicalRecordEntryType = await _repoMedicalRecordEntryType.GetByIdAsync(data.Id);

                if (medicalRecordEntryType == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                medicalRecordEntryType.Code = data.Code;
                medicalRecordEntryType.Name = data.Name;
                medicalRecordEntryType.DefaultUnit = data.DefaultUnit;

                _repoMedicalRecordEntryType.Update(medicalRecordEntryType);
                await _repoMedicalRecordEntryType.SaveChangesAsync();

                response.Data = new MedicalRecordEntryTypeUpdateResponseDTO()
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

        public async Task<APIResponse> DeleteAsync(MedicalRecordEntryTypeDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoMedicalRecordEntryType.DeleteById(data.Id, userId);
                await _repoMedicalRecordEntryType.SaveChangesAsync();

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
