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
        private readonly AuthHandler _authHandler;

        public AuthController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(_userService, this);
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
                DataResult<User?> existingUserResult = _userService.GetByEmail(model.Email!);
                if (existingUserResult.Data == null)
                {
                    User user = new(Guid.NewGuid(), model.FirstName!, model.LastName!, model.Email!, Role.Member, model.Password!);
                    Result registerResult = _userService.Register(user);

                    if (registerResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("User registered");
                        actionResult = RedirectToAction("Login", "Auth");
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"unable to register user: {registerResult.ErrorMessage ?? "Something went wrong"}");
                    }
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
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                LoginUserVM loginUserVM = new()
                {
                    ReturnUrl = returnUrl
                };

                if (returnUrl != null)
                {
                    _notificationHandler.ShowInfoToast("You must be logged in to do this");
                }

                actionResult = View(loginUserVM);
            }

            return actionResult;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUserVM model)
        {
            IActionResult actionResult = View(model);
            User? loggedInUser = null;

            if (ModelState.IsValid)
            {
                DataResult<User?> loginResult = _userService.Login(model.Email!, model.Password!);

                if (loginResult.Success)
                {
                    loggedInUser = loginResult.Data;
                }
                else
                {
                    _notificationHandler.ShowErrorToast($"Unable to log in: {loginResult.ErrorMessage ?? "Something went wrong"}");
                }
            }

            if (loggedInUser != null)
            {
                await _authHandler.SignIn(loggedInUser);
                _notificationHandler.ShowSuccessToast($"Logged in as {loggedInUser.FirstName} {loggedInUser.LastName}");

                if (!string.IsNullOrEmpty(model.ReturnUrl))
                {
                    actionResult = Redirect(model.ReturnUrl);
                }
                else
                {
                    actionResult = RedirectToAction("Index", "Releases");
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
            await _authHandler.SignOut();
            _notificationHandler.ShowSuccessToast("Logged out");
            return RedirectToAction("Index", "Artists");
        }
    }
}
