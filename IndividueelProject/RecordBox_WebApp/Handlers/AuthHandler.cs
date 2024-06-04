using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
                DataResult<User?> getUserByIdResult = _userService.GetById(Guid.Parse(userId));
                if (getUserByIdResult.Success)
                {
                    user = getUserByIdResult.Data;
                }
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

        public async Task SignIn(User user)
        {
            List<Claim> claims =
                    [
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                    ];

            ClaimsIdentity claimsIdentity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await _controller.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
        }

        public async Task SignOut()
        {
            await _controller.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
