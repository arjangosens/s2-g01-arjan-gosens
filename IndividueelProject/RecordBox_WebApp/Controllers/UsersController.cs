using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = nameof(Role.Admin))]
    public class UsersController : Controller
    {
        private readonly UserService _userService;
        private readonly AuthHandler _authHandler;
        private readonly NotificationHandler _notificationHandler;

        public UsersController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
            _authHandler = new AuthHandler(_userService, this);
            _notificationHandler = new NotificationHandler(this);
        }

        public IActionResult Index(UserFilterVM userFilter)
        {
            List<User> users = _userService.GetAll(name: userFilter?.Name, email: userFilter?.Email, role: userFilter?.Role);
            UserOverviewVM userOverviewVM = new()
            {
                Filter = userFilter,
                LoggedInUser = _authHandler.GetLoggedInUserVM()
            };

            foreach (User user in users)
            {
                userOverviewVM.Users.Add(new UserItemVM()
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Role = user.Role,
                    FirstName = user.FirstName,
                    LastName = user.LastName
                });
            }

            return View(userOverviewVM);
        }

        [HttpPost]
        public IActionResult ModifyRole(Guid id, ModifyRoleVM model)
        {
            IActionResult actionResult = RedirectToAction("Index");
            if (!ModelState.IsValid)
            {
                _notificationHandler.ShowErrorToast("Unable to change user role due to invalid data");
            }
            else if (id == _authHandler.GetLoggedInUser()?.UserId)
            {
                _notificationHandler.ShowErrorToast("You cannot change your own role");
            }
            else
            {
                User? user = _userService.GetById(id);

                if (user == null)
                {
                    _notificationHandler.ShowErrorToast("User not found");
                }
                else
                {
                    _userService.UpdateRole(user, (Role)model.SelectedRole!);
                    _notificationHandler.ShowSuccessToast("Role updated");
                }
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl))
            {
                actionResult = Redirect(model.ReturnUrl);
            }

            return actionResult;
        }
    }
}
