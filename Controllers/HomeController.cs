using System.Diagnostics;
using Lesson12.Models;
using Lesson12.NewFolder.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lesson12.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        public HomeController(IProductService productService) => _productService = productService;

        public IActionResult Index()
        {
            ViewBag.Role = "Admin";
            return View(_productService.GetAll());
        }

        public IActionResult EditUser()
        {
            var user = new User { Id = 1, Name = "Іван", Email = "ivan@example.com" };
            return View(user);
        }
    }
}
