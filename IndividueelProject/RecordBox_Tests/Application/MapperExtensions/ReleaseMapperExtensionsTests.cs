using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ReleaseMapperExtensionsTests
    {
        [Test]
        public void ToDomain_WithReleaseCollectionItemDto_ReturnsRelease()
        {
            // Arrange
            ReleaseCollectionItemDto releaseDTO = new()
            {
                ReleaseId = Guid.NewGuid(),
                Name = "Test Release",
                ReleaseType = ReleaseType.Album,
                ImageUrl = "Test Image Url",
                ReleaseDate = DateOnly.FromDateTime(DateTime.Now)
            };

            // Act
            Release result = releaseDTO.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseId, Is.EqualTo(releaseDTO.ReleaseId));
                Assert.That(result.Name, Is.EqualTo(releaseDTO.Name));
                Assert.That(result.ReleaseType, Is.EqualTo(releaseDTO.ReleaseType));
                Assert.That(result.ImageUrl, Is.EqualTo(releaseDTO.ImageUrl));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseDTO.ReleaseDate));
            });
        }

        [Test]
        public void ToDomain_WithReleaseDto_ReturnsRelease()
        {
            // Arrange
            ReleaseDto releaseDTO = new()
            {
                ReleaseId = Guid.NewGuid(),
                Name = "Test Release",
                ReleaseType = ReleaseType.Album,
                ImageUrl = "Test Image Url",
                Genre = "Test Genre",
                ReleaseDate = DateOnly.FromDateTime(DateTime.Now),
                Songs = ["Test Song 1", "Test Song 2"]
            };

            // Act
            Release result = releaseDTO.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseId, Is.EqualTo(releaseDTO.ReleaseId));
                Assert.That(result.Name, Is.EqualTo(releaseDTO.Name));
                Assert.That(result.ReleaseType, Is.EqualTo(releaseDTO.ReleaseType));
                Assert.That(result.ImageUrl, Is.EqualTo(releaseDTO.ImageUrl));
                Assert.That(result.Genre, Is.EqualTo(releaseDTO.Genre));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseDTO.ReleaseDate));
                Assert.That(result.Songs, Is.EquivalentTo(releaseDTO.Songs));
            });
        }

        [Test]
        public void ToReleaseCreationDTO_WithRelease_ReturnsReleaseCreationDto()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "Test Image Url",
                Genre = "Test Genre",
                ReleaseDate = DateOnly.FromDateTime(DateTime.Now)
            };

            release.AddSong("Test Song 1");
            release.AddSong("Test Song 2");

            // Act
            ReleaseCreationDto result = release.ToReleaseCreationDTO(Guid.NewGuid());

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Name, Is.EqualTo(release.Name));
                Assert.That(result.ReleaseType, Is.EqualTo(release.ReleaseType));
                Assert.That(result.ImageUrl, Is.EqualTo(release.ImageUrl));
                Assert.That(result.Genre, Is.EqualTo(release.Genre));
                Assert.That(result.ReleaseDate, Is.EqualTo(release.ReleaseDate));
                Assert.That(result.Songs, Is.EqualTo("Test Song 1\nTest Song 2"));
            });
        }

        [Test]
        public void ToReleaseDTO_WithRelease_ReturnsReleaseDto()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "Test Image Url",
                Genre = "Test Genre",
                ReleaseDate = DateOnly.FromDateTime(DateTime.Now)
            };

            release.AddSong("Test Song 1");
            release.AddSong("Test Song 2");

            // Act
            ReleaseDto result = release.ToReleaseDTO();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Name, Is.EqualTo(release.Name));
                Assert.That(result.ReleaseType, Is.EqualTo(release.ReleaseType));
                Assert.That(result.ImageUrl, Is.EqualTo(release.ImageUrl));
                Assert.That(result.Genre, Is.EqualTo(release.Genre));
                Assert.That(result.ReleaseDate, Is.EqualTo(release.ReleaseDate));
                Assert.That(result.Songs, Is.EquivalentTo(release.Songs));
            });
        }
    }
}
