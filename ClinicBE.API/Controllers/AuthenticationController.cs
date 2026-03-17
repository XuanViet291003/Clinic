using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthenticationController : APIControllerBase
    {
        private readonly AuthenticationService _svAuth;

        public AuthenticationController(AuthenticationService svAuth)
        {
            _svAuth = svAuth;
        }

        [HttpPost]
        public async Task<IActionResult> Login(AuthenticationLoginRequestDTO data)
        {
            var response = await _svAuth.AuthenticateAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> RefreshToken(AuthenticationRefreshTokenRequestDTO data)
        {
            var response = await _svAuth.RefreshTokenAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPatient([FromBody] PatientRegisterRequestDTO data)
        {
            var response = await _svAuth.RegisterPatientAsync(data);
            return Ok(response);
        }
    }
}
