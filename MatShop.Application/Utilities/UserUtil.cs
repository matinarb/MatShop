using System.Security.Claims;

namespace MatShop.Application.Utilities;

public static class UserUtil
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null)
            throw new ArgumentNullException(nameof(principal));

        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null)
            throw new InvalidOperationException("NameIdentifier claim not found.");

        if (!Guid.TryParse(claim.Value, out var userId))
            throw new InvalidOperationException("NameIdentifier claim is not a valid GUID.");

        return userId;
    }
}
