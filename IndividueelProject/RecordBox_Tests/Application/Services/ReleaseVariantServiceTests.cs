using NSubstitute;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Enums;
using RecordBox_Domain.Entities;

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
        public void GetByRelease_NoReleaseVariants_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(DataResult<List<ReleaseVariantCollectionItemDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<ReleaseVariant>> result = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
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

            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(DataResult<List<ReleaseVariantCollectionItemDto>>.SuccessResult(releaseVariantDtos));
            _releaseVariantImageDal.GetByReleaseVariantId(Guid.Empty, true).ReturnsForAnyArgs(DataResult<List<ReleaseVariantImageInfoDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<ReleaseVariant>> result = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Has.Count.EqualTo(2));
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

            _releaseVariantDal.GetByRelease(release.ReleaseId).Returns(DataResult<List<ReleaseVariantCollectionItemDto>>.SuccessResult(releaseVariantDtos));
            _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantDtos[0].ReleaseVariantId, true).Returns(DataResult<List<ReleaseVariantImageInfoDto>>.SuccessResult(imageDtos));

            // Act
            DataResult<List<ReleaseVariant>> result = _releaseVariantService.GetByRelease(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Has.Count.EqualTo(1));
                Assert.That(result.Data![0].Images, Has.Count.EqualTo(1));
                Assert.That(result.Data![0].Images[0].RvImageId, Is.EqualTo(imageDtos[0].RvImageId));
            });
        }

        [Test]
        public void GetById_WithExistingReleaseVariant_ReturnsReleaseVariant()
        {
            // Arrange
            ReleaseVariantDto releaseVariantDto = new() { ReleaseVariantId = Guid.NewGuid(), ReleaseId = Guid.NewGuid(), Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) };
            ReleaseDto releaseDto = new() { ReleaseId = releaseVariantDto.ReleaseId, Name = "Test release", ReleaseType = ReleaseType.Single };

            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(DataResult<ReleaseVariantDto?>.SuccessResult(releaseVariantDto));
            _releaseDal.GetById(releaseDto.ReleaseId).Returns(DataResult<ReleaseDto?>.SuccessResult(releaseDto));

            // Act
            DataResult<ReleaseVariant?> result = _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data?.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Data?.Release.ReleaseId, Is.EqualTo(releaseVariantDto.ReleaseId));
                Assert.That(result.Data?.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(result.Data?.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(result.Data?.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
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

            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(DataResult<ReleaseVariantDto?>.SuccessResult(releaseVariantDto));
            _releaseDal.GetById(releaseDto.ReleaseId).Returns(DataResult<ReleaseDto?>.SuccessResult(releaseDto));
            _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantDto.ReleaseVariantId).Returns(DataResult<List<ReleaseVariantImageInfoDto>>.SuccessResult(imageDtos));

            // Act
            DataResult<ReleaseVariant?> result = _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId, includeImages: true);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data?.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Data?.Images, Has.Count.EqualTo(2));
            });
        }

        [Test]
        public void GetById_WithNonExistingReleaseVariant_ReturnsNotFoundFailureResult()
        {
            // Arrange
            _releaseVariantDal.GetById(Guid.Empty).ReturnsForAnyArgs(DataResult<ReleaseVariantDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<ReleaseVariant?> result = _releaseVariantService.GetById(Guid.Empty);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }

        [Test]
        public void GetById_WithNonExistingRelease_ReturnsFailureResult()
        {
            // Arrange
            ReleaseVariantDto releaseVariantDto = new() { ReleaseVariantId = Guid.NewGuid(), ReleaseId = Guid.NewGuid(), Format = ReleaseFormat.CD, Location = "Location 1", ReleaseDate = new DateOnly(2024, 4, 23) };

            _releaseVariantDal.GetById(releaseVariantDto.ReleaseVariantId).Returns(DataResult<ReleaseVariantDto?>.SuccessResult(releaseVariantDto));
            _releaseDal.GetById(releaseVariantDto.ReleaseId).Returns(DataResult<ReleaseDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<ReleaseVariant?> result = _releaseVariantService.GetById(releaseVariantDto.ReleaseVariantId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Release not found for ReleaseVariant"));
            });
        }

        [Test]
        public void Create_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");

            _releaseVariantDal.Create(Arg.Any<ReleaseVariantDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.Create(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Create_Failed_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            string errorMsg = "Database error";

            _releaseVariantDal.Create(Arg.Any<ReleaseVariantDto>()).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseVariantService.Create(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Update_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");

            _releaseVariantDal.Update(Arg.Any<ReleaseVariantDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.Update(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Update_Failed_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            string errorMsg = "Database error";

            _releaseVariantDal.Update(Arg.Any<ReleaseVariantDto>()).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseVariantService.Update(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Delete_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Guid releaseVariantId = Guid.NewGuid();

            _releaseVariantDal.Delete(releaseVariantId).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.Delete(releaseVariantId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Delete_Failed_ReturnsFailureResult()
        {
            // Arrange
            Guid releaseVariantId = Guid.NewGuid();
            string errorMsg = "Database error";

            _releaseVariantDal.Delete(releaseVariantId).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseVariantService.Delete(releaseVariantId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void AddImage_WithMismatchingReleaseVariantId_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            Result result = _releaseVariantService.AddImage(releaseVariant, image);


            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Image does not belong to ReleaseVariant"));
            });
        }

        [Test]
        public void AddImage_WithoutImageData_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);

            // Act
            Result result = _releaseVariantService.AddImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Image data cannot be null"));
            });
        }

        [Test]
        public void AddImage_WithValidImage_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };
            _releaseVariantImageDal.Create(Arg.Any<ReleaseVariantImageCreationDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.AddImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void RemoveImage_WithMismatchingReleaseVariantId_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true);

            // Act
            Result result = _releaseVariantService.RemoveImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Image does not belong to ReleaseVariant"));
            });
        }

        [Test]
        public void RemoveImage_WithValidImage_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);
            _releaseVariantImageDal.Delete(image.RvImageId).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.RemoveImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void UpdateImage_WithMismatchingReleaseVariantId_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };

            // Act
            Result result = _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Image does not belong to ReleaseVariant"));
            });
        }

        [Test]
        public void UpdateImage_WithoutImageData_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true);

            // Act
            Result result = _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Image data cannot be null"));
            });
        }

        [Test]
        public void UpdateImage_WithValidImage_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 4, 23), "Location 1");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Image 1", true) { Data = [0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20] };
            _releaseVariantImageDal.Update(Arg.Any<ReleaseVariantImageUpdateDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseVariantService.UpdateImage(releaseVariant, image);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }
    }
}
