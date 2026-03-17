using ClinicBE.API.Controllers.Base;
using ClinicBE.BUS.Services;
using ClinicBE.Core.DTOs.Entities.SystemConfig;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ClinicBE.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class SystemConfigController : APIControllerBase
    {
        private readonly SystemConfigService _svSystemConfig;
        public SystemConfigController(SystemConfigService svSystemConfig)
        {
            _svSystemConfig = svSystemConfig;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SystemConfigSearchRequestDTO data)
        {
            var response = await _svSystemConfig.SearchAsync(data);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] SystemConfigGetByIdRequestDTO data)
        {
            var response = await _svSystemConfig.GetByIdAsync(data);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SystemConfigCreateRequestDTO data)
        {
            var response = await _svSystemConfig.CreateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] SystemConfigUpdateRequestDTO data)
        {
            var response = await _svSystemConfig.UpdateAsync(data, CurrentUserId);
            return Ok(response);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] SystemConfigDeleteRequestDTO data)
        {
            var response = await _svSystemConfig.DeleteAsync(data, CurrentUserId);
            return Ok(response);
        }
    }
}

