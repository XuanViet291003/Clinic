using ClinicBE.Core.Constants;
using ClinicBE.Core.DTOs.Authentication;
using ClinicBE.Core.DTOs.Base.APIResponse;
using ClinicBE.Core.DTOs.Entities.User;
using ClinicBE.Core.Enums;
using ClinicBE.DAL.Shared;
using ClinicBE.Core.Entities;
using ClinicBE.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ClinicBE.BUS.Services
{
    public class AuthenticationService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;
        private readonly UserRepository _repoUser;
        private readonly UserSessionRepository _repoUserSession;
        private readonly RoleRepository _repoRole;
        private readonly PermissionRepository _repoPermission;
        private readonly RolePermissionRepository _repoRolePermission;
        private readonly UserPermissionRepository _repoUserPermission;
        private readonly UserRoleRepository _repoUserRole;

        public AuthenticationService
            (
                IConfiguration config,
                UserRepository repoUser,
                UserSessionRepository repoUserSession,
                RoleRepository repoRole,
                PermissionRepository repoPermission,
                RolePermissionRepository repoRolePermission,
                UserPermissionRepository repoUserPermission,
                UserRoleRepository repoUserRole
            )
        {
            _config = config;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? ""));

            _repoUser = repoUser;
            _repoUserSession = repoUserSession;
            _repoRole = repoRole;
            _repoPermission = repoPermission;
            _repoRolePermission = repoRolePermission;
            _repoUserPermission = repoUserPermission;
            _repoUserRole = repoUserRole;
        }

        public async Task<APIResponse<AuthenticationLoginResponseDTO>> AuthenticateAsync(AuthenticationLoginRequestDTO data)
        {
            var response = new APIResponse<AuthenticationLoginResponseDTO>();
            try
            {
                var objUser = await _repoUser.GetByAccountAndPasswordAsync(data.Account, data.Password);

                if (objUser == null)
                {
                    response.Message = "Tài khoản hoặc mật khẩu không đúng";
                    return response;
                }

                var refreshToken = GenerateRefreshToken();

                var session = new UserSession
                {
                    UserId = objUser.Id,
                    RefreshToken = refreshToken,
                    ExpiresOn = DateTime.Now.AddHours(8),
                    CreatedBy = objUser.Id,
                    CreatedOn = DateTime.Now
                };

                await _repoUserSession.AddAsync(session, objUser.Id);
                await _repoUserSession.SaveChangesAsync();

                try
                {
                    await SyncPermission(objUser.Id);
                }
                catch (Exception ex) {
                    response.Message = "Đồng bộ quyền thất bại";
                    return response;
                }

                var accessToken = CreateAccessToken(objUser, session.Id);
                
                var redirectUrl = objUser.UserRoles.Any(ur => !ur.IsDeleted && ur.Role != null && ur.Role.Code == ERoleCode.Admin.ToString())
                    ? DefaultLoginRedirectRoute.AdminConsultation
                    : objUser.UserRoles.Any(ur => !ur.IsDeleted && ur.Role != null && ur.Role.Code == ERoleCode.Doctor.ToString())
                        ? DefaultLoginRedirectRoute.DoctorConsultationMeeting
                        : DefaultLoginRedirectRoute.PatientAppointment;

                response.IsSuccess = true;
                response.Data = new AuthenticationLoginResponseDTO
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresOn = session.ExpiresOn,
                    RedirectUrl = redirectUrl,
                    UserId = objUser.Id
                };
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Đăng nhập thất bại";
                return response;
            }
        }

        public async Task<APIResponse<AuthenticationLoginResponseDTO>> RefreshTokenAsync(AuthenticationRefreshTokenRequestDTO data)
        {
            var response = new APIResponse<AuthenticationLoginResponseDTO>();

            var session = await _repoUserSession.GetByRefreshTokenAsync(data.RefreshToken);

            if (session == null || session.ExpiresOn < DateTime.Now)
            {
                response.Message = "Phiên làm việc hết hạn, vui lòng đăng nhập lại";
                return response;
            }

            var user = await _repoUser.GetByIdAsync(session.UserId);

            if (user == null || !_repoUser.IsActive(user))
            {
                response.Message = "Tài khoản không tồn tại, vui lòng thử lại sau";
                return response;
            }

            var newAccessToken = CreateAccessToken(user, session.Id);
            var newRefreshToken = GenerateRefreshToken();

            session.RefreshToken = newRefreshToken;
            session.ExpiresOn = DateTime.Now.AddHours(8);

            _repoUserSession.Update(session);
            await _repoUserSession.SaveChangesAsync();

            response.IsSuccess = true;
            response.Data = new AuthenticationLoginResponseDTO
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresOn = session.ExpiresOn,
                UserId = session.UserId
            };
            return response;
        }

        private string CreateAccessToken(User user, Guid sessionId)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, sessionId.ToString())
            };

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(30),
                SigningCredentials = creds,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task SyncPermission(Guid userId)
        {
            var currentPermissions = await _repoUserPermission
                .GetByUserId(userId)
                .Include(up => up.Permission)
                .ToListAsync();

            var syncableRequiredPermissionIds = await _repoRole.GetAll(true, false)
                .Where(r => r.UserRoles.Any(ur => !ur.IsDeleted && ur.UserId == userId))
                .SelectMany(r => r.RolePermissions)
                .Where(rp => !rp.IsDeleted && rp.Permission != null && rp.Permission.SyncWithRole)
                .Select(rp => rp.PermissionId)
                .Distinct()
                .ToListAsync();

            var currentPermissionIds = currentPermissions.Select(up => up.PermissionId).ToList();

            var toAdd = syncableRequiredPermissionIds.Except(currentPermissionIds).ToList();

            var toRemove = currentPermissions
                .Where(up => !syncableRequiredPermissionIds.Contains(up.PermissionId)
                             && up.Permission != null && up.Permission.SyncWithRole)
                .ToList();

            foreach (var permissionId in toAdd)
            {
                await _repoUserPermission.AddAsync(new UserPermission
                {
                    UserId = userId,
                    PermissionId = permissionId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                }, userId);
            }

            foreach (var userPerm in toRemove)
            {
                _repoUserPermission.Delete(userPerm);
            }

            await _repoUserPermission.SaveChangesAsync();
        }

        public async Task<APIResponse<UserCreateResponseDTO>> RegisterPatientAsync(PatientRegisterRequestDTO data)
        {
            var response = new APIResponse<UserCreateResponseDTO>();
            try
            {
                var existingAccount = await _repoUser.GetAll().FirstOrDefaultAsync(u => u.Account == data.Account && !u.IsDeleted);
                if (existingAccount != null)
                {
                    response.Message = "Tài khoản đã tồn tại";
                    return response;
                }

                var user = new User
                {
                    FullName = data.FullName,
                    Account = data.Account,
                    Email = data.Email,
                    Password = ClinicBE.DAL.Shared.DTO_Utils.HashPassword(data.Password),
                    CreatedOn = DateTime.Now,
                    CreatedBy = Guid.Empty,
                    IsDeleted = false
                };

                await _repoUser.AddAsync(user, null);
                await _repoUser.SaveChangesAsync();

                var patientRole = await _repoRole.GetAll(true, false)
                    .FirstOrDefaultAsync(r => r.Code == ERoleCode.Patient.ToString());
                if (patientRole == null)
                {
                    response.Message = "Không tìm thấy vai trò Bệnh nhân trong hệ thống.";
                    return response;
                }
                var userRole = new UserRole
                {
                    UserId = user.Id,
                    RoleId = patientRole.Id,
                    CreatedOn = DateTime.Now,
                    CreatedBy = user.Id,
                    IsDeleted = false
                };
                await _repoUserRole.AddAsync(userRole, null);
                await _repoUserRole.SaveChangesAsync();

                response.Data = new UserCreateResponseDTO { Id = user.Id };
                response.IsSuccess = true;
                response.Message = DefaultAPIResponseMessage.CreateSuccess;
            }
            catch
            {
                response.Message = DefaultAPIResponseMessage.CreateFailedUserCheck;
            }
            return response;
        }
    }
}
