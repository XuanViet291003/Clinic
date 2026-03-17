using System;

namespace ClinicBE.Core.DTOs.Entities.SystemConfig
{
    public class SystemConfigSearchRequestDTO
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Value { get; set; }
        public Guid? ParentId { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}

