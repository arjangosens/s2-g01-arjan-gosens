using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ReleaseVariantImageMapperExtensionsTests
    {
        [Test]
        public void ToDomain_WithInfoDto_ReturnsReleaseVariantImage()
        {
            // Arrange
            ReleaseVariantImageInfoDto infoDto = new()
            {
                RvImageId = Guid.NewGuid(),
                ReleaseVariantId = Guid.NewGuid(),
                Name = "Test Name",
                IsThumbnail = true
            };

            // Act
            ReleaseVariantImage result = infoDto.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.RvImageId, Is.EqualTo(infoDto.RvImageId));
                Assert.That(result.ReleaseVariantId, Is.EqualTo(infoDto.ReleaseVariantId));
                Assert.That(result.Name, Is.EqualTo(infoDto.Name));
                Assert.That(result.IsThumbnail, Is.EqualTo(infoDto.IsThumbnail));
            });
        }

        [Test]
        public void ToInfoDto_WithReleaseVariantImage_ReturnsReleaseVariantImageInfoDto()
        {
            // Arrange
            ReleaseVariantImage rvImage = new(Guid.NewGuid(), Guid.NewGuid(), "Test Name", true);

            // Act
            ReleaseVariantImageInfoDto result = rvImage.ToInfoDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.RvImageId, Is.EqualTo(rvImage.RvImageId));
                Assert.That(result.ReleaseVariantId, Is.EqualTo(rvImage.ReleaseVariantId));
                Assert.That(result.Name, Is.EqualTo(rvImage.Name));
                Assert.That(result.IsThumbnail, Is.EqualTo(rvImage.IsThumbnail));
            });
        }

        [Test]
        public void ToCreationDto_WithReleaseVariantImageIncludingData_ReturnsReleaseVariantImageCreationDto()
        {
            // Arrange
            ReleaseVariantImage rvImage = new(Guid.NewGuid(), Guid.NewGuid(), "Test Name", true)
            {
                Data = [1, 2, 3, 4, 5]
            };

            // Act
            ReleaseVariantImageCreationDto result = rvImage.ToCreationDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(rvImage.ReleaseVariantId));
                Assert.That(result.Name, Is.EqualTo(rvImage.Name));
                Assert.That(result.IsThumbnail, Is.EqualTo(rvImage.IsThumbnail));
                Assert.That(result.Data, Is.EqualTo(rvImage.Data));
            });
        }

        [Test]
        public void ToCreationDto_WithReleaseVariantImageExcludingData_ThrowsArgumentNullException()
        {
            // Arrange
            ReleaseVariantImage rvImage = new(Guid.NewGuid(), Guid.NewGuid(), "Test Name", true);

            // Act
            TestDelegate testDelegate = () => rvImage.ToCreationDto();

            // Assert
            Assert.That(testDelegate, Throws.ArgumentNullException);
        }

        [Test]
        public void ToUpdateDto_WithReleaseVariantImageIncludingData_ReturnsReleaseVariantImageUpdateDto()
        {
            // Arrange
            ReleaseVariantImage rvImage = new(Guid.NewGuid(), Guid.NewGuid(), "Test Name", true)
            {
                Data = [1, 2, 3, 4, 5]
            };

            // Act
            ReleaseVariantImageUpdateDto result = rvImage.ToUpdateDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.RvImageId, Is.EqualTo(rvImage.RvImageId));
                Assert.That(result.Name, Is.EqualTo(rvImage.Name));
                Assert.That(result.IsThumbnail, Is.EqualTo(rvImage.IsThumbnail));
                Assert.That(result.Data, Is.EqualTo(rvImage.Data));
            });
        }

        [Test]
        public void ToUpdateDto_WithReleaseVariantImageExcludingData_ThrowsArgumentNullException()
        {
            // Arrange
            ReleaseVariantImage rvImage = new(Guid.NewGuid(), Guid.NewGuid(), "Test Name", true);

            // Act
            TestDelegate testDelegate = () => rvImage.ToUpdateDto();

            // Assert
            Assert.That(testDelegate, Throws.ArgumentNullException);
        }
    }
}
