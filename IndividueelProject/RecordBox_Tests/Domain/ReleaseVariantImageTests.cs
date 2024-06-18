using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class ReleaseVariantImageTests
    {
        [Test]
        public void Constructor_SetsProperties()
        {
            // Arrange
            Guid releaseVariantId = Guid.NewGuid();
            Guid rvImageId = Guid.NewGuid();
            string name = "Test image";
            bool isThumbnail = true;

            // Act
            ReleaseVariantImage image = new(rvImageId, releaseVariantId, name, isThumbnail);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(image.ReleaseVariantId, Is.EqualTo(releaseVariantId));
                Assert.That(image.RvImageId, Is.EqualTo(rvImageId));
                Assert.That(image.Name, Is.EqualTo(name));
                Assert.That(image.IsThumbnail, Is.EqualTo(isThumbnail));
                Assert.That(image.Data, Is.Null);
            });
        }

        [Test]
        public void Equals_WithSameId_ReturnsTrue()
        {
            // Arrange
            ReleaseVariantImage image1 = new(Guid.NewGuid(), Guid.NewGuid(), "Test image A", false);
            ReleaseVariantImage image2 = new(image1.RvImageId, Guid.NewGuid(), "Test image B", false);

            // Act
            bool result = image1.Equals(image2);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentIdButSameAttributes_ReturnsTrue()
        {
            // Arrange
            ReleaseVariantImage image1 = new(Guid.NewGuid(), Guid.NewGuid(), "Test image A", false);
            ReleaseVariantImage image2 = new(Guid.NewGuid(), image1.ReleaseVariantId, image1.Name, false);

            // Act
            bool result = image1.Equals(image2);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentIDAndDifferentAttributes_ReturnsFalse()
        {
            // Arrange
            ReleaseVariantImage image1 = new(Guid.NewGuid(), Guid.NewGuid(), "Test image A", false);
            ReleaseVariantImage image2 = new(Guid.NewGuid(), Guid.NewGuid(), "Test image B", false);

            // Act
            bool result = image1.Equals(image2);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
