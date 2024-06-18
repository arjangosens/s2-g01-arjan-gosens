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
        public void ConstructorWithPassword_SetsAllProperties()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            string firstName = "John";
            string lastName = "Doe";
            string email = "john.doe@test.com";
            Role role = Role.Member;
            string password = "qwerty123";

            // Act
            User user = new(userId, firstName, lastName, email, role, password);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.UserId, Is.EqualTo(userId));
                Assert.That(user.FirstName, Is.EqualTo(firstName));
                Assert.That(user.LastName, Is.EqualTo(lastName));
                Assert.That(user.Email, Is.EqualTo(email));
                Assert.That(user.Role, Is.EqualTo(role));
                Assert.That(user.Password, Is.EqualTo(password));
                Assert.That(user.CollectedVariants, Is.Empty);
            });
        }

        [Test]
        public void ConstructorWithoutPassword_SetsAllProperties()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            string firstName = "John";
            string lastName = "Doe";
            string email = "john.doe@test.com";
            Role role = Role.Member;

            // Act
            User user = new(userId, firstName, lastName, email, role);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.UserId, Is.EqualTo(userId));
                Assert.That(user.FirstName, Is.EqualTo(firstName));
                Assert.That(user.LastName, Is.EqualTo(lastName));
                Assert.That(user.Email, Is.EqualTo(email));
                Assert.That(user.Role, Is.EqualTo(role));
                Assert.That(user.Password, Is.Null);
                Assert.That(user.CollectedVariants, Is.Empty);
            });
        }

        [Test]
        public void AddToCollection_WithNewReleaseVariant_AddsReleaseVariant()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");

            // Act
            Result result = user.AddToCollection(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.CollectedVariants, Has.Member(releaseVariant));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void AddToCollection_WithExistingReleaseVariant_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");
            user.AddToCollection(releaseVariant);

            // Act
            Result result = user.AddToCollection(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.CollectedVariants, Has.Count.EqualTo(1));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Release variant already exists in collected variants"));
            });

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
            Result result = user.RemoveFromCollection(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.CollectedVariants, Has.No.Member(releaseVariant));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void RemoveFromCollection_WithNonExistingReleaseVariant_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 5, 13), "Europe");

            // Act
            Result result = user.RemoveFromCollection(releaseVariant);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.CollectedVariants, Has.No.Member(releaseVariant));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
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
