using RecordBox_Domain.Enums;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class ReleaseVariantTests
    {
        [Test]
        public void Constructor_SetsProperties()
        {
            // Arrange
            Guid releaseVariantId = Guid.NewGuid();
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseFormat format = ReleaseFormat.LP;
            DateOnly releaseDate = new(2021, 1, 1);
            string location = "Test location";

            // Act
            ReleaseVariant releaseVariant = new(releaseVariantId, release, format, releaseDate, location);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(releaseVariant.ReleaseVariantId, Is.EqualTo(releaseVariantId));
                Assert.That(releaseVariant.Release, Is.EqualTo(release));
                Assert.That(releaseVariant.Format, Is.EqualTo(format));
                Assert.That(releaseVariant.ReleaseDate, Is.EqualTo(releaseDate));
                Assert.That(releaseVariant.Location, Is.EqualTo(location));
            });
        }

        [Test]
        public void AddImage_WithNewImage_AddsImage()
        {
            // Arrange
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), new Release(Guid.NewGuid(), "Test release", ReleaseType.Single), ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Test image", false);

            // Act
            releaseVariant.AddImage(image);

            // Assert
            Assert.That(releaseVariant.Images, Has.Member(image));
        }

        [Test]
        public void AddImage_WithExistingImage_ThrowsException()
        {
            // Arrange
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), new Release(Guid.NewGuid(), "Test release", ReleaseType.Single), ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Test image", false);
            releaseVariant.AddImage(image);

            // Act
            TestDelegate act = () => releaseVariant.AddImage(image);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveImage_WithExistingImage_RemovesImage()
        {
            // Arrange
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), new Release(Guid.NewGuid(), "Test release", ReleaseType.Single), ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Test image", false);
            releaseVariant.AddImage(image);

            // Act
            releaseVariant.RemoveImage(image);

            // Assert
            Assert.That(releaseVariant.Images, Has.No.Member(image));
        }

        [Test]
        public void RemoveImage_WithNonExistingImage_ThrowsException()
        {
            // Arrange
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), new Release(Guid.NewGuid(), "Test release", ReleaseType.Single), ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");
            ReleaseVariantImage image = new(Guid.NewGuid(), releaseVariant.ReleaseVariantId, "Test image", false);

            // Act
            TestDelegate act = () => releaseVariant.RemoveImage(image);

            // Assert
            Assert.That(act, Throws.TypeOf<KeyNotFoundException>());
        }

        [Test]
        public void Equals_WithSameId_ReturnsTrue()
        {
            // Arrange
            ReleaseVariant releaseVariantA = new(Guid.NewGuid(), new Release(Guid.NewGuid(), "Test release A", ReleaseType.Single), ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location A");
            ReleaseVariant releaseVariantB = new(releaseVariantA.ReleaseVariantId, new Release(Guid.NewGuid(), "Test release B", ReleaseType.EP), ReleaseFormat.CD, new DateOnly(2022, 1, 1), "Test location B");

            // Act
            bool result = releaseVariantA.Equals(releaseVariantB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentIdButSameAttributes_ReturnsTrue()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariantA = new(Guid.NewGuid(), release, ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");
            ReleaseVariant releaseVariantB = new(Guid.NewGuid(), release, ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location");

            // Act
            bool result = releaseVariantA.Equals(releaseVariantB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentIdAndDifferentAttributes_ReturnsFalse()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariantA = new(Guid.NewGuid(), release, ReleaseFormat.LP, new DateOnly(2021, 1, 1), "Test location A");
            ReleaseVariant releaseVariantB = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2022, 1, 1), "Test location B");

            // Act
            bool result = releaseVariantA.Equals(releaseVariantB);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
