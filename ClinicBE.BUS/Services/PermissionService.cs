using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Permission;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class PermissionService
    {
        private readonly PermissionRepository _repoPermission;
        private readonly UserPermissionRepository _repoUserPermission;

        public PermissionService
            (
                PermissionRepository repoPermission,
                UserPermissionRepository repoUserPermission
            )
        {
            _repoPermission = repoPermission;
            _repoUserPermission = repoUserPermission;
        }

        public async Task<APIResponsePagination<PermissionSearchResponseDTO>> SearchAsync(PermissionSearchRequestDTO data)
        {
            var response = new APIResponsePagination<PermissionSearchResponseDTO>();
            try
            {
                var query = _repoPermission.GetAll();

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
                    .Select(x => new PermissionSearchResponseDTO()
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

        public async Task<APIResponsePagination<PermissionSearchByRoleIdResponseDTO>> SearchByRoleIdAsync(PermissionSearchByRoleIdRequestDTO data)
        {
            var response = new APIResponsePagination<PermissionSearchByRoleIdResponseDTO>();
            try
            {
                var query = _repoPermission.GetAll();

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
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new PermissionSearchByRoleIdResponseDTO()
                    {
                        Id = x.Id,
                        ParentId = x.ParentId,
                        Code = x.Code,
                        Name = x.Name,
                        SyncWithRole = x.SyncWithRole,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                        RolePermissionId = x.RolePermissions.Where(rp => rp.RoleId == data.RoleId && !rp.IsDeleted).Select(rp => (Guid?)rp.Id).FirstOrDefault()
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

        public async Task<APIResponse<PermissionGetByIdResponseDTO>> GetByIdAsync(PermissionGetByIdRequestDTO data)
        {
            var response = new APIResponse<PermissionGetByIdResponseDTO>();
            try
            {
                var permission = await _repoPermission.GetByIdAsync(data.Id);

                if (permission == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new PermissionGetByIdResponseDTO();

                Utils.ObjectMapping(result, permission);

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

        public async Task<APIResponse<PermissionCreateResponseDTO>> CreateAsync(PermissionCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<PermissionCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }


                var permission = new Permission();

                permission.ParentId = data.ParentId;
                permission.Code = data.Code;
                permission.Name = data.Name;
                permission.SyncWithRole = data.SyncWithRole;

                await _repoPermission.AddAsync(permission, userId);
                _repoPermission.SaveChanges();

                response.Data = new PermissionCreateResponseDTO()
                {
                    Id = permission.Id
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

        public async Task<APIResponse<PermissionUpdateResponseDTO>> UpdateAsync(PermissionUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<PermissionUpdateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var permission = await _repoPermission.GetByIdAsync(data.Id);

                if (permission == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                permission.ParentId = data.ParentId;
                permission.Code = data.Code;
                permission.Name = data.Name;
                permission.SyncWithRole = data.SyncWithRole;

                _repoPermission.Update(permission);
                await _repoPermission.SaveChangesAsync();

                response.Data = new PermissionUpdateResponseDTO()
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

        public async Task<APIResponse> DeleteAsync(PermissionDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoPermission.DeleteById(data.Id, userId);
                await _repoPermission.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse<PermissionGetListCodeSelfResponseDTO>> GetListCodeSelfAsync(Guid? userId)
        {
            var response = new APIResponse<PermissionGetListCodeSelfResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var userPermissions = _repoUserPermission
                    .GetAll(true, false)
                    .Where(up => up.UserId == userId && !up.IsDeleted && up.Permission != null);

                response.Data = new PermissionGetListCodeSelfResponseDTO()
                {
                    Codes = await userPermissions.Select(up => up.Permission == null ? "" : up.Permission.Code).ToListAsync(),
                    LastEditedOn = await userPermissions.MaxAsync(up => up.CreatedOn)
                };
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<PermissionGetLastEditedOnSelf>> GetLastEditedOnSelf(Guid? userId)
        {
            var response = new APIResponse<PermissionGetLastEditedOnSelf>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var userPermissions = _repoUserPermission
                    .GetAll(true, false)
                    .Where(up => up.UserId == userId && !up.IsDeleted && up.Permission != null);

                response.Data = new PermissionGetLastEditedOnSelf()
                {
                    LastEditedOn = await userPermissions.MaxAsync(up => up.CreatedOn)
                };
                response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }
    }
}
