using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicBE.Core.DTOs.Entities.Permission
{
    public class PermissionGetListCodeSelfResponseDTO
    {
        public DateTime? LastEditedOn { get; set; }
        public List<string> Codes { get; set; } = new List<string>();
    }
}
