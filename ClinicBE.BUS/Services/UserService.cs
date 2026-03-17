using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.Role;
using ClinicBE.Core.DTOs.Entities.User;
using ClinicBE.Core.Entities;
using ClinicBE.Core.Enums;
using ClinicBE.Core.Shared;
using ClinicBE.DAL.Repositories;
using ClinicBE.DAL.Shared;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.BUS.Services
{
    public class UserService
    {
        private readonly UserRepository _repoUser;
        private readonly RoleRepository _repoRole;
        private readonly UserRoleRepository _repoUserRole;
        public UserService
            (
                UserRepository repoUser,
                RoleRepository repoRole,
                UserRoleRepository repoUserRole
            )
        {
            _repoUser = repoUser;
            _repoRole = repoRole;
            _repoUserRole = repoUserRole;
        }

        public async Task<APIResponsePagination<UserSearchResponseDTO>> SearchAsync(UserSearchRequestDTO data)
        {
            var response = new APIResponsePagination<UserSearchResponseDTO>();
            try
            {
                var query = _repoUser.GetAll();

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.FullName.Contains(data.Keyword)
                    || x.Account.Contains(data.Keyword)
                    || x.Email.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.FullName)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new UserSearchResponseDTO()
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Account = x.Account,
                        Email = x.Email,
                        Gender = x.Gender,
                        HealthInsuranceNumber = x.HealthInsuranceNumber,
                        Description = x.Description,
                        AvatarUrl = x.AvatarUrl,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponsePagination<UserSearchResponseDTO>> SearchPatientAsync(UserSearchRequestDTO data)
        {
            var response = new APIResponsePagination<UserSearchResponseDTO>();
            try
            {
                var query = _repoUser
                    .GetAll()
                    .Where(u => u.UserRoles.Any(ur => ur.Role != null && ur.Role.Code == ERoleCode.Patient.ToString()));

                if (data.DoctorId != null && data.DoctorId != Guid.Empty)
                {
                    var validConsultationStatuses = new[] {
                        EConsultationStatus.APPROVED.ToString(),
                        EConsultationStatus.COMPLETED.ToString()
                    };
                    var validMeetingStatuses = new[] {
                        EConsultationMeetingStatus.APPROVED.ToString(),
                        EConsultationMeetingStatus.IN_PROGRESS.ToString(),
                        EConsultationMeetingStatus.COMPLETED.ToString()
                    };
                    query = query.Where(x =>
                        x.PatientConsultations.Any(c =>
                            !c.IsDeleted
                            && c.ConsultationMeetings.Any(cm =>
                                !cm.IsDeleted
                                && cm.DoctorId == data.DoctorId
                                && validConsultationStatuses.Contains(c.Status)
                                && validMeetingStatuses.Contains(cm.Status)
                            )
                        )
                    );
                }

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.FullName.Contains(data.Keyword)
                    || x.Account.Contains(data.Keyword)
                    || x.Email.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.FullName)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new UserSearchResponseDTO()
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Account = x.Account,
                        Email = x.Email,
                        Gender = x.Gender,
                        HealthInsuranceNumber = x.HealthInsuranceNumber,
                        Description = x.Description,
                        AvatarUrl = x.AvatarUrl,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponsePagination<UserSearchResponseDTO>> SearchPatientToCreateInvoiceAsync(UserSearchRequestDTO data)
        {
            var response = new APIResponsePagination<UserSearchResponseDTO>();
            try
            {
                var query = _repoUser
                    .GetAll()
                    .Where(u => u.UserRoles.Any(ur => ur.Role != null && ur.Role.Code == ERoleCode.Patient.ToString()));

                query = query.Where(x =>
                    x.PatientConsultations.Any(c =>
                        !c.IsDeleted &&
                        c.ConsultationMeetings.Any(cm =>
                            !cm.IsDeleted &&
                            !cm.InvoiceDetails.Any(id =>
                                !id.IsDeleted &&
                                id.Invoice != null &&
                                !id.Invoice.IsDeleted
                            )
                        )
                    )
                );

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.FullName.Contains(data.Keyword)
                    || x.Account.Contains(data.Keyword)
                    || x.Email.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.FullName)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new UserSearchResponseDTO()
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Account = x.Account,
                        Email = x.Email,
                        Gender = x.Gender,
                        HealthInsuranceNumber = x.HealthInsuranceNumber,
                        Description = x.Description,
                        AvatarUrl = x.AvatarUrl,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponsePagination<UserSearchResponseDTO>> SearchDoctorAsync(UserSearchRequestDTO data)
        {
            var response = new APIResponsePagination<UserSearchResponseDTO>();
            try
            {
                var query = _repoUser
                    .GetAll()
                    .Where(u => u.UserRoles.Any(ur => ur.Role != null && ur.Role.Code == ERoleCode.Doctor.ToString()));

                query = query.Where(x =>
                    string.IsNullOrEmpty(data.Keyword)
                    || x.FullName.Contains(data.Keyword)
                    || x.Account.Contains(data.Keyword)
                    || x.Email.Contains(data.Keyword)
                );

                response.TotalCount = await query.CountAsync();
                response.PageSize = data.PageSize;
                response.PageNumber = data.PageNumber;
                response.Data =
                    await query
                    .OrderByDescending(x => x.FullName)
                    .Skip((data.PageNumber - 1) * data.PageSize)
                    .Take(data.PageSize)
                    .Select(x => new UserSearchResponseDTO()
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Account = x.Account,
                        Email = x.Email,
                        Gender = x.Gender,
                        HealthInsuranceNumber = x.HealthInsuranceNumber,
                        Description = x.Description,
                        AvatarUrl = x.AvatarUrl,
                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy
                    })
                    .ToListAsync();

                response.IsSuccess = true;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.ReadFailed;
                return response;
            }
            return response;
        }

        public async Task<APIResponse<UserGetByIdResponseDTO>> GetByIdAsync(UserGetByIdRequestDTO data
        )
        {
            var response = new APIResponse<UserGetByIdResponseDTO>();
            try
            {
                var user = await _repoUser.GetByIdAsync(data.Id);

                if (user == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                var result = new UserGetByIdResponseDTO();

                Utils.ObjectMapping(result, user);
                result.Gender = user.Gender;
                result.HealthInsuranceNumber = user.HealthInsuranceNumber;
                result.Description = user.Description;
                result.AvatarUrl = user.AvatarUrl;

                result.Roles = await _repoRole
                    .GetAll(true, false)
                    .Where(r => r.UserRoles.Any(ur => !ur.IsDeleted && ur.UserId == data.Id))
                    .Select(x => new RoleGetByIdResponseDTO()
                    {
                        Id = x.Id,

                        Code = x.Code,
                        Name = x.Name,

                        CreatedOn = x.CreatedOn,
                        CreatedBy = x.CreatedBy
                    }
                ).ToListAsync();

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

        public async Task<APIResponse<UserCreateResponseDTO>> CreateAsync(UserCreateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse<UserCreateResponseDTO>();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }


                var user = new User();

                user.FullName = data.FullName;
                user.Account = data.Account;
                user.Email = data.Email;
                user.DateOfBirth = data.DateOfBirth;
                user.Address = data.Address;
                user.Gender = data.Gender;
                user.HealthInsuranceNumber = data.HealthInsuranceNumber;
                user.Description = data.Description;
                user.AvatarUrl = data.AvatarUrl;

                user.Password = DTO_Utils.HashPassword("123456");

                await _repoUser.AddAsync(user, userId);
                _repoUser.SaveChanges();

                if (data.RoleIds.Count > 0)
                {
                    var roles = await _repoRole.GetByListId(data.RoleIds, true, false).ToListAsync();
                    foreach (var role in roles)
                    {
                        var userRole = new UserRole()
                        {
                            UserId = user.Id,
                            RoleId = role.Id
                        };
                        await _repoUserRole.AddAsync(userRole, userId);
                    }
                    await _repoUserRole.SaveChangesAsync();
                }

                response.Data = new UserCreateResponseDTO()
                {
                    Id = user.Id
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

        public async Task<APIResponse> UpdateAsync(UserUpdateRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                var user = await _repoUser.GetByIdAsync(data.Id);

                if (user == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }

                user.FullName = data.FullName;
                user.DateOfBirth = data.DateOfBirth;
                user.Address = data.Address;
                user.Gender = data.Gender;
                user.HealthInsuranceNumber = data.HealthInsuranceNumber;
                user.Description = data.Description;
                user.AvatarUrl = data.AvatarUrl;

                _repoUser.Update(user);
                await _repoUser.SaveChangesAsync();

                if (data.RoleIds.Count > 0)
                {
                    var listUrCurrent = await _repoUserRole.GetByUserId(data.Id).ToListAsync();
                    foreach (var item in listUrCurrent)
                    {
                        if (!data.RoleIds.Contains(item.RoleId))
                        {
                            _repoUserRole.Delete(item);
                        }
                    }
                    var listUrNeedAdding = _repoRole.GetAll()
                        .Where(r =>
                            data.RoleIds.Contains(r.Id)
                            && !r.UserRoles.Any(ur => !ur.IsDeleted && ur.UserId == data.Id)
                        )
                        .Select(r => r.Id)
                        .ToListAsync();
                    foreach (var roleId in await listUrNeedAdding)
                    {
                        var userRole = new UserRole()
                        {
                            UserId = data.Id,
                            RoleId = roleId
                        };
                        await _repoUserRole.AddAsync(userRole, userId);
                    }
                    await _repoUserRole.SaveChangesAsync();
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

        public async Task<APIResponse> DeleteAsync(UserDeleteRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }

                _repoUser.DeleteById(data.Id, userId);
                await _repoUser.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.DeleteSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.DeleteFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> UpdateProfileAsync(UserUpdateProfileRequestDTO data, Guid? userId)
        {
            var response = new APIResponse();
            try
            {
                if (userId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var user = await _repoUser.GetByIdAsync(data.Id);
                if (user == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                user.FullName = data.FullName;
                user.DateOfBirth = data.DateOfBirth;
                user.Address = data.Address;
                user.Gender = data.Gender;
                user.Description = data.Description;
                // AvatarUrl is not updated here
                _repoUser.Update(user);
                await _repoUser.SaveChangesAsync();
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.UpdateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.UpdateFailedUserCheck;
            }
            return response;
        }

        public async Task<APIResponse> UpdateAvatarAsync(Guid userId, string avatarUrl, Guid? currentUserId)
        {
            var response = new APIResponse();
            try
            {
                if (currentUserId == null)
                {
                    response.Message = DefaultAPIResponseMessage.IdentifyUserFailed;
                    return response;
                }
                var user = await _repoUser.GetByIdAsync(userId);
                if (user == null)
                {
                    response.Message = DefaultAPIResponseMessage.RecordNotExist;
                    return response;
                }
                user.AvatarUrl = avatarUrl;
                _repoUser.Update(user);
                await _repoUser.SaveChangesAsync();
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
