using System.Diagnostics;
using Core_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core_Project.Controllers
{
    public class HomeController : Controller
    {
        // Home page ? redirects to Login
        public IActionResult Index()
        {
            return View();
        }

        // Optional Privacy page
        public IActionResult Privacy()
        {
            return View();
        }

        // Error page
        public IActionResult Error()
        {
            return View();
        }
    }
}
