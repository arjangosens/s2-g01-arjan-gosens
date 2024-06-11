using Microsoft.AspNetCore.Mvc;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Error;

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

        public IActionResult BadRequestError()
        {
            return View("BadRequest");
        }

        public IActionResult ServerError(string? message)
        {
            IActionResult actionResult;
            if (!ModelState.IsValid)
            {
                actionResult = BadRequestError();
            }
            else
            {
                ServerErrorVM serverErrorVM = new()
                {
                    Message = message ?? ErrorMessage.GenericError
                };

                actionResult = View(serverErrorVM);
            }

            return actionResult;
        }
    }
}
