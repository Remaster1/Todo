using Application.Auth;
using System.Security.Claims;

namespace Api.Auth
{
    public class ApiUserContext : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public ApiUserContext(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public uint Id
        {
            get
            {
                string? id = _accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return uint.TryParse(id, out uint userId) ? userId : 0;
            }
            
        }

        public bool IsAuthorized => Id != 0;
    }
}
