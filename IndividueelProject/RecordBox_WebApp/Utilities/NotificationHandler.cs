using Microsoft.AspNetCore.Mvc;

namespace RecordBox_WebApp.Utilities
{
    /// <summary>
    /// Provides methods to show toast notifications.
    /// </summary>
    public static class NotificationHandler
    {
        /// <summary>
        /// Shows a success toast notification.
        /// </summary>
        /// <param name="controller">The controller instance.</param>
        /// <param name="message">The message to display in the toast notification.</param>
        public static void ShowSuccessToast(Controller controller, string message)
        {
            controller.TempData["ToastType"] = "success";
            controller.TempData["ToastMessage"] = message;
        }

        /// <summary>
        /// Shows an info toast notification.
        /// </summary>
        /// <param name="controller">The controller instance.</param>
        /// <param name="message">The message to display in the toast notification.</param>
        public static void ShowInfoToast(Controller controller, string message)
        {
            controller.TempData["ToastType"] = "info";
            controller.TempData["ToastMessage"] = message;
        }

        /// <summary>
        /// Shows a warning toast notification.
        /// </summary>
        /// <param name="controller">The controller instance.</param>
        /// <param name="message">The message to display in the toast notification.</param>
        public static void ShowWarningToast(Controller controller, string message)
        {
            controller.TempData["ToastType"] = "warning";
            controller.TempData["ToastMessage"] = message;
        }

        /// <summary>
        /// Shows an error toast notification.
        /// </summary>
        /// <param name="controller">The controller instance.</param>
        /// <param name="message">The message to display in the toast notification.</param>
        public static void ShowErrorToast(Controller controller, string message)
        {
            controller.TempData["ToastType"] = "error";
            controller.TempData["ToastMessage"] = message;
        }
    }
}
