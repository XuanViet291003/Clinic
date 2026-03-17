using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.Permission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class PermissionController : APIControllerBase
    {
        private readonly PermissionService _svPermission;

        public PermissionController(PermissionService svPermission)
        {
            _svPermission = svPermission;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] PermissionSearchRequestDTO data)
        {
            var response = await _svPermission.SearchAsync(data);
            return Ok(response);
        }


        [HttpGet]
        public async Task<IActionResult> SearchByRoleId([FromQuery] PermissionSearchByRoleIdRequestDTO data)
        {
            var response = await _svPermission.SearchByRoleIdAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] PermissionGetByIdRequestDTO data)
        {
            var response = await _svPermission.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PermissionCreateRequestDTO data)
        {
            var response = await _svPermission.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] PermissionUpdateRequestDTO data)
        {
            var response = await _svPermission.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] PermissionDeleteRequestDTO data)
        {
            var response = await _svPermission.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetListCodeSelf()
        {
            var response = await _svPermission.GetListCodeSelfAsync(CurrentUserId);
            return Ok(response);
        }

        [HttpGet]

        public async Task<IActionResult> GetLastEditedOnSelf()
        {
            var response = await _svPermission.GetLastEditedOnSelf(CurrentUserId);
            return Ok(response);
        }
    }
}
