using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_WebApp.Utilities;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserService _userService;

        public AuthController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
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
                    User user = new(Guid.NewGuid(), model.FirstName!, model.LastName!, model.Email!, model.Password!);
                    _userService.Register(user);
                    NotificationHandler.ShowSuccessToast(this, "User registered");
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
        public IActionResult Login()
        {
            return View(new LoginUserVM());
        }

        [HttpPost]
        public IActionResult Login(LoginUserVM model)
        {
            IActionResult actionResult = View(model);
            User? loggedInUser = null;

            if (ModelState.IsValid)
            {
                loggedInUser = _userService.Login(model.Email!, model.Password!);
            }

            if (loggedInUser != null)
            {
                NotificationHandler.ShowSuccessToast(this, $"Logged in as {loggedInUser.FirstName} {loggedInUser.LastName}");
                actionResult = RedirectToAction("Index", "Artists");
            }
            else
            {
                ModelState.AddModelError("Email", "Invalid email or password");
                ModelState.AddModelError("Password", "Invalid email or password");
            }

            return actionResult;
        }
    }
}
