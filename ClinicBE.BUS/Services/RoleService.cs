using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Role;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class RoleService
    {
        private readonly RoleRepository _repoRole;
        public RoleService
            (
                RoleRepository repoRole
            )
        {
            _repoRole = repoRole;
        }

        public async Task<APIResponsePagination<RoleSearchResponseDTO>> SearchAsync(RoleSearchRequestDTO data)
        {
            var response = new APIResponsePagination<RoleSearchResponseDTO>();
            try
            {
                var query = _repoRole.GetAll();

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
                    .Select(x => new RoleSearchResponseDTO()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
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

        public async Task<APIResponse<RoleGetByIdResponseDTO>> GetByIdAsync(RoleGetByIdRequestDTO data)
        {
            var response = new APIResponse<RoleGetByIdResponseDTO>();
            try
            {
                var role = await _repoRole.GetByIdAsync(data.Id);

                if (role == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new RoleGetByIdResponseDTO();

                Utils.ObjectMapping(result, role);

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

        public async Task<APIResponse<RoleCreateResponseDTO>> CreateAsync(RoleCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<RoleCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }


                var role = new Role();

                role.Code = data.Code;
                role.Name = data.Name;

                await _repoRole.AddAsync(role, userId);
                _repoRole.SaveChanges();

                response.Data = new RoleCreateResponseDTO()
                {
                    Id = role.Id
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

        public async Task<APIResponse> UpdateAsync(RoleUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var role = await _repoRole.GetByIdAsync(data.Id);

                if (role == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                role.Code = data.Code;
                role.Name = data.Name;

                _repoRole.Update(role);
                await _repoRole.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> DeleteAsync(RoleDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoRole.DeleteById(data.Id, userId);
                await _repoRole.SaveChangesAsync();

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
