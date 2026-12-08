using Courses.Business.Common;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

/// <summary>Shared helpers for all controllers.</summary>
public abstract class AppController : Controller
{
    protected UserContext CurrentUser => User.ToUserContext();

    /// <summary>Shows the result message as a pop-up on the next page.</summary>
    protected void Notify(Result result)
    {
        if (!string.IsNullOrEmpty(result.Message))
            TempData[result.Success ? "Success" : "Error"] = result.Message;
    }
}
