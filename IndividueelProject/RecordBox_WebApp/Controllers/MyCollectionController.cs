using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Extensions;
using RecordBox_WebApp.Filters;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.Controllers
{
    [Authorize]
    public class MyCollectionController : Controller
    {
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly AuthHandler _authHandler;
        private readonly NotificationHandler _notificationHandler;
        private readonly ErrorHandler _errorHandler;


        public MyCollectionController(IUserDal userDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IReleaseDal releaseDal)
        {
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _authHandler = new AuthHandler(new UserService(userDal), this);
            _notificationHandler = new NotificationHandler(this);
            _errorHandler = new ErrorHandler(this);
        }

        public IActionResult Index()
        {
            IActionResult actionResult;
            User? loggedInUser = _authHandler.GetLoggedInUser();
            List<CollectionItemVM> collectionItemVMs = [];

            if (loggedInUser == null)
            {
                actionResult = RedirectToAction("ServerError", "Error", new { message = ErrorMessage.NoLoggedInUser });
            }
            else
            {
                DataResult<List<ReleaseVariant>> getCollectionResult = _releaseVariantService.GetByUser(loggedInUser.UserId);

                if (getCollectionResult.IsSuccessWithData())
                {
                    foreach (ReleaseVariant releaseVariant in getCollectionResult.Data!)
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
                }
                else if (getCollectionResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast(getCollectionResult.ErrorMessage ?? ErrorMessage.GenericError);
                }

                CollectionVM collectionVM = new()
                {
                    CollectionItems = collectionItemVMs
                };

                actionResult = View(collectionVM);
            }

            return actionResult;
        }

        [ValidateModelState]
        public IActionResult Add(Guid id)
        {
            IActionResult actionResult;
            User? loggedInUser = _authHandler.GetLoggedInUser();
            DataResult<ReleaseVariant?> releaseVariantResult = _releaseVariantService.GetById(id);

            if (loggedInUser == null)
            {
                actionResult = RedirectToAction("ServerError", "Error", new { message = ErrorMessage.NoLoggedInUser });
            }
            else if (releaseVariantResult.IsSuccessWithData())
            {
                ReleaseVariant releaseVariant = releaseVariantResult.Data!;
                DataResult<bool> checkIfInCollectionResult = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                if (!checkIfInCollectionResult.Success)
                {
                    _notificationHandler.ShowErrorToast(checkIfInCollectionResult.ErrorMessage ?? ErrorMessage.GenericError);
                }
                else if (!checkIfInCollectionResult.Data)
                {
                    _releaseVariantService.AddToCollection(loggedInUser, releaseVariant);
                    _notificationHandler.ShowSuccessToast("Release variant has been added to your collection");
                }
                else
                {
                    _notificationHandler.ShowErrorToast("Release variant is already in your collection");
                }

                actionResult = RedirectToAction("Details", "ReleaseVariants", new { id });
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(releaseVariantResult);
            }

            return actionResult;
        }

        [ValidateModelState]
        public IActionResult Remove(Guid id, string? returnUrl = null)
        {
            IActionResult actionResult;
            User? loggedInUser = _authHandler.GetLoggedInUser();
            DataResult<ReleaseVariant?> releaseVariantResult = _releaseVariantService.GetById(id);

            if (loggedInUser == null)
            {
                actionResult = RedirectToAction("ServerError", "Error", new { message = ErrorMessage.NoLoggedInUser });
            }
            else if (releaseVariantResult.IsSuccessWithData())
            {
                DataResult<List<ReleaseVariant>> getCollectionResult = _releaseVariantService.GetByUser(loggedInUser.UserId);

                if (getCollectionResult.IsSuccessWithData())
                {
                    foreach (ReleaseVariant rv in getCollectionResult.Data!)
                    {
                        if (rv.ReleaseVariantId == id)
                        {
                            loggedInUser.AddToCollection(rv);
                        }
                    }

                    Result removedResult = _releaseVariantService.RemoveFromCollection(loggedInUser, releaseVariantResult.Data!);

                    if (removedResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Release variant has been removed from your collection");
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast(removedResult.ErrorMessage ?? ErrorMessage.GenericError);
                    }

                    actionResult = this.TryRedirectToReturnUrl(returnUrl, RedirectToAction("Details", "ReleaseVariants", new { id }));
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(getCollectionResult);
                }
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(releaseVariantResult);
            }

            return actionResult;
        }
    }
}
