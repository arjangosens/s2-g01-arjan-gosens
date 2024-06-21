using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ReleaseVariantMapperExtensionsTests
    {
        [Test]
        public void ToDomain_WithReleaseVariantCollectionItemDtoWithoutThumbnail_ReturnsReleaseVariant()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantCollectionItemDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = release.ReleaseId,
                ReleaseVariantId = Guid.NewGuid()
            };

            // Act
            ReleaseVariant result = releaseVariantDto.ToDomain(release, null);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Release.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
                Assert.That(result.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(result.Images, Is.Empty);
            });
        }

        [Test]
        public void ToDomain_WithReleaseVariantCollectionItemDtoWithThumbnail_ReturnsReleaseVariant()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantCollectionItemDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = release.ReleaseId,
                ReleaseVariantId = Guid.NewGuid()
            };

            ReleaseVariantImage rvImage = new(Guid.NewGuid(), releaseVariantDto.ReleaseVariantId, "Thumnbail image", true);

            // Act
            ReleaseVariant result = releaseVariantDto.ToDomain(release, rvImage);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Release.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
                Assert.That(result.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(result.Images, Is.Not.Empty);
            });
        }

        [Test]
        public void ToDomain_WithReleaseVariantCollectionItemDtoWithDifferentReleaseId_ThrowsArgumentException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantCollectionItemDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = Guid.NewGuid(),
                ReleaseVariantId = Guid.NewGuid()
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => releaseVariantDto.ToDomain(release, null));
        }

        [Test]
        public void ToDomain_WithReleaseVariantDtoWithoutImages_ReturnsReleaseVariant()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = release.ReleaseId,
                ReleaseVariantId = Guid.NewGuid()
            };

            // Act
            ReleaseVariant result = releaseVariantDto.ToDomain(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Release.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
                Assert.That(result.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(result.Images, Is.Empty);
            });
        }

        [Test]
        public void ToDomain_WithReleaseVariantDtoWithImages_ReturnsReleaseVariant()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = release.ReleaseId,
                ReleaseVariantId = Guid.NewGuid()
            };

            List<ReleaseVariantImage> images =
            [
                new(Guid.NewGuid(), releaseVariantDto.ReleaseVariantId, "Image 1", true),
                new(Guid.NewGuid(), releaseVariantDto.ReleaseVariantId, "Image 2", false)
            ];

            // Act
            ReleaseVariant result = releaseVariantDto.ToDomain(release, images);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(releaseVariantDto.ReleaseVariantId));
                Assert.That(result.Release.ReleaseId, Is.EqualTo(release.ReleaseId));
                Assert.That(result.Format, Is.EqualTo(releaseVariantDto.Format));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseVariantDto.ReleaseDate));
                Assert.That(result.Location, Is.EqualTo(releaseVariantDto.Location));
                Assert.That(result.Images, Is.Not.Empty);
            });
        }

        [Test]
        public void ToDomain_WithReleaseVariantDtoWithDifferentReleaseId_ThrowsArgumentException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariantDto releaseVariantDto = new()
            {
                Format = ReleaseFormat.CD,
                Location = "Worldwide",
                ReleaseDate = new DateOnly(2021, 1, 1),
                ReleaseId = Guid.NewGuid(),
                ReleaseVariantId = Guid.NewGuid()
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => releaseVariantDto.ToDomain(release));
        }

        [Test]
        public void ToReleaseVariantDto_WithReleaseVariant_ReturnsReleaseVariantDto()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test Release", ReleaseType.Album)
            {
                ImageUrl = "https://placehold.co/600x400/EEE/31343C",
                ReleaseDate = new DateOnly(2021, 1, 1)
            };

            ReleaseVariant releaseVariant = new(Guid.NewGuid(), release, ReleaseFormat.CD, new DateOnly(2021, 1, 1), "Worldwide");

            // Act
            ReleaseVariantDto result = releaseVariant.ToReleaseVariantDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ReleaseVariantId, Is.EqualTo(releaseVariant.ReleaseVariantId));
                Assert.That(result.ReleaseId, Is.EqualTo(releaseVariant.Release.ReleaseId));
                Assert.That(result.Format, Is.EqualTo(releaseVariant.Format));
                Assert.That(result.ReleaseDate, Is.EqualTo(releaseVariant.ReleaseDate));
                Assert.That(result.Location, Is.EqualTo(releaseVariant.Location));
            });
        }
    }
}
