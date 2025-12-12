using Microsoft.AspNetCore.Mvc;

namespace Labs10_11_12.Controllers
{
    public class SessionController : Controller
    {
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("Email", "test@test.com");
            return Content("Session Set");
        }

        public IActionResult GetSession()
        {
            var email = HttpContext.Session.GetString("Email");
            return Content(email ?? "No Session Found");
        }

        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();
            return Content("Session Cleared");
        }
    }
}
