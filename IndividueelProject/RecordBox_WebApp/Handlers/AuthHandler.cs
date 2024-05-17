using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_WebApp.ViewModels.User;
using System.Security.Claims;

namespace RecordBox_WebApp.Handlers
{
    public class AuthHandler
    {
        private readonly UserService _userService;
        private readonly Controller _controller;

        public AuthHandler(UserService userService, Controller controller)
        {
            _userService = userService;
            _controller = controller;
        }

        public User? GetLoggedInUser()
        {
            User? user = null;
            string? userId = _controller.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId != null)
            {
                user = _userService.GetById(Guid.Parse(userId));
            }

            return user;
        }

        public LoggedInUserVM? GetLoggedInUserVM()
        {
            User? user = GetLoggedInUser();
            LoggedInUserVM? loggedInUserVM = null;

            if (user != null)
            {
                loggedInUserVM = new LoggedInUserVM
                {
                    UserId = user.UserId,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Role = user.Role
                };
            }

            return loggedInUserVM;
        }
    }
}
