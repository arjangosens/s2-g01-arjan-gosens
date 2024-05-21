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

        public ReleaseVariantImagesController(IReleaseDal releaseDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal)
        {
            _rvImageService = new ReleaseVariantImageService(rvImageDal);
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _notificationHandler = new NotificationHandler(this);
        }

        [AllowAnonymous]
        public IActionResult ImageData(Guid id)
        {
            IActionResult actionResult;
            byte[]? image = _rvImageService.GetImageData(id);

            if (image != null)
            {
                actionResult = File(image, "image/jpeg");
            }
            else
            {
                actionResult = File("~/img/release-placeholder.jpg", "image/jpeg");
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(id, false);
            IActionResult actionResult;

            if (releaseVariant == null)
            {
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

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            ReleaseVariantImage? rvImage = _rvImageService.GetInfo(id);
            IActionResult actionResult;

            if (rvImage == null)
            {
                actionResult = RedirectToAction("PageNotFound", "Error");
            }
            else
            {
                byte[]? imgDataBytes = _rvImageService.GetImageData(id);
                IFormFile? imgData = null;

                if (imgDataBytes != null)
                {
                    imgData = new FormFile(new MemoryStream(imgDataBytes), 0, imgDataBytes.Length, "ImageData", "image.jpg");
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

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVariantImageVM model)
        {
            IActionResult actionResult;
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(model.ReleaseVariantId, false);

            if (releaseVariant == null)
            {
                actionResult = RedirectToAction("PageNotFound", "Error");
            }
            else if (!ModelState.IsValid)
            {
                actionResult = BadRequest();
            }
            else
            {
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
                        imgDataByteArray = _rvImageService.GetImageData((Guid)model.RvImageId);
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
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            ReleaseVariantImage? rvImage = _rvImageService.GetInfo(id);

            if (rvImage != null)
            {
                ReleaseVariant releaseVariant = _releaseVariantService.GetById(rvImage.ReleaseVariantId, false)!;
                _releaseVariantService.RemoveImage(releaseVariant, rvImage);
                _notificationHandler.ShowSuccessToast("Image removed");
                actionResult = RedirectToAction("Details", "ReleaseVariants", new { id = rvImage.ReleaseVariantId });
            }

            return actionResult;
        }
    }
}