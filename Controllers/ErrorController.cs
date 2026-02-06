using Microsoft.AspNetCore.Mvc;

namespace QuanLyKhoHangAkg.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View("AccessDenied");
        }
    }
}
