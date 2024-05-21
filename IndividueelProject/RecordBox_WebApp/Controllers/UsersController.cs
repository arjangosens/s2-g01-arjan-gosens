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

        public IActionResult Index()
        {
            List<User> users = _userService.GetAll();
            UserOverviewVM userOverviewVM = new();

            foreach (User user in users)
            {
                userOverviewVM.Users.Add(new UserItemVM() {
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
