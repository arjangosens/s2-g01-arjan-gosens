using RecordBox_Domain;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class UserTests
    {
        [Test]
        public void AddToCollection_WithNewReleaseVariant_AddsReleaseVariant()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");

            // Act
            user.AddToCollection(releaseVariant);

            // Assert
            Assert.That(user.CollectedVariants, Has.Member(releaseVariant));
        }

        [Test]
        public void AddToCollection_WithExistingReleaseVariant_ThrowsException()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");
            user.AddToCollection(releaseVariant);

            // Act
            TestDelegate act = () => user.AddToCollection(releaseVariant);
            
            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveFromCollection_WithExistingReleaseVariant_RemovesReleaseVariant()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");
            user.AddToCollection(releaseVariant);

            // Act
            user.RemoveFromCollection(releaseVariant);

            // Assert
            Assert.That(user.CollectedVariants, Has.No.Member(releaseVariant));
        }

        [Test]
        public void RemoveFromCollection_WithNonExistingReleaseVariant_ThrowsException()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");

            // Act
            TestDelegate act = () => user.RemoveFromCollection(releaseVariant);

            // Assert
            Assert.That(act, Throws.InstanceOf<KeyNotFoundException>());
        }

        [Test]
        public void Equals_WithSameUserId_ReturnsTrue()
        {
            // Arrange
            User userA = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            User userB = new(userA.UserId, "Jane", "Doe", "jane.doe@test.com", Role.Member);

            // Act
            bool result = userA.Equals(userB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithSameEmail_ReturnsTrue()
        {
            // Arrange
            User userA = new(Guid.NewGuid(), "John", "Doe", "j.doe@test.com", Role.Member);
            User userB = new(Guid.NewGuid(), "Jane", "Doe", "j.doe@test.com", Role.Member);

            // Act
            bool result = userA.Equals(userB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentUserIdAndEmail_ReturnsFalse()
        {
            // Arrange
            User userA = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            User userB = new(Guid.NewGuid(), "Jane", "Doe", "jane.doe@test.com", Role.Member);

            // Act
            bool result = userA.Equals(userB);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
