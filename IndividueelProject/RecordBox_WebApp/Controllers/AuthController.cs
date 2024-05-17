using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.User;
using System.Security.Claims;

namespace RecordBox_WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserService _userService;
        private readonly NotificationHandler _notificationHandler;

        public AuthController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
            _notificationHandler = new NotificationHandler(this);
        }

        [HttpGet]
        public IActionResult Register()
        {
            RegisterUserVM registerUserVM = new();
            return View(registerUserVM);
        }

        [HttpPost]
        public IActionResult Register(RegisterUserVM model)
        {
            IActionResult actionResult = View(model);

            if (ModelState.IsValid)
            {
                if (_userService.GetByEmail(model.Email!) == null)
                {
                    User user = new(Guid.NewGuid(), model.FirstName!, model.LastName!, model.Email!, Role.Member, model.Password!);
                    _userService.Register(user);
                    _notificationHandler.ShowSuccessToast("User registered");
                    actionResult = RedirectToAction("Login", "Auth");
                }
                else
                {
                    ModelState.AddModelError("Email", "Email already exists");
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            LoginUserVM loginUserVM = new()
            {
                ReturnUrl = returnUrl
            };

            if (returnUrl != null)
            {
                _notificationHandler.ShowInfoToast("You must be logged in to do this");
            }

            return View(loginUserVM);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUserVM model)
        {
            IActionResult actionResult = View(model);
            User? loggedInUser = null;

            if (ModelState.IsValid)
            {
                loggedInUser = _userService.Login(model.Email!, model.Password!);
            }

            if (loggedInUser != null)
            {
                List<Claim> claims =
                    [
                    new Claim(ClaimTypes.NameIdentifier, loggedInUser.UserId.ToString()),
                    new Claim(ClaimTypes.Name, $"{loggedInUser.FirstName} {loggedInUser.LastName}"),
                    new Claim(ClaimTypes.Role, loggedInUser.Role.ToString())
                    ];

                ClaimsIdentity claimsIdentity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                _notificationHandler.ShowSuccessToast($"Logged in as {loggedInUser.FirstName} {loggedInUser.LastName}");

                if (!string.IsNullOrEmpty(model.ReturnUrl))
                {
                    actionResult = Redirect(model.ReturnUrl);
                }
                else
                {
                    actionResult = RedirectToAction("Index", "Artists");
                }
            }
            else
            {
                ModelState.AddModelError("Email", "Invalid email or password");
                ModelState.AddModelError("Password", "Invalid email or password");
            }

            return actionResult;
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _notificationHandler.ShowSuccessToast("Logged out");
            return RedirectToAction("Index", "Artists");
        }
    }
}
