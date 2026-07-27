using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using Website.Data;
using Website.Models;

namespace Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _dbcontext;
        public HomeController(ApplicationDbContext dbContext)
        {
            _dbcontext = dbContext;
            
           
        }

        [HttpGet]
        public IActionResult Booknow()
        {
            return View();
        }
      
        [HttpPost]
        public IActionResult Booknow(Reservation booknow)
        {
            try
            {
                // Check if ModelState is valid
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                                           .SelectMany(v => v.Errors)
                                           .Select(e => e.ErrorMessage);
                    return Content("ModelState Errors: " + string.Join(", ", errors));
                }

                // Ensure _dbcontext is not null
                if (_dbcontext == null)
                {
                    return Content("Database context is NULL.");
                }

                // Add and save the signing
                _dbcontext.Reservations.Add(booknow);
                _dbcontext.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("Database Error: " + ex.Message);
            }
        }
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signup (Signing signing)
        {
            try
            {
                // Check if ModelState is valid
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                                           .SelectMany(v => v.Errors)
                                           .Select(e => e.ErrorMessage);
                    return Content("ModelState Errors: " + string.Join(", ", errors));
                }

                // Ensure _dbcontext is not null
                if (_dbcontext == null)
                {
                    return Content("Database context is NULL.");
                }

                // Add and save the reservation
                _dbcontext.signings.Add(signing);
                _dbcontext.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("Database Error: " + ex.Message);
            }
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login (Loging loging)
        {
            try
            {
                // Check if ModelState is valid
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                                           .SelectMany(v => v.Errors)
                                           .Select(e => e.ErrorMessage);
                    return Content("ModelState Errors: " + string.Join(", ", errors));
                }

                // Ensure _dbcontext is not null
                if (_dbcontext == null)
                {
                    return Content("Database context is NULL.");
                }

                // Add and save the loging
                _dbcontext.logings.Add(loging);
                _dbcontext.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("Database Error: " + ex.Message);
            }
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Service()
        {
            return View();
        }
        public IActionResult Menu()
        {
            return View();
        }
        public IActionResult Ourteam()
        {
            return View();
        }
        public IActionResult Testimonial()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult Buynow()
        {
            return View();
        }
        public IActionResult PrivacyPolicy()
        {
            return View();
        }
        public IActionResult TermsConditions()
        {
            return View();
        }
        
        public IActionResult Welcome()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
