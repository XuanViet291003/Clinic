using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.RolePermission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class RolePermissionController : APIControllerBase
    {
        private readonly RolePermissionService _svRolePermission;

        public RolePermissionController(RolePermissionService svRolePermission)
        {
            _svRolePermission = svRolePermission;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] RolePermissionSearchRequestDTO data)
        {
            var response = await _svRolePermission.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] RolePermissionGetByIdRequestDTO data)
        {
            var response = await _svRolePermission.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RolePermissionCreateRequestDTO data)
        {
            var response = await _svRolePermission.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] RolePermissionUpdateRequestDTO data)
        {
            var response = await _svRolePermission.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] RolePermissionDeleteRequestDTO data)
        {
            var response = await _svRolePermission.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> SyncByRole([FromBody] RolePermissionSyncByRoleRequestDTO data)
        {
            var response = await _svRolePermission.SyncByRoleAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}
