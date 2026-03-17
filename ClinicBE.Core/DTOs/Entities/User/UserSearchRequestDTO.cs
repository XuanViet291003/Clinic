using ClinicBE.Core.DTOs.Base;
using System;

namespace ClinicBE.Core.DTOs.Entities.User
{
    public class UserSearchRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public Guid? DoctorId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
    }
}
