using ClinicBE.Core.DTOs.Base;

namespace ClinicBE.Core.DTOs.Entities.Permission
{
    public class PermissionSearchByRoleIdRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public Guid RoleId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
    }
}
