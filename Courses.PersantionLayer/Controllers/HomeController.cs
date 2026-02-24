using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Dummy.PersentLayer.Controllers
{
    // Allow all authenticated users (not just Admin)
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            this.unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            // Check if user is Admin
            if (User.IsInRole("Admin"))
            {
                // For Admin users - show admin dashboard with students list
                int count = 0;
                count++;
                ViewBag.amountOfCount = count;
                ViewData["Title"] = "Admin Dashboard";

                var students = unitOfWork.Repo<Student>()
                                         .GetAll()
                                         .ToList();

                return View(students);
            }
            else
            {
                // For non-admin authenticated users - show regular dashboard
                ViewData["Title"] = "Dashboard";
                return RedirectToAction( "Profile" ,  "Account");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }
    }
}