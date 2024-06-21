using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Filters;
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

        [ValidateModelState]
        [AllowAnonymous]
        public IActionResult ImageData(Guid id)
        {
            IActionResult actionResult = File("~/img/release-placeholder.jpg", "image/jpeg");
            DataResult<byte[]?> imageResult = _rvImageService.GetImageData(id);

            if (imageResult.IsSuccessWithData())
            {
                actionResult = File(imageResult.Data!, "image/jpeg");
            }

            return actionResult;
        }

        [ValidateModelState]
        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult;
            DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(id, false);

            if (getVariantByIdResult.IsSuccessWithData())
            {
                ModifyReleaseVariantImageVM modifyRvImageVM = new()
                {
                    Title = "Add image to release variant",
                    ReleaseVariantId = id
                };

                actionResult = View("Modify", modifyRvImageVM);
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(getVariantByIdResult);
            }


            return actionResult;
        }

        [ValidateModelState]
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult;
            DataResult<ReleaseVariantImage?> getImgInfoResult = _rvImageService.GetInfo(id);

            if (getImgInfoResult.IsSuccessWithData())
            {
                ReleaseVariantImage rvImage = getImgInfoResult.Data!;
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
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(getImgInfoResult);
            }

            return actionResult;
        }

        [ValidateModelState]
        [HttpPost]
        public IActionResult Save(ModifyReleaseVariantImageVM model)
        {
            IActionResult actionResult;
            DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(model.ReleaseVariantId, false);

            if (getVariantByIdResult.IsSuccessWithData())
            {
                ReleaseVariant releaseVariant = getVariantByIdResult.Data!;
                ReleaseVariantImage rvImage;
                byte[]? imgDataByteArray = ExtractImageData(model.ImageData);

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
                        if (getImgDataResult.IsSuccessWithData())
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
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(getVariantByIdResult);
            }

            return actionResult;
        }

        [ValidateModelState]
        public IActionResult Delete(Guid id)
        {
            IActionResult actionResult;
            DataResult<ReleaseVariantImage?> getImgInfoResult = _rvImageService.GetInfo(id);

            if (getImgInfoResult.IsSuccessWithData())
            {
                ReleaseVariantImage rvImage = getImgInfoResult.Data!;
                DataResult<ReleaseVariant?> getVariantByIdResult = _releaseVariantService.GetById(rvImage.ReleaseVariantId, false);

                if (getVariantByIdResult.IsSuccessWithData())
                {
                    _releaseVariantService.RemoveImage(getVariantByIdResult.Data!, rvImage);
                    _notificationHandler.ShowSuccessToast("Image removed");
                    actionResult = RedirectToAction("Details", "ReleaseVariants", new { id = rvImage.ReleaseVariantId });
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(getVariantByIdResult);
                }
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(getImgInfoResult);
            }

            return actionResult;
        }

        private static byte[]? ExtractImageData(IFormFile? imgData)
        {
            byte[]? imgDataByteArray = null;
            if (imgData != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    imgData.CopyTo(memoryStream);
                    imgDataByteArray = memoryStream.ToArray();
                }
            }

            return imgDataByteArray;
        }
    }
}