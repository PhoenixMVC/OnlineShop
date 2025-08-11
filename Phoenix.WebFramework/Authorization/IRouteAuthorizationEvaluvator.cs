using Microsoft.AspNetCore.Authorization;

namespace Phoenix.Authorization
{
    public interface IRouteAuthorizationEvaluvator
    {
        Task<bool> IsAllowed(AuthorizationHandlerContext context);
    }
}
