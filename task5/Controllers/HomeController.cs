using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Xml.Linq;
using task5.Models;

namespace task5.Controllers
{
    public class HomeController : Controller
    {

            public IActionResult Index()
            {
                return View();
            }


            [HttpGet]
            public IActionResult Register()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Register(string Name, string Email, string Password, string truePassword)
            {
                var name = Request.Form["Name"].ToString();
                var email = Request.Form["Email"].ToString();
                var password = Request.Form["Password"].ToString();
                var confirmPassword = Request.Form["truePassword"].ToString();

                if (password == confirmPassword)
                {
                    TempData["Name"] = name;
                    TempData["Email"] = email;
                    TempData["Password"] = password;

                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.message = "Passwords is incorrect!";
                    return View();
                }
            }


            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }
        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            string regEmail = null;
            string regPassword = null;
            string regName = null;

            if (TempData["Email"] != null)
                regEmail = TempData["Email"].ToString();

            if (TempData["Password"] != null)
                regPassword = TempData["Password"].ToString();

            if (TempData["Name"] != null)
                regName = TempData["Name"].ToString();

            if (Email == regEmail && Password == regPassword)
            {
            //    TempData["Name"] = regName;
            //    TempData["Email"] = regEmail;

                ViewBag.Name = regName;
                ViewBag.Email = regEmail;

                return View("Profile");
            }
            else
            {
                ViewBag.message = "Email or Password is incorrect!";
                return View();
            }
        }



        [HttpGet]
            public IActionResult Profile()
            {
                return View();
            }


            public IActionResult Privacy()
            {
                return View();
            }

            [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
            public IActionResult Error()
            {
                return View(new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }
        }
    }


