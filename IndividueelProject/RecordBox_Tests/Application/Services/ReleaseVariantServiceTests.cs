using NSubstitute;
using NSubstitute.Extensions;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Application.Services
{
    public class ReleaseVariantServiceTests
    {
        private IReleaseVariantDal _releaseVariantDal;
        private IReleaseDal _releaseDal;
        private IReleaseVariantImageDal _releaseVariantImageDal;
        private ReleaseVariantService _releaseVariantService;

        [SetUp]
        public void Setup()
        {
            _releaseVariantDal = Substitute.For<IReleaseVariantDal>();
            _releaseDal = Substitute.For<IReleaseDal>();
            _releaseVariantImageDal = Substitute.For<IReleaseVariantImageDal>();
            _releaseVariantService = new ReleaseVariantService(_releaseVariantDal, _releaseDal, _releaseVariantImageDal);
        }

        [Test]
        public void GetByRelease_NoReleaseVariants_ReturnsEmptyList()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(new List<ReleaseVariantCollectionItemDto>());

            // Act
            List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.That(releaseVariants, Is.Empty);
        }

        [Test]
        public void GetByRelease_ReleaseVariants_ReturnsReleaseVariants()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            List<ReleaseVariantCollectionItemDto> releaseVariantDtos =
            [
                new ReleaseVariantCollectionItemDto { ReleaseVariantId = Guid.NewGuid(), ReleaseId = release.ReleaseId, Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) },
                new ReleaseVariantCollectionItemDto { ReleaseVariantId = Guid.NewGuid(), ReleaseId = release.ReleaseId, Format = ReleaseFormat.CD, Location = "Location 2", ReleaseDate = new DateOnly(2023, 1, 1) }
            ];

            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(releaseVariantDtos);
            _releaseVariantImageDal.GetByReleaseVariantId(default, true).ReturnsForAnyArgs([]);

            // Act
            List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.That(releaseVariants, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(releaseVariants[0].ReleaseVariantId, Is.EqualTo(releaseVariantDtos[0].ReleaseVariantId));
                Assert.That(releaseVariants[0].Release.ReleaseId, Is.EqualTo(releaseVariantDtos[0].ReleaseId));
                Assert.That(releaseVariants[0].Format, Is.EqualTo(releaseVariantDtos[0].Format));
                Assert.That(releaseVariants[0].Location, Is.EqualTo(releaseVariantDtos[0].Location));
                Assert.That(releaseVariants[0].ReleaseDate, Is.EqualTo(releaseVariantDtos[0].ReleaseDate));
                Assert.That(releaseVariants[1].ReleaseVariantId, Is.EqualTo(releaseVariantDtos[1].ReleaseVariantId));
                Assert.That(releaseVariants[1].Release.ReleaseId, Is.EqualTo(releaseVariantDtos[1].ReleaseId));
                Assert.That(releaseVariants[1].Format, Is.EqualTo(releaseVariantDtos[1].Format));
                Assert.That(releaseVariants[1].Location, Is.EqualTo(releaseVariantDtos[1].Location));
                Assert.That(releaseVariants[1].ReleaseDate, Is.EqualTo(releaseVariantDtos[1].ReleaseDate));
            });
        }

        [Test]
        public void GetByRelease_WithReleaseVariantThumbnail_ReturnsReleaseVariantWithThumbnail()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            List<ReleaseVariantCollectionItemDto> releaseVariantDtos =
            [
                new ReleaseVariantCollectionItemDto { ReleaseVariantId = Guid.NewGuid(), ReleaseId = release.ReleaseId, Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) },
            ];

            List<ReleaseVariantImageInfoDto> imageDtos =
            [
                new ReleaseVariantImageInfoDto { RvImageId = Guid.NewGuid(), ReleaseVariantId = releaseVariantDtos[0].ReleaseVariantId, Name = "Thumbnail", IsThumbnail = true },
            ];

            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(releaseVariantDtos);
            _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantDtos[0].ReleaseVariantId, true).Returns(imageDtos);

            // Act
            List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.That(releaseVariants, Has.Count.EqualTo(1));
            Assert.That(releaseVariants[0].Images, Has.Count.EqualTo(1));
            Assert.That(releaseVariants[0].Images[0].RvImageId, Is.EqualTo(imageDtos[0].RvImageId));
        }

        [Test]
        public void GetById_WithExistingReleaseVariant_ReturnsReleaseVariant()
        {
            // Arrange
            ReleaseVariantDto releaseVariantDto = new() { ReleaseVariantId = Guid.NewGuid(), ReleaseId = Guid.NewGuid(), Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) };
            ReleaseDto releaseDto = new() { ReleaseId = releaseVariantDto.ReleaseId, Name = "Test release", ReleaseType = ReleaseType.Single };

            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(releaseVariantDto);
            _releaseDal.GetById(releaseDto.ReleaseId).Returns(releaseDto);

            // Act
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(releaseVariant?.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(releaseVariant?.Release.ReleaseId, Is.EqualTo(releaseVariantDto.ReleaseId));
                Assert.That(releaseVariant?.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(releaseVariant?.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(releaseVariant?.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
            });
        }

        [Test]
        public void GetById_WithExistingReleaseVariantAndIncludeImagesTrue_ReturnsReleaseVariantWithImages()
        {
            // Arrange
            ReleaseVariantDto releaseVariantDto = new() { ReleaseVariantId = Guid.NewGuid(), ReleaseId = Guid.NewGuid(), Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) };
            ReleaseDto releaseDto = new() { ReleaseId = releaseVariantDto.ReleaseId, Name = "Test release", ReleaseType = ReleaseType.Single };

            List<ReleaseVariantImageInfoDto> imageDtos =
            [
                new ReleaseVariantImageInfoDto { RvImageId = Guid.NewGuid(), ReleaseVariantId = releaseVariantDto.ReleaseVariantId, Name = "Image 1", IsThumbnail = true },
                new ReleaseVariantImageInfoDto { RvImageId = Guid.NewGuid(), ReleaseVariantId = releaseVariantDto.ReleaseVariantId, Name = "Image 2", IsThumbnail = false }
            ];

            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(releaseVariantDto);
            _releaseDal.GetById(releaseDto.ReleaseId).Returns(releaseDto);
            _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantDto.ReleaseVariantId).Returns(imageDtos);

            // Act
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId, includeImages: true);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(releaseVariant?.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(releaseVariant?.Release.ReleaseId, Is.EqualTo(releaseVariantDto.ReleaseId));
                Assert.That(releaseVariant?.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(releaseVariant?.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(releaseVariant?.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
                Assert.That(releaseVariant?.Images, Has.Count.EqualTo(2));
                Assert.That(releaseVariant?.Images[0].RvImageId, Is.EqualTo(imageDtos[0].RvImageId));
                Assert.That(releaseVariant?.Images[1].RvImageId, Is.EqualTo(imageDtos[1].RvImageId));
            });
        }

        [Test]
        public void GetById_WithNonExistingReleaseVariant_ReturnsNull()
        {
            // Arrange
            _releaseVariantDal.GetById(default).ReturnsForAnyArgs((ReleaseVariantDto?)null);

            // Act
            ReleaseVariant? releaseVariant = _releaseVariantService.GetById(Guid.NewGuid());

            // Assert
            Assert.That(releaseVariant, Is.Null);
        }

        [Test]
        public void GetById_WithNonExistingRelease_ThrowsException()
        {
            // Arrange
            ReleaseVariantDto releaseVariantDto = new() { ReleaseVariantId = Guid.NewGuid(), ReleaseId = Guid.NewGuid(), Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) };
            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(releaseVariantDto);

            // Act
            TestDelegate act = () => _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Release not found for ReleaseVariant"));
        }

        [Test]
        public void Create_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");

            // Act
            _releaseVariantService.Create(releaseVariant);

            // Assert
            _releaseVariantDal.Received().Create(Arg.Is<ReleaseVariantDto>(rv => rv.ReleaseId == release.ReleaseId && rv.Format == ReleaseFormat.CD && rv.ReleaseDate == new DateOnly(2024, 4, 23) && rv.Location == "Location 1"));
        }

        [Test]
        public void Update_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");

            // Act
            _releaseVariantService.Update(releaseVariant);

            // Assert
            _releaseVariantDal.Received().Update(Arg.Is<ReleaseVariantDto>(rv => rv.ReleaseId == release.ReleaseId && rv.Format == ReleaseFormat.CD && rv.ReleaseDate == new DateOnly(2024, 4, 23) && rv.Location == "Location 1"));
        }

        [Test]
        public void Delete_CallsDal()
        {
            // Arrange
            Guid releaseVariantId = Guid.NewGuid();

            // Act
            _releaseVariantService.Delete(releaseVariantId);

            // Assert
            _releaseVariantDal.Received().Delete(releaseVariantId);
        }

        [Test]
        public void AddImage_WithMismatchingReleaseVariantId_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            TestDelegate act = () => _releaseVariantService.AddImage(releaseVariant, image);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Image does not belong to ReleaseVariant"));
        }

        [Test]
        public void AddImage_WithoutImageData_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);

            // Act
            TestDelegate act = () => _releaseVariantService.AddImage(releaseVariant, image);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Image data cannot be null"));
        }

        [Test]
        public void AddImage_WithValidImage_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            _releaseVariantService.AddImage(releaseVariant, image);

            // Assert
            _releaseVariantImageDal.Received().Create(Arg.Is<ReleaseVariantImageCreationDto>(i => i.ReleaseVariantId == releaseVariant.ReleaseVariantId && i.Name == "Image 1" && i.IsThumbnail == true && i.Data == image.Data));
        }

        [Test]
        public void RemoveImage_WithMismatchingReleaseVariantId_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true);

            // Act
            TestDelegate act = () => _releaseVariantService.RemoveImage(releaseVariant, image);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Image does not belong to ReleaseVariant"));
        }

        [Test]
        public void RemoveImage_WithValidImage_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);

            // Act
            _releaseVariantService.RemoveImage(releaseVariant, image);

            // Assert
            _releaseVariantImageDal.Received().Delete(image.RvImageId);
        }

        [Test]
        public void UpdateImage_WithMismatchingReleaseVariantId_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            TestDelegate act = () => _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Image does not belong to ReleaseVariant"));
        }

        [Test]
        public void UpdateImage_WithoutImageData_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);

            // Act
            TestDelegate act = () => _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            Assert.That(act, Throws.ArgumentException.With.Message.EqualTo("Image data cannot be null"));
        }

        [Test]
        public void UpdateImage_WithValidImage_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            _releaseVariantImageDal.Received().Update(Arg.Is<ReleaseVariantImageUpdateDto>(i => i.RvImageId == image.RvImageId && i.Name == "Image 1" && i.IsThumbnail == true && i.Data == image.Data));
        }
    }
}
