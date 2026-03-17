using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.RolePermission;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class RolePermissionService
    {
        private readonly RolePermissionRepository _repoRolePermission;
        private readonly RoleRepository _repoRole;
        private readonly PermissionRepository _repoPermission;

        public RolePermissionService
            (
                RolePermissionRepository repoRolePermission,
                RoleRepository repoRole,
                PermissionRepository repoPermission
            )
        {
            _repoRolePermission = repoRolePermission;
            _repoRole = repoRole;
            _repoPermission = repoPermission;
        }

        public async Task<APIResponsePagination<RolePermissionSearchResponseDTO>> SearchAsync(RolePermissionSearchRequestDTO data)
        {
            var response = new APIResponsePagination<RolePermissionSearchResponseDTO>();
            try
            {
                var query = _repoRolePermission.GetAll(true, false);

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || (x.Role != null && x.Role.Name.Contains(data.Keyword))
                    || (x.Role != null && x.Role.Code.Contains(data.Keyword))
                    || (x.Permission != null && x.Permission.Name.Contains(data.Keyword))
                    || (x.Permission != null && x.Permission.Code.Contains(data.Keyword))
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.Permission != null ? x.Permission.Name : "")
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new RolePermissionSearchResponseDTO()
                    {
                        Id = x.Id,
                        RoleId = x.RoleId,
                        PermissionId = x.PermissionId,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy,
                        RoleName = x.Role == null ? "" : x.Role.Name,
                        PermissionName = x.Permission == null ? "" : x.Permission.Name,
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

        public async Task<APIResponse<RolePermissionGetByIdResponseDTO>> GetByIdAsync(RolePermissionGetByIdRequestDTO data)
        {
            var response = new APIResponse<RolePermissionGetByIdResponseDTO>();
            try
            {
                var rolePermission = await _repoRolePermission.GetAll(true, false)
                    .Include(x => x.Role)
                    .Include(x => x.Permission)
                    .FirstOrDefaultAsync(x => x.Id == data.Id);

                if (rolePermission == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new RolePermissionGetByIdResponseDTO();

                Utils.ObjectMapping(result, rolePermission);
                result.RoleName = rolePermission.Role?.Name ?? "";
                result.PermissionName = rolePermission.Permission?.Name ?? "";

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

        public async Task<APIResponse<RolePermissionCreateResponseDTO>> CreateAsync(RolePermissionCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<RolePermissionCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var rolePermission = new RolePermission();

                rolePermission.RoleId = data.RoleId;
                rolePermission.PermissionId = data.PermissionId;

                await _repoRolePermission.AddAsync(rolePermission, userId);
                _repoRolePermission.SaveChanges();

                response.Data = new RolePermissionCreateResponseDTO()
                {
                    Id = rolePermission.Id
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

        public async Task<APIResponse<RolePermissionUpdateResponseDTO>> UpdateAsync(RolePermissionUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<RolePermissionUpdateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var rolePermission = await _repoRolePermission.GetByIdAsync(data.Id);

                if (rolePermission == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                rolePermission.RoleId = data.RoleId;
                rolePermission.PermissionId = data.PermissionId;

                _repoRolePermission.Update(rolePermission);
                await _repoRolePermission.SaveChangesAsync();

                response.Data = new RolePermissionUpdateResponseDTO()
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

        public async Task<APIResponse> DeleteAsync(RolePermissionDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoRolePermission.DeleteById(data.Id, userId);
                await _repoRolePermission.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> SyncByRoleAsync(RolePermissionSyncByRoleRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (data.PermissionIds == null || data.PermissionIds.Count == 0)
                {
                    response.IsSuccess = true;
                    response.Message = DefaultAPIResponseMessage.UpdateSuccess;
                    return response;
                }
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var role = await _repoRole.GetByIdAsync(data.RoleId);
                if (role == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                var permissions = await _repoPermission.GetAll().Where(x => data.PermissionIds.Contains(x.Id)).ToListAsync();
                if (permissions.Count != data.PermissionIds.Count)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                var currentRolePermissions = await _repoRolePermission.GetAll().Where(x => x.RoleId == data.RoleId).ToListAsync();

                foreach (var rp in currentRolePermissions)
                {
                    if (!data.PermissionIds.Contains(rp.PermissionId))
                    {
                        _repoRolePermission.Delete(rp, userId);
                    }
                }

                foreach (var permission in permissions)
                {
                    if (!currentRolePermissions.Any(x => x.PermissionId == permission.Id))
                    {
                        var newRolePermission = new RolePermission()
                        {
                            RoleId = data.RoleId,
                            PermissionId = permission.Id
                        };
                        await _repoRolePermission.AddAsync(newRolePermission, userId);
                    }
                }
                await _repoRolePermission.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }
    }
}
