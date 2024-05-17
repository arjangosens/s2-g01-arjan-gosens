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
    public class ReleaseTests
    {
        [Test]
        public void AddSong_WithUniqueName_AddsSong()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            release.AddSong("Test song");

            // Assert
            Assert.That(release.Songs, Has.Member("Test song"));
        }

        [Test]
        public void AddSong_WithExistingName_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddSong("Test song");

            // Act
            TestDelegate act = () => release.AddSong("Test song");

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveSong_WithExistingSong_RemovesSong()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddSong("Test song");

            // Act
            release.RemoveSong("Test song");

            // Assert
            Assert.That(release.Songs, Has.No.Member("Test song"));
        }

        [Test]
        public void RemoveSong_WithNonExistingSong_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            TestDelegate act = () => release.RemoveSong("Non existing song");

            // Assert
            Assert.That(act, Throws.TypeOf<KeyNotFoundException>());
        }

        [Test]
        public void AddMainArtist_WithNewArtist_AddsArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            release.AddMainArtist(artist);

            // Assert
            Assert.That(release.MainArtists, Has.Member(artist));
        }

        [Test]
        public void AddMainArtist_WithExistingMainArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            TestDelegate act = () => release.AddMainArtist(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void AddMainArtist_WithExistingFeaturedArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            TestDelegate act = () => release.AddMainArtist(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void AddFeaturedArtist_WithNewArtist_AddsArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            release.AddFeaturedArtist(artist);

            // Assert
            Assert.That(release.FeaturedArtists, Has.Member(artist));
        }

        [Test]
        public void AddFeaturedArtist_WithExistingMainArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            TestDelegate act = () => release.AddFeaturedArtist(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void AddFeaturedArtist_WithExistingFeaturedArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            TestDelegate act = () => release.AddFeaturedArtist(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveArtist_WithMultipleExistingMainArtists_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artistToDelete = new(Guid.NewGuid(), "Test artist A", null, null);
            release.AddMainArtist(new Artist(Guid.NewGuid(), "Test artist B", null, null));
            release.AddMainArtist(artistToDelete);

            // Act
            release.RemoveArtist(artistToDelete);

            // Assert
            Assert.That(release.MainArtists, Has.No.Member(artistToDelete));
        }

        [Test]
        public void RemoveArtist_WithSingleExistingMainArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            TestDelegate act = () => release.RemoveArtist(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveArtist_WithExistingFeaturedArtist_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            release.RemoveArtist(artist);

            // Assert
            Assert.That(release.FeaturedArtists, Has.No.Member(artist));
        }

        [Test]
        public void RemoveArtist_WithNonExistingArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            TestDelegate act = () => release.RemoveArtist(new(Guid.NewGuid(), "Non existing artist", null, null));

            // Assert
            Assert.That(act, Throws.TypeOf<KeyNotFoundException>());
        }

        [Test]
        public void Equals_WithSameId_ReturnsTrue()
        {
            // Arrange
            Release releaseA = new(Guid.NewGuid(), "Test release A", ReleaseType.Single);
            Release releaseB = new(releaseA.ReleaseId, "Test release B", ReleaseType.Album);

            // Act
            bool result = releaseA.Equals(releaseB);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Equals_WithDifferentId_ReturnsFalse()
        {
            // Arrange
            Release releaseA = new(Guid.NewGuid(), "Test release A", ReleaseType.Single);
            Release releaseB = new(Guid.NewGuid(), "Test release A", ReleaseType.Single);

            // Act
            bool result = releaseA.Equals(releaseB);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
