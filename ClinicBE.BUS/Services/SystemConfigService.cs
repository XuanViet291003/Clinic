using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicBE.Core.DTOs.Entities.SystemConfig;
using ClinicBE.Core.Entities;
using ClinicBE.DAL.Repositories;

namespace ClinicBE.BUS.Services
{
    public class SystemConfigService
    {
        private readonly SystemConfigRepository _repo;
        public SystemConfigService(SystemConfigRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<SystemConfig>> SearchAsync(SystemConfigSearchRequestDTO data)
        {
            var query = _repo.GetAll(true, true);
            if (!string.IsNullOrEmpty(data.Code))
                query = query.Where(x => x.Code.Contains(data.Code));
            if (!string.IsNullOrEmpty(data.Name))
                query = query.Where(x => x.Name.Contains(data.Name));
            if (!string.IsNullOrEmpty(data.Value))
                query = query.Where(x => x.Value.Contains(data.Value));
            if (data.ParentId != null)
                query = query.Where(x => x.ParentId == data.ParentId);
            if (data.Page != null && data.PageSize != null)
                query = query.OrderByDescending(x => x.Name).Skip((data.Page.Value - 1) * data.PageSize.Value).Take(data.PageSize.Value);
            return await Task.FromResult(query.ToList());
        }

        public async Task<SystemConfig?> GetByIdAsync(SystemConfigGetByIdRequestDTO data)
        {
            return await _repo.GetByIdAsync(data.Id);
        }

        public async Task<SystemConfig> CreateAsync(SystemConfigCreateRequestDTO data, Guid? userId)
        {
            var entity = new SystemConfig
            {
                Id = Guid.NewGuid(),
                ParentId = data.ParentId,
                Code = data.Code,
                Name = data.Name,
                Description = data.Description,
                Value = data.Value,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = userId ?? Guid.Empty,
                IsDeleted = false
            };
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return entity;
        }

        public async Task<SystemConfig?> UpdateAsync(SystemConfigUpdateRequestDTO data, Guid? userId)
        {
            var entity = await _repo.GetByIdAsync(data.Id);
            if (entity == null || entity.IsDeleted) return null;
            entity.ParentId = data.ParentId;
            entity.Code = data.Code;
            entity.Name = data.Name;
            entity.Description = data.Description;
            entity.Value = data.Value;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(SystemConfigDeleteRequestDTO data, Guid? userId)
        {
            var entity = await _repo.GetByIdAsync(data.Id);
            if (entity == null || entity.IsDeleted) return false;
            entity.IsDeleted = true;
            entity.DeletedOn = DateTime.UtcNow;
            entity.DeletedBy = userId;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
