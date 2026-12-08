using System.Security.Claims;
using Courses.Business.Common;
using Courses.DataAccess;

namespace Courses.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public static UserContext ToUserContext(this ClaimsPrincipal principal) => new(
        principal.GetUserId(),
        principal.IsInRole(AppRoles.Admin),
        principal.IsInRole(AppRoles.Teacher),
        principal.IsInRole(AppRoles.Student));
}
