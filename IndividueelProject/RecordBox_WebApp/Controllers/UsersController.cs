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
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                UserOverviewVM userOverviewVM = new()
                {
                    Filter = userFilter,
                    LoggedInUser = _authHandler.GetLoggedInUserVM()
                };

                DataResult<List<User>> getAllUsersResult = _userService.GetAll(userFilter?.Name, userFilter?.Email, userFilter?.Role);

                if (getAllUsersResult.Success && getAllUsersResult.Data != null)
                {
                    foreach (User user in getAllUsersResult.Data)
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
                }
                else
                {
                    _notificationHandler.ShowWarningToast(getAllUsersResult.ErrorMessage ?? "No users found");
                }

                actionResult = View(userOverviewVM);
            }

            return actionResult;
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
                DataResult<User?> getUserByIdResult = _userService.GetById(id);

                if (getUserByIdResult.Success && getUserByIdResult.Data != null)
                {
                    User? user = getUserByIdResult.Data;
                    Result updateRoleResult = _userService.UpdateRole(user, (Role)model.SelectedRole!);

                    if (updateRoleResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Role updated");
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast(updateRoleResult.ErrorMessage!);
                    }
                }
                else
                {
                    _notificationHandler.ShowErrorToast(getUserByIdResult.ErrorMessage ?? "User not found");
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
