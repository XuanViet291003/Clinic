using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class UserController : APIControllerBase
    {
        private readonly UserService _svUser;

        public UserController(UserService svUser)
        {
            _svUser = svUser;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchAsync(data);
            return Ok(response);
        }


        [HttpGet]
        public async Task<IActionResult> SearchDoctor([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchDoctorAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchPatient([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchPatientAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchPatientToCreateInvoice([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchPatientToCreateInvoiceAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] UserGetByIdRequestDTO data)
        {
            var response = await _svUser.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateRequestDTO data)
        {
            var response = await _svUser.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UserUpdateRequestDTO data)
        {
            var response = await _svUser.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] UserDeleteRequestDTO data)
        {
            var response = await _svUser.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchPatientSimple([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchPatientAsync(data);
            var simpleResult = response.Data?.Select(x => new { x.Id, x.FullName }).ToList();
            return Ok(simpleResult);
        }

        [HttpGet]
        public async Task<IActionResult> SearchDoctorSimple([FromQuery] UserSearchRequestDTO data)
        {
            var response = await _svUser.SearchDoctorAsync(data);
            var simpleResult = response.Data?.Select(x => new { x.Id, x.FullName }).ToList();
            return Ok(simpleResult);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateProfileRequestDTO data)
        {
            var response = await _svUser.UpdateProfileAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        [Route("UpdateAvatar")]
        public async Task<IActionResult> UpdateAvatar([FromForm] Guid userId, [FromForm] IFormFile avatar)
        {
            if (avatar == null || avatar.Length == 0)
                return BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Upload", "Avatar");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileExt = Path.GetExtension(avatar.FileName);
            var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExt}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await avatar.CopyToAsync(stream);
            }

            var relativePath = $"/Upload/Avatar/{fileName}";
            var response = await _svUser.UpdateAvatarAsync(userId, relativePath, CurrentUserId);
            return Ok(response);
        }
    }
}
