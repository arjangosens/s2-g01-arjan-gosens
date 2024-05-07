using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.User;
using System.Security.Claims;

namespace RecordBox_WebApp.Controllers
{
    public class MyCollectionController : Controller
    {
        private readonly UserService _userService;
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly AuthHandler _authHandler;

        public MyCollectionController(IUserDal userDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IReleaseDal releaseDal)
        {
            _userService = new UserService(userDal);
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _authHandler = new AuthHandler(_userService, this);
        }

        [Authorize]
        public IActionResult Index()
        {
            IActionResult actionResult = Unauthorized();
            User? loggedInUser = _authHandler.GetLoggedInUser();
            List<CollectionItemVM> collectionItemVMs = [];

            if (loggedInUser != null)
            {
                List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByUser(loggedInUser.UserId);
                foreach (ReleaseVariant releaseVariant in releaseVariants)
                {
                    CollectionItemVM collectionItemVM = new()
                    {
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        ReleaseName = releaseVariant.Release.Name,
                        Format = releaseVariant.Format,
                        Location = releaseVariant.Location,
                        ReleaseDate = releaseVariant.ReleaseDate
                    };

                    collectionItemVMs.Add(collectionItemVM);
                }

                CollectionVM collectionVM = new()
                {
                    CollectionItems = collectionItemVMs
                };

                actionResult = View(collectionVM);
            }

            return actionResult;
        }
    }
}
