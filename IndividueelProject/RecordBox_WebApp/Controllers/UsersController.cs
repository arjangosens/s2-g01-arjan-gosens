using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = nameof(Role.Admin))]
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
