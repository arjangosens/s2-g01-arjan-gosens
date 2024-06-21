using Microsoft.AspNetCore.Mvc;
using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.Handlers
{
    public class NotificationHandler
    {
        private readonly Controller _controller;

        public NotificationHandler(Controller controller)
        {
            _controller = controller;
        }

        public void ShowSuccessToast(string message)
        {
            _controller.TempData["ToastType"] = "success";
            _controller.TempData["ToastMessage"] = message;
        }

        public void ShowInfoToast(string message)
        {
            _controller.TempData["ToastType"] = "info";
            _controller.TempData["ToastMessage"] = message;
        }

        public void ShowWarningToast(string message)
        {
            _controller.TempData["ToastType"] = "warning";
            _controller.TempData["ToastMessage"] = message;
        }

        public void ShowErrorToast(string? message = null)
        {
            _controller.TempData["ToastType"] = "error";
            _controller.TempData["ToastMessage"] = message ?? ErrorMessage.GenericError;
        }

        public void ShowSuccessOrErrorToast(bool isSuccess, string successMessage, string? errorMessage = null)
        {
            if (isSuccess)
            {
                ShowSuccessToast(successMessage);
            }
            else
            {
                ShowErrorToast(errorMessage ?? ErrorMessage.GenericError);
            }
        }
    }
}
