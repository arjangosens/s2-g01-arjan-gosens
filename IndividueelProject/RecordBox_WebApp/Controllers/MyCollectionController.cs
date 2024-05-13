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
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly AuthHandler _authHandler;
        private readonly NotificationHandler _notificationHandler;

        public MyCollectionController(IUserDal userDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IReleaseDal releaseDal)
        {
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _authHandler = new AuthHandler(new UserService(userDal), this);
            _notificationHandler = new NotificationHandler(this);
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
                    Guid? thumbnailId = null;
                    if (releaseVariant.Images.Count > 0)
                    {
                        thumbnailId = releaseVariant.Images[0].RvImageId;
                    }

                    CollectionItemVM collectionItemVM = new()
                    {
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        ReleaseName = releaseVariant.Release.Name,
                        Format = releaseVariant.Format,
                        Location = releaseVariant.Location,
                        ReleaseDate = releaseVariant.ReleaseDate,
                        ThumbnailId = thumbnailId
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

        [Authorize]
        public IActionResult Add(Guid id)
        {
            IActionResult actionResult = Unauthorized();
            User? loggedInUser = _authHandler.GetLoggedInUser();
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(id);

            if (loggedInUser != null && releaseVariant != null)
            {
                bool isAlreadyInCollection = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                if (!isAlreadyInCollection)
                {
                    _releaseVariantService.AddToCollection(loggedInUser, releaseVariant);
                    _notificationHandler.ShowSuccessToast("Release variant has been added to your collection");
                } else
                {
                    _notificationHandler.ShowErrorToast("Release variant is already in your collection");
                }
                actionResult = RedirectToAction("Details", "ReleaseVariants", new { id });

            }

            return actionResult;
        }

        [Authorize]
        public IActionResult Remove(Guid id, string? returnUrl = null)
        {
            IActionResult actionResult = Unauthorized();
            User? loggedInUser = _authHandler.GetLoggedInUser();
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(id);
            

            if (loggedInUser != null && releaseVariant != null)
            {
                List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByUser(loggedInUser.UserId);
                foreach(ReleaseVariant rv in releaseVariants)
                {
                    if (rv.ReleaseVariantId == id)
                    {
                        loggedInUser.AddToCollection(rv);
                    }
                }

                _releaseVariantService.RemoveFromCollection(loggedInUser, releaseVariant);
                _notificationHandler.ShowSuccessToast("Release variant has been removed to your collection");

                if (returnUrl != null)
                {
                    actionResult = Redirect(returnUrl);
                }
                else
                {
                    actionResult = RedirectToAction("Details", "ReleaseVariants", new { id });
                }
            }

            return actionResult;
        }
    }
}
