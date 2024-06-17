using Microsoft.AspNetCore.Mvc;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.Handlers
{
    public class ErrorHandler
    {
        private readonly Controller _controller;

        public ErrorHandler(Controller controller)
        {
            _controller = controller;
        }

        public IActionResult GetErrorActionResult<T>(DataResult<T> dataResult)
        {
            IActionResult actionResult;

            if (dataResult.ErrorMessage == ErrorMessage.NotFound)
            {
                actionResult = _controller.RedirectToAction("PageNotFound", "Error");
            }
            else
            {
                actionResult = _controller.RedirectToAction("ServerError", "Error", new { message = dataResult.ErrorMessage });
            }

            return actionResult;
        }

        public IActionResult GetErrorActionResult(Result result)
        {
            IActionResult actionResult;

            if (result.ErrorMessage == ErrorMessage.NotFound)
            {
                actionResult = _controller.RedirectToAction("PageNotFound", "Error");
            }
            else
            {
                actionResult = _controller.RedirectToAction("ServerError", "Error", new { message = result.ErrorMessage });
            }

            return actionResult;
        }


    }
}
