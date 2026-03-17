using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Role;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class RoleController : APIControllerBase
    {
        private readonly RoleService _svRole;

        public RoleController(RoleService svRole)
        {
            _svRole = svRole;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] RoleSearchRequestDTO data)
        {
            var response = await _svRole.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] RoleGetByIdRequestDTO data)
        {
            var response = await _svRole.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoleCreateRequestDTO data)
        {
            var response = await _svRole.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] RoleUpdateRequestDTO data)
        {
            var response = await _svRole.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] RoleDeleteRequestDTO data)
        {
            var response = await _svRole.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
