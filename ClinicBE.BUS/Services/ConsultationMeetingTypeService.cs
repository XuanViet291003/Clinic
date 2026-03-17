using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.ConsultationMeetingType;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class ConsultationMeetingTypeService
    {
        private readonly ConsultationMeetingTypeRepository _repoConsultationMeetingType;
        public ConsultationMeetingTypeService
            (
                ConsultationMeetingTypeRepository repoConsultationMeetingType
            )
        {
            _repoConsultationMeetingType = repoConsultationMeetingType;
        }

        public async Task<APIResponsePagination<ConsultationMeetingTypeSearchResponseDTO>> SearchAsync(ConsultationMeetingTypeSearchRequestDTO data)
        {
            var response = new APIResponsePagination<ConsultationMeetingTypeSearchResponseDTO>();
            try
            {
                var query = _repoConsultationMeetingType.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.Code.Contains(data.Keyword)
                    || x.Name.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.Name)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new ConsultationMeetingTypeSearchResponseDTO()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        Price = x.Price,
                        DurationInMinutes = x.DurationInMinutes,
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

        public async Task<APIResponse<ConsultationMeetingTypeGetByIdResponseDTO>> GetByIdAsync(ConsultationMeetingTypeGetByIdRequestDTO data)
        {
            var response = new APIResponse<ConsultationMeetingTypeGetByIdResponseDTO>();
            try
            {
                var consultationMeetingType = await _repoConsultationMeetingType.GetByIdAsync(data.Id);

                if (consultationMeetingType == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new ConsultationMeetingTypeGetByIdResponseDTO();

                Utils.ObjectMapping(result, consultationMeetingType);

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

        public async Task<APIResponse<ConsultationMeetingTypeCreateResponseDTO>> CreateAsync(ConsultationMeetingTypeCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<ConsultationMeetingTypeCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }


                var consultationMeetingType = new ConsultationMeetingType();

                consultationMeetingType.Code = data.Code;
                consultationMeetingType.Name = data.Name;
                consultationMeetingType.Price = data.Price;
                consultationMeetingType.DurationInMinutes = data.DurationInMinutes;

                await _repoConsultationMeetingType.AddAsync(consultationMeetingType, userId);
                await _repoConsultationMeetingType.SaveChangesAsync();

                response.Data = new ConsultationMeetingTypeCreateResponseDTO()
                {
                    Id = consultationMeetingType.Id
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

        public async Task<APIResponse> UpdateAsync(ConsultationMeetingTypeUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var consultationMeetingType = await _repoConsultationMeetingType.GetByIdAsync(data.Id);

                if (consultationMeetingType == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                consultationMeetingType.Code = data.Code;
                consultationMeetingType.Name = data.Name;
                consultationMeetingType.Price = data.Price;
                consultationMeetingType.DurationInMinutes = data.DurationInMinutes;

                _repoConsultationMeetingType.Update(consultationMeetingType);
                await _repoConsultationMeetingType.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(ConsultationMeetingTypeDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoConsultationMeetingType.DeleteById(data.Id, userId);
                await _repoConsultationMeetingType.SaveChangesAsync();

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
