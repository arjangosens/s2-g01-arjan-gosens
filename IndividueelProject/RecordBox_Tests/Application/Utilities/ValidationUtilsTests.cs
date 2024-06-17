using FluentValidation.Results;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Application.Utilities
{
    public class ValidationUtilsTests
    {
        [Test]
        public void ValidateUser_WithValidUserAndNoRequiredPassword_ReturnsValidValidationResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUser(user);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateUser_WithNoPasswordWhileRequired_ReturnsInvalidValidationResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUser(user, true);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateUser_WithInvalidUser_ReturnsInvalidValidationResult()
        {
            // Arrange
            User user = new(Guid.Empty, "", "", "asdf", Role.Member);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUser(user);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateUsers_WithValidUsersAndNoRequiredPassword_ReturnsValidValidationResult()
        {
            // Arrange
            List<User> users = [
                new User(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member),
                new User(Guid.NewGuid(), "Jane", "Doe", "jane.doe@test.com", Role.Admin)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUsers(users);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateUsers_WithNoPasswordWhileRequired_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<User> users = [
                new User(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member),
                new User(Guid.NewGuid(), "Jane", "Doe", "jane.doe@test.com", Role.Admin, "qwerty123")
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUsers(users, true);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateUsers_WithInvalidUser_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<User> users = [
                new User(Guid.Empty, "", "", "asdf", Role.Member),
                new User(Guid.NewGuid(), "Jane", "Doe", "jane.doe@test.com", Role.Admin, "qwerty123")
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateUsers(users);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateArtists_WithValidArtists_ReturnsValidValidationResult()
        {
            // Arrange
            List<Artist> artists = [
                new Artist(Guid.NewGuid(), "John Doe", "This is a description", "https://placehold.co/600x400.png"),
                new Artist(Guid.NewGuid(), "Jane Doe", null, null)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateArtists(artists);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateArtists_WithInvalidArtist_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<Artist> artists = [
                new Artist(Guid.Empty, "", "", "not a valid URL"),
                new Artist(Guid.NewGuid(), "Jane Doe", null, null)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateArtists(artists);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateArtists_WithEmptyList_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<Artist> artists = [];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateArtists(artists);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateReleases_WithValidReleases_ReturnsValidValidationResult()
        {
            // Arrange
            List<Release> releases = [
                new Release(Guid.NewGuid(), "Testing the limits", ReleaseType.Album),
                new Release(Guid.NewGuid(), "Testing the limits", ReleaseType.Single)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleases(releases);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateReleases_WithInvalidRelease_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<Release> releases = [
                new Release(Guid.Empty, "", ReleaseType.Album),
                new Release(Guid.NewGuid(), "Testing the limits", ReleaseType.Single)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleases(releases);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateReleases_WithEmptyList_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<Release> releases = [];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleases(releases);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateReleaseVariants_WithValidReleaseVariants_ReturnsValidValidationResult()
        {
            // Arrange
            Release release = new Release(Guid.NewGuid(), "Testing the limits", ReleaseType.Album);
            List<ReleaseVariant> releaseVariants = [
                new ReleaseVariant(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2024, 6, 17), "Worldwide"),
                new ReleaseVariant(Guid.NewGuid(), release, ReleaseFormat.LP, new DateOnly(2024, 6, 17), "Worldwide")
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleaseVariants(releaseVariants);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateReleaseVariants_WithInvalidReleaseVariant_ReturnsInvalidValidationResult()
        {
            // Arrange
            Release release = new Release(Guid.NewGuid(), "Testing the limits", ReleaseType.Album);
            List<ReleaseVariant> releaseVariants = [
                new ReleaseVariant(Guid.Empty, release, ReleaseFormat.CD, new DateOnly(2024, 6, 17), ""),
                new ReleaseVariant(Guid.NewGuid(), release, ReleaseFormat.LP, new DateOnly(2024, 6, 17), "Worldwide")
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleaseVariants(releaseVariants);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateReleaseVariants_WithEmptyList_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<ReleaseVariant> releaseVariants = [];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateReleaseVariants(releaseVariants);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateRVImage_WithValidImage_ReturnsValidValidationResult()
        {
            // Arrange
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Back", false);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImage(image);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateRVImage_WithNoDataWhileRequired_ReturnsInvalidValidationResult()
        {
            // Arrange
            ReleaseVariantImage image = new(Guid.NewGuid(), Guid.NewGuid(), "Front", true);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImage(image, true);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateRVImage_WithInvalidImage_ReturnsInvalidValidationResult()
        {
            // Arrange
            ReleaseVariantImage image = new(Guid.Empty, Guid.Empty, "", false);

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImage(image);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateRVImages_WithValidImages_ReturnsValidValidationResult()
        {
            // Arrange
            List<ReleaseVariantImage> images = [
                new ReleaseVariantImage(Guid.NewGuid(), Guid.NewGuid(), "Front", false),
                new ReleaseVariantImage(Guid.NewGuid(), Guid.NewGuid(), "Back", false)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImages(images);

            // Assert
            Assert.That(validationResult.IsValid, Is.True);
        }

        [Test]
        public void ValidateRVImages_WithNoDataWhileRequired_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<ReleaseVariantImage> images = [
                new ReleaseVariantImage(Guid.NewGuid(), Guid.NewGuid(), "Front", true),
                new ReleaseVariantImage(Guid.NewGuid(), Guid.NewGuid(), "Back", true)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImages(images, true);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateRVImages_WithInvalidImage_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<ReleaseVariantImage> images = [
                new ReleaseVariantImage(Guid.Empty, Guid.Empty, "", false),
                new ReleaseVariantImage(Guid.NewGuid(), Guid.NewGuid(), "Back", false)
                ];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImages(images);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }

        [Test]
        public void ValidateRVImages_WithEmptyList_ReturnsInvalidValidationResult()
        {
            // Arrange
            List<ReleaseVariantImage> images = [];

            // Act
            ValidationResult validationResult = ValidationUtils.ValidateRVImages(images);

            // Assert
            Assert.That(validationResult.IsValid, Is.False);
        }
    }
}
