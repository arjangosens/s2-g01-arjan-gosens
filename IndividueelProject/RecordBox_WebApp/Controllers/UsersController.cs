using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = nameof(Role.Admin))]
    public class UsersController : Controller
    {
        private readonly UserService _userService;

        public UsersController(IUserDal userDal)
        {
            _userService = new UserService(userDal);
        }

        public IActionResult Index(UserFilterVM userFilter)
        {
            List<User> users = _userService.GetAll(name: userFilter?.Name, email: userFilter?.Email, role: userFilter?.Role);
            UserOverviewVM userOverviewVM = new()
            {
                Filter = userFilter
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
    }
}
