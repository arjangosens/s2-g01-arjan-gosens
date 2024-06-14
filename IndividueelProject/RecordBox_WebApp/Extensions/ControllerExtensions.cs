using Microsoft.AspNetCore.Mvc;

namespace RecordBox_WebApp.Extensions
{
    public static class ControllerExtensions
    {
        public static IActionResult TryRedirectToReturnUrl(this ControllerBase controller, string? returnUrl, IActionResult fallback)
        {
            IActionResult actionResult = fallback;

            if (!string.IsNullOrEmpty(returnUrl))
            {
                actionResult = controller.Redirect(returnUrl);
            }

            return actionResult;
        }
    }
}
