using Microsoft.AspNetCore.Mvc;

namespace Labs10_11_12.Controllers
{
    public class CookieController : Controller
    {
        public IActionResult SetCookie()
        {
            Response.Cookies.Append("UserName", "TestUser");
            return Content("Cookie Set");
        }

        public IActionResult GetCookie()
        {
            var value = Request.Cookies["UserName"];
            return Content(value ?? "No Cookie Found");
        }

        public IActionResult DeleteCookie()
        {
            Response.Cookies.Delete("UserName");
            return Content("Cookie Deleted");
        }
    }
}
