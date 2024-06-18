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
        public void Constructor_SetsProperties()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            string name = "Test release";
            ReleaseType releaseType = ReleaseType.Single;

            // Act
            Release release = new(releaseId, name, releaseType);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.ReleaseId, Is.EqualTo(releaseId));
                Assert.That(release.Name, Is.EqualTo(name));
                Assert.That(release.ReleaseType, Is.EqualTo(releaseType));
                Assert.That(release.Songs, Is.Empty);
                Assert.That(release.MainArtists, Is.Empty);
                Assert.That(release.FeaturedArtists, Is.Empty);
                Assert.That(release.Variants, Is.Empty);
            });
        }

        [Test]
        public void AddSong_WithUniqueName_AddsSong()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            Result result = release.AddSong("Test song");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.Songs, Has.Member("Test song"));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void AddSong_WithExistingName_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddSong("Test song");

            // Act
            Result result = release.AddSong("Test song");

            // Assert
            Assert.Multiple(() =>
            {

                Assert.That(release.Songs, Has.Count.EqualTo(1));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Song already exists in release"));
            });
        }

        [Test]
        public void RemoveSong_WithExistingSong_RemovesSong()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddSong("Test song");

            // Act
            Result result = release.RemoveSong("Test song");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.Songs, Has.No.Member("Test song"));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void RemoveSong_WithNonExistingSong_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            Result result = release.RemoveSong("Non existing song");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Song not found in release"));
            });
        }

        [Test]
        public void AddMainArtist_WithNewArtist_AddsArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            Result result = release.AddMainArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.MainArtists, Has.Member(artist));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void AddMainArtist_WithExistingMainArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            Result result = release.AddMainArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist already exists in release"));
            });
        }

        [Test]
        public void AddMainArtist_WithExistingFeaturedArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            Result result = release.AddMainArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist already exists in release"));
                Assert.That(release.MainArtists, Has.No.Member(artist));
            });
        }

        [Test]
        public void AddFeaturedArtist_WithNewArtist_AddsArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            Result result = release.AddFeaturedArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.FeaturedArtists, Has.Member(artist));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void AddFeaturedArtist_WithExistingMainArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            Result result = release.AddFeaturedArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist already exists in release"));
                Assert.That(release.FeaturedArtists, Has.No.Member(artist));
            });
        }

        [Test]
        public void AddFeaturedArtist_WithExistingFeaturedArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            Result result = release.AddFeaturedArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist already exists in release"));
            });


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
            Result result = release.RemoveArtist(artistToDelete);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.MainArtists, Has.Count.EqualTo(1));
                Assert.That(release.MainArtists, Has.No.Member(artistToDelete));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void RemoveArtist_WithSingleExistingMainArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            Result result = release.RemoveArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.MainArtists, Has.Count.EqualTo(1));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Release must have at least one main artist"));
            });
        }

        [Test]
        public void RemoveArtist_WithExistingFeaturedArtist_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddFeaturedArtist(artist);

            // Act
            Result result = release.RemoveArtist(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(release.FeaturedArtists, Has.No.Member(artist));
                Assert.That(result.Success, Is.True);
            });
        }

        [Test]
        public void RemoveArtist_WithNonExistingArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            Result result = release.RemoveArtist(new(Guid.NewGuid(), "Non existing artist", null, null));

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist not found in release"));
            });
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
