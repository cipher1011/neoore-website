using Microsoft.AspNetCore.Mvc;

namespace NeooreWebsite.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Mining & Industrial Training";
            ViewData["Description"] = "Neoore Training Solutions — 100% black female-owned, Level 1 B-BBEE professional training provider in Musina, Limpopo. Lift trucks, cranes, earthmoving equipment, professional driving and safety training.";
            return View();
        }

        public IActionResult About()
        {
            ViewData["Title"] = "About Us";
            ViewData["Description"] = "Learn about Neoore Training Solutions — our vision, mission, values and Level 1 B-BBEE empowerment credentials.";
            return View();
        }

        public IActionResult Training()
        {
            ViewData["Title"] = "Training Services";
            ViewData["Description"] = "Lift trucks operation, cranes safety, earthmoving equipment skills and professional driving courses in Musina, Limpopo.";
            return View();
        }

        public IActionResult Specialisation()
        {
            ViewData["Title"] = "Specialisation";
            ViewData["Description"] = "Health & Safety protocols, mining specific training, electrical & mechanical skills and custom training packages.";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Title"] = "Privacy Policy";
            ViewData["Description"] = "Privacy policy for Neoore Training Solutions — how we handle your information.";
            return View();
        }

        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCode(int code)
        {
            ViewData["StatusCode"] = code;
            Response.StatusCode = code;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}