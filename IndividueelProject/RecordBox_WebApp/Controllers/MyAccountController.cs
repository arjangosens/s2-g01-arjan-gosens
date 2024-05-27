using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.MyAccount;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.Controllers
{
    [Authorize]
    public class MyAccountController : Controller
    {
        private readonly UserService _userService;
        private readonly NotificationHandler _notificationHandler;
        private readonly AuthHandler _authHandler;

        public MyAccountController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(_userService, this);
        }

        [HttpGet]
        public IActionResult Edit()
        {
            IActionResult actionResult = RedirectToAction("Login", "Account");
            LoggedInUserVM? loggedInUser = _authHandler.GetLoggedInUserVM();

            if (loggedInUser != null)
            {
                UpdateMyAccountVM myAccountVM = new()
                {
                    FirstName = loggedInUser.FirstName,
                    LastName = loggedInUser.LastName,
                    Email = loggedInUser.Email
                };

                actionResult = View(myAccountVM);
            }

            return actionResult;
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateMyAccountVM model)
        {
            IActionResult actionResult = View(model);
            User? loggedInUser = _authHandler.GetLoggedInUser();

            if (loggedInUser == null)
            {
                _notificationHandler.ShowErrorToast("User not found");
            }
            else if (ModelState.IsValid)
            {
                if (_userService.Login(loggedInUser.Email, model.CurrentPassword!) != null)
                {
                    User user = new(loggedInUser.UserId, model.FirstName!, model.LastName!, model.Email!, loggedInUser.Role);

                    if ( !String.IsNullOrEmpty(model.NewPassword))
                    {
                        user.Password = model.NewPassword;
                    }

                    _userService.Update(user);
                    await _authHandler.SignOut();
                    await _authHandler.SignIn(user);
                    _notificationHandler.ShowSuccessToast("Account updated");
                    actionResult = RedirectToAction("Edit");
                }
                else
                {
                    ModelState.AddModelError("CurrentPassword", "Invalid password");
                }
            }

            return actionResult;
        }
    }
}
