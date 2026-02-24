using Microsoft.AspNetCore.Mvc;

namespace Dummy.NewProject.Controllers
{
    public class AccessController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
