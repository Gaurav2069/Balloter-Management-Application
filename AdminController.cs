using Microsoft.AspNetCore.Mvc;
using DataAccess.Models;
using DataAccess.Repository;

namespace VISApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IVISRepo _repo;

        public AdminController(IVISRepo repo)
        {
            _repo = repo;
        }

        // GET: Login page
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Index(AdminUser user)
        {
            var validUser = _repo.ValidateUser(user.EmailId, user.Password);
            if (validUser != null)
            {
                HttpContext.Session.SetString("EmailId", validUser.EmailId);
                return RedirectToAction("AddNewCity"); // create Dashboard view later
            }
            ViewBag.Message = "Invalid Email or Password";
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // GET: Add City
        [HttpGet]
        public IActionResult AddNewCity()
        {
            return View();
        }

        // POST: Add City
        [HttpPost]
        public IActionResult AddNewCity(City city)
        {
            if (ModelState.IsValid)
            {
                _repo.AddCity(city);
                ViewBag.Message = "City Added Successfully!";
            }
            return View();
        }
    }
}
