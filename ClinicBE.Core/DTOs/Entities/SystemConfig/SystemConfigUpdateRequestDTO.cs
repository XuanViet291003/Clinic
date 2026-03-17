using System;

namespace ClinicBE.Core.DTOs.Entities.SystemConfig
{
    public class SystemConfigUpdateRequestDTO
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}

