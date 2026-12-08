using Courses.Business.Services;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Courses.Web.Controllers;

/// <summary>Password helper for the sign-up page. The AI key never leaves the server.</summary>
[AllowAnonymous]
[EnableRateLimiting(ServiceCollectionExtensions.AiRateLimit)]
public class AiController(IPasswordHelperService passwordHelper) : AppController
{
    public record PasswordRequest(string Password);

    [HttpPost]
    public async Task<IActionResult> AnalyzePassword([FromBody] PasswordRequest request)
    {
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length > 100)
            return BadRequest();

        return Ok(await passwordHelper.AnalyzeAsync(request.Password));
    }

    [HttpPost]
    public IActionResult GeneratePassword() => Ok(new { password = passwordHelper.Generate() });
}
