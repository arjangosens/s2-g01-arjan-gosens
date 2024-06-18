using RecordBox_Domain.Enums;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class ArtistTests
    {
        [Test]
        public void Constructor_SetsProperties()
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            string name = "Test Artist";
            string description = "Test description";
            string imageUrl = "https://test.com/image.jpg";

            // Act
            Artist artist = new(artistId, name, description, imageUrl);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(artist.ArtistId, Is.EqualTo(artistId));
                Assert.That(artist.Name, Is.EqualTo(name));
                Assert.That(artist.Description, Is.EqualTo(description));
                Assert.That(artist.ImageUrl, Is.EqualTo(imageUrl));
                Assert.That(artist.ReleasesAsMainArtist, Is.Empty);
                Assert.That(artist.ReleasesAsFeaturedArtist, Is.Empty);
            });
        }

        [Test]
        public void CanBeDeleted_WithoutReleases_ReturnsTrue()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);

            // Act
            bool result = artist.CanBeDeleted();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void CanBeDeleted_WithReleaseAsMainArtist_ReturnsFalse()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);
            artist.AddReleaseAsMainArtist(new Release(Guid.NewGuid(), "Test release", ReleaseType.Single));

            // Act
            bool result = artist.CanBeDeleted();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void CanBeDeleted_WithReleaseAsFeaturedArtist_ReturnsFalse()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);
            artist.AddReleaseAsFeaturedArtist(new Release(Guid.NewGuid(), "Test release", ReleaseType.Single));

            // Act
            bool result = artist.CanBeDeleted();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void CanBeDeleted_WithReleasesAsMainAndFeaturedArtist_ReturnsFalse()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);
            artist.AddReleaseAsMainArtist(new Release(Guid.NewGuid(), "Test release A", ReleaseType.Single));
            artist.AddReleaseAsFeaturedArtist(new Release(Guid.NewGuid(), "Test release B", ReleaseType.Album));

            // Act
            bool result = artist.CanBeDeleted();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void AddReleaseAsMainArtist_AddsRelease()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            artist.AddReleaseAsMainArtist(release);

            // Assert
            Assert.That(artist.ReleasesAsMainArtist, Has.Member(release));
        }

        [Test]
        public void AddReleaseAsFeaturedArtist_AddsRelease()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", null, null);
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            artist.AddReleaseAsFeaturedArtist(release);

            // Assert
            Assert.That(artist.ReleasesAsFeaturedArtist, Has.Member(release));
        }

        [Test]
        public void Equals_WithSameId_ReturnsTrue()
        {
            // Arrange
            Artist artistA = new(Guid.NewGuid(), "Test Artist A", null, null);
            Artist artistB = new(artistA.ArtistId, "Test Artist B", null, null);

            // Act
            bool result = artistA.Equals(artistB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentId_ReturnsFalse()
        {
            // Arrange
            Artist artistA = new(Guid.NewGuid(), "Test Artist A", null, null);
            Artist artistB = new(Guid.NewGuid(), "Test Artist A", null, null);

            // Act
            bool result = artistA.Equals(artistB);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
