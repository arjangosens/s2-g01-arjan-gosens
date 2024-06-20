using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_WebApp.ViewModels.ReleaseVariant;
using RecordBox_WebApp.ViewModels.ReleaseVariantImage;
using static System.Net.Mime.MediaTypeNames;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(Role.Moderator)},{nameof(Role.Admin)}")]
    public class ReleaseVariantsController : Controller
    {
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly ReleaseService _releaseService;
        private readonly NotificationHandler _notificationHandler;
        private readonly AuthHandler _authHandler;

        public ReleaseVariantsController(IReleaseVariantDal releaseVariantDal, IReleaseDal releaseDal, IReleaseVariantImageDal rvImageDal, IArtistDal artistDal, IUserDal userDal)
        {
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
        }

        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            User? loggedInUser = _authHandler.GetLoggedInUser();
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            DataResult<ReleaseVariant?> releaseVariantResult = _releaseVariantService.GetById(id, includeImages: true);

            if (releaseVariantResult.IsSuccessWithData())
            {
                ReleaseVariant releaseVariant = releaseVariantResult.Data!;
                DataResult<Release?> getReleaseByIdResult = _releaseService.GetById(releaseVariant.Release.ReleaseId);

                if (getReleaseByIdResult.IsSuccessWithData())
                {
                    Release release = getReleaseByIdResult.Data!;
                    ReleaseItemVM releaseVM = new()
                    {
                        ReleaseId = release.ReleaseId,
                        Name = release.Name,
                        ReleaseType = release.ReleaseType,
                        ReleaseDate = release.ReleaseDate,
                        ImageUrl = release.ImageUrl,

                    };

                    List<ReleaseVariantImageVM> rvImageVMs = GetImageVMsOfReleaseVariant(releaseVariant, out Guid? thumbnailId);

                    bool? isInUserCollection = null;
                    if (loggedInUser != null)
                    {
                        DataResult<bool> isInCollectionResult = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                        if (isInCollectionResult.Success)
                        {
                            isInUserCollection = isInCollectionResult.Data;
                        }
                    }

                    ReleaseVariantDetailVM releaseVariantDetailVM = new()
                    {
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        Release = releaseVM,
                        Format = releaseVariant.Format,
                        ReleaseDate = releaseVariant.ReleaseDate,
                        Location = releaseVariant.Location,
                        Barcode = releaseVariant.Barcode,
                        Notes = releaseVariant.Notes,
                        Color = releaseVariant.Color,
                        Rpm = releaseVariant.Rpm,
                        Is180Gram = releaseVariant.Is180Gram,
                        Images = rvImageVMs,
                        ThumbnailId = thumbnailId,
                        IsInUserCollection = isInUserCollection,
                        LoggedInUser = _authHandler.GetLoggedInUserVM()
                    };

                    actionResult = View(releaseVariantDetailVM);
                }
            }
            else if (releaseVariantResult.ErrorMessage != ErrorMessage.NotFound)
            {
                _notificationHandler.ShowErrorToast(releaseVariantResult.ErrorMessage);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            DataResult<Release?> getReleaseByIdResult = _releaseService.GetById(id);

            if (getReleaseByIdResult.Success && getReleaseByIdResult.Data != null)
            {
                Release release = getReleaseByIdResult.Data;
                ModifyReleaseVariantVM modifyReleaseVariantVM = new()
                {
                    Title = "Create new release variant",
                    ReleaseId = release.ReleaseId,
                    ReleaseName = release.Name
                };

                actionResult = View("Modify", modifyReleaseVariantVM);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(id);


            if (getVariantByIdResult.Success && getVariantByIdResult.Data != null)
            {
                ReleaseVariant releaseVariant = getVariantByIdResult.Data;
                DataResult<Release?> getReleaseByIdResult = _releaseService.GetById(releaseVariant.Release.ReleaseId);

                if (getReleaseByIdResult.Success && getReleaseByIdResult.Data != null)
                {
                    Release release = getReleaseByIdResult.Data;
                    ModifyReleaseVariantVM modifyReleaseVariantVM = new()
                    {
                        Title = "Edit release variant",
                        ReleaseId = release.ReleaseId,
                        ReleaseName = release.Name,
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        Format = releaseVariant.Format,
                        ReleaseDate = releaseVariant.ReleaseDate,
                        Location = releaseVariant.Location,
                        Barcode = releaseVariant.Barcode,
                        Notes = releaseVariant.Notes,
                        Color = releaseVariant.Color,
                        Rpm = releaseVariant.Rpm,
                        Is180Gram = releaseVariant.Is180Gram ?? false
                    };

                    actionResult = View("Modify", modifyReleaseVariantVM);
                }
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVariantVM model)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");

            if (model.Format == ReleaseFormat.LP || model.Format == ReleaseFormat.Single)
            {
                if (model.Rpm == null)
                {
                    ModelState.AddModelError("Rpm", "RPM is required for this format");
                }

                if (model.Color == null)
                {
                    ModelState.AddModelError("Color", "Color is required for this format");
                }
            }

            if (ModelState.IsValid)
            {
                DataResult<Release?> releaseResult = _releaseService.GetById((Guid)model.ReleaseId!);
                if (releaseResult.Success && releaseResult.Data != null)
                {
                    if (model.ReleaseVariantId == null)
                    {
                        ReleaseVariant releaseVariant = new(Guid.NewGuid(), releaseResult.Data, (ReleaseFormat)model.Format!, (DateOnly)model.ReleaseDate!, model.Location!)
                        {
                            Barcode = model.Barcode,
                            Notes = model.Notes,
                            Color = model.Color,
                            Rpm = model.Rpm,
                            Is180Gram = model.Is180Gram
                        };

                        _releaseVariantService.Create(releaseVariant);
                        _notificationHandler.ShowSuccessToast("Release variant created");
                        actionResult = RedirectToAction("Details", new { id = releaseVariant.ReleaseVariantId });
                    }
                    else
                    {
                        ReleaseVariant releaseVariant = new((Guid)model.ReleaseVariantId, releaseResult.Data, (ReleaseFormat)model.Format!, (DateOnly)model.ReleaseDate!, model.Location!)
                        {
                            Barcode = model.Barcode,
                            Notes = model.Notes,
                            Color = model.Color,
                            Rpm = model.Rpm,
                            Is180Gram = model.Is180Gram
                        };

                        _releaseVariantService.Update(releaseVariant);
                        _notificationHandler.ShowSuccessToast("Release variant updated");
                        actionResult = RedirectToAction("Details", new { id = releaseVariant.ReleaseVariantId });
                    }
                }
            }
            else
            {
                actionResult = View("Modify", model);
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(id);


            if (getVariantByIdResult.Success && getVariantByIdResult.Data != null)
            {
                _releaseVariantService.Delete(getVariantByIdResult.Data.ReleaseVariantId);
                _notificationHandler.ShowSuccessToast("Release variant deleted");
                actionResult = RedirectToAction("Details", "Releases", new { id = getVariantByIdResult.Data.Release.ReleaseId });
            }

            return actionResult;
        }

        private static List<ReleaseVariantImageVM> GetImageVMsOfReleaseVariant(ReleaseVariant releaseVariant, out Guid? thumbnailId)
        {
            List<ReleaseVariantImageVM> rvImageVMs = [];
            thumbnailId = null;
            foreach (ReleaseVariantImage rvImage in releaseVariant.Images)
            {
                ReleaseVariantImageVM rvImageVM = new()
                {
                    RvImageId = rvImage.RvImageId,
                    ReleaseVariantId = releaseVariant.ReleaseVariantId,
                    Name = rvImage.Name,
                    IsThumbnail = rvImage.IsThumbnail
                };

                rvImageVMs.Add(rvImageVM);

                if (rvImage.IsThumbnail)
                {
                    thumbnailId = rvImage.RvImageId;
                }
            }

            return rvImageVMs;
        }
    }
}
