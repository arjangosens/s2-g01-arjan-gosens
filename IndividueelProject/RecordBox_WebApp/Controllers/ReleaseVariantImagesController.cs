using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels.ReleaseVariantImage;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(Role.Moderator)},{nameof(Role.Admin)}")]
    public class ReleaseVariantImagesController : Controller
    {
        private readonly ReleaseVariantImageService _rvImageService;
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly NotificationHandler _notificationHandler;
        private readonly ErrorHandler _errorHandler;

        public ReleaseVariantImagesController(IReleaseDal releaseDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal)
        {
            _rvImageService = new ReleaseVariantImageService(rvImageDal);
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _notificationHandler = new NotificationHandler(this);
            _errorHandler = new ErrorHandler(this);
        }

        [AllowAnonymous]
        public IActionResult ImageData(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<byte[]?> imageResult = _rvImageService.GetImageData(id);

                if (imageResult.Success && imageResult.Data != null)
                {
                    actionResult = File(imageResult.Data, "image/jpeg");
                }
                else
                {
                    actionResult = File("~/img/release-placeholder.jpg", "image/jpeg");
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(id, false);

                if (!getVariantByIdResult.Success || getVariantByIdResult.Data == null)
                {
                    if (getVariantByIdResult.ErrorMessage != ErrorMessage.NotFound)
                    {
                        _notificationHandler.ShowErrorToast(getVariantByIdResult.ErrorMessage ?? ErrorMessage.GenericError);
                    }

                    actionResult = RedirectToAction("PageNotFound", "Error");
                }
                else
                {
                    ModifyReleaseVariantImageVM modifyRvImageVM = new()
                    {
                        Title = "Add image to release variant",
                        ReleaseVariantId = id
                    };

                    actionResult = View("Modify", modifyRvImageVM);
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<ReleaseVariantImage?> getImgInfoResult = _rvImageService.GetInfo(id);

                if (!getImgInfoResult.Success || getImgInfoResult.Data == null)
                {
                    if (getImgInfoResult.ErrorMessage != ErrorMessage.NotFound)
                    {
                        _notificationHandler.ShowErrorToast(getImgInfoResult.ErrorMessage ?? ErrorMessage.GenericError);
                    }

                    actionResult = RedirectToAction("PageNotFound", "Error");
                }
                else
                {
                    ReleaseVariantImage rvImage = getImgInfoResult.Data;
                    DataResult<byte[]?> getImgDataResult = _rvImageService.GetImageData(id);
                    IFormFile? imgData = null;

                    if (getImgDataResult.Success && getImgDataResult.Data != null)
                    {
                        imgData = new FormFile(new MemoryStream(getImgDataResult.Data), 0, getImgDataResult.Data.Length, "ImageData", "image.jpg");
                    }

                    ModifyReleaseVariantImageVM modifyRvImageVM = new()
                    {
                        Title = "Edit image",
                        RvImageId = id,
                        ReleaseVariantId = rvImage.ReleaseVariantId,
                        Name = rvImage.Name,
                        IsThumbnail = rvImage.IsThumbnail,
                        ImageData = imgData
                    };

                    actionResult = View("Modify", modifyRvImageVM);
                }
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVariantImageVM model)
        {
            IActionResult actionResult;
            DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(model.ReleaseVariantId, false);

            if (!getVariantByIdResult.Success || getVariantByIdResult.Data == null)
            {
                actionResult = RedirectToAction("PageNotFound", "Error");
            }
            else if (!ModelState.IsValid)
            {
                actionResult = BadRequest();
            }
            else
            {
                ReleaseVariant releaseVariant = getVariantByIdResult.Data;
                ReleaseVariantImage rvImage;
                byte[]? imgDataByteArray = null;
                if (model.ImageData != null)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        model.ImageData.CopyTo(memoryStream);
                        imgDataByteArray = memoryStream.ToArray();
                    }
                }

                if (model.RvImageId == null && imgDataByteArray != null)
                {
                    Guid rvImageId = Guid.NewGuid();
                    rvImage = new ReleaseVariantImage(rvImageId, model.ReleaseVariantId, model.Name!, model.IsThumbnail)
                    {
                        Data = imgDataByteArray
                    };

                    _releaseVariantService.AddImage(releaseVariant, rvImage);
                    _notificationHandler.ShowSuccessToast("Image added");
                    actionResult = RedirectToAction("Details", "ReleaseVariants", new { id = model.ReleaseVariantId });
                }
                else if (model.RvImageId != null)
                {
                    if (imgDataByteArray == null)
                    {
                        DataResult<byte[]?> getImgDataResult = _rvImageService.GetImageData((Guid)model.RvImageId);
                        if (getImgDataResult.Success && getImgDataResult.Data != null)
                        {
                            imgDataByteArray = getImgDataResult.Data;
                        }
                    }

                    rvImage = new ReleaseVariantImage((Guid)model.RvImageId, model.ReleaseVariantId, model.Name!, model.IsThumbnail)
                    {
                        Data = imgDataByteArray
                    };

                    _releaseVariantService.UpdateImage(releaseVariant, rvImage);
                    _notificationHandler.ShowSuccessToast("Image updated");
                    actionResult = RedirectToAction("Details", "ReleaseVariants", new { id = model.ReleaseVariantId });
                }
                else
                {
                    ModelState.AddModelError("ImageData", "Image is required");
                    actionResult = View("Modify", model);
                }
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<ReleaseVariantImage?> getImgInfoResult = _rvImageService.GetInfo(id);

                if (getImgInfoResult.Success && getImgInfoResult.Data != null)
                {
                    ReleaseVariantImage rvImage = getImgInfoResult.Data;
                    DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(rvImage.ReleaseVariantId, false);

                    if (getVariantByIdResult.Success && getVariantByIdResult.Data != null)
                    {
                        _releaseVariantService.RemoveImage(getVariantByIdResult.Data, rvImage);
                        _notificationHandler.ShowSuccessToast("Image removed");
                        actionResult = RedirectToAction("Details", "ReleaseVariants", new { id = rvImage.ReleaseVariantId });
                    }
                    else
                    {
                        actionResult = _errorHandler.GetErrorActionResult(getVariantByIdResult);
                    }
                }
            }

            return actionResult;
        }
    }
}