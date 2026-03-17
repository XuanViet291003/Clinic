using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicBE.API.Controllers.Base
{
    public class APIControllerBase : ControllerBase
    {
        protected Guid? CurrentUserId
        {
            get
            {
                if (User?.Identity?.IsAuthenticated != true) return null;

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (Guid.TryParse(userIdClaim, out var value))
                {
                    return value;
                }

                return null;
            }
        }
    }
}
