using NSubstitute;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Application.Services
{
    public class ReleaseVariantImageServiceTests
    {
        private IReleaseVariantImageDal _releaseVariantImageDal;
        private ReleaseVariantImageService _releaseVariantImageService;

        [SetUp]
        public void SetUp()
        {
            _releaseVariantImageDal = Substitute.For<IReleaseVariantImageDal>();
            _releaseVariantImageService = new ReleaseVariantImageService(_releaseVariantImageDal);
        }

        [Test]
        public void GetImageData_ValidId_ReturnsImageData()
        {
            // Arrange
            Guid rvImageId = Guid.NewGuid();
            byte[] imageData = [0x00, 0x01, 0x02, 0x03];
            _releaseVariantImageDal.GetImageData(rvImageId).Returns(DataResult<byte[]?>.SuccessResult(imageData));

            // Act
            DataResult<byte[]?> result = _releaseVariantImageService.GetImageData(rvImageId);

            Assert.Multiple(() =>
            {
                // Assert
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.EqualTo(imageData));
            });
        }

        [Test]
        public void GetImageData_NotFound_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Guid rvImageId = Guid.NewGuid();
            _releaseVariantImageDal.GetImageData(rvImageId).Returns(DataResult<byte[]?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<byte[]?> result = _releaseVariantImageService.GetImageData(rvImageId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }

        [Test]
        public void GetInfo_ValidId_ReturnsReleaseVariantImage()
        {
            // Arrange
            Guid rvImageId = Guid.NewGuid();
            ReleaseVariantImage rvImage = new(rvImageId, Guid.NewGuid(), "Image 1", true);

            ReleaseVariantImageInfoDto? rvImageInfoDto = new()
            {
                RvImageId = rvImageId,
                ReleaseVariantId = rvImage.ReleaseVariantId,
                Name = rvImage.Name,
                IsThumbnail = rvImage.IsThumbnail
            };

            _releaseVariantImageDal.GetInfoById(rvImageId).Returns(DataResult<ReleaseVariantImageInfoDto?>.SuccessResult(rvImageInfoDto));

            // Act
            DataResult<ReleaseVariantImage?> result = _releaseVariantImageService.GetInfo(rvImageId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.EqualTo(rvImage));
            });
        }

        [Test]
        public void GetInfo_NotFound_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Guid rvImageId = Guid.NewGuid();
            _releaseVariantImageDal.GetInfoById(rvImageId).Returns(DataResult<ReleaseVariantImageInfoDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<ReleaseVariantImage?> result = _releaseVariantImageService.GetInfo(rvImageId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }
    }
}
