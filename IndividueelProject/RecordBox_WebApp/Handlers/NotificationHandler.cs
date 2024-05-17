using Microsoft.AspNetCore.Mvc;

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

        public void ShowErrorToast(string message)
        {
            _controller.TempData["ToastType"] = "error";
            _controller.TempData["ToastMessage"] = message;
        }
    }
}
