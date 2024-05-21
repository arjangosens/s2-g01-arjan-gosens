using Microsoft.AspNetCore.Mvc;

namespace RecordBox_WebApp.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Forbidden()
        {
            return View();
        }

        public IActionResult PageNotFound()
        {
            return View();
        }
    }
}
