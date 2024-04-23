using NSubstitute;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Application.Services
{
    public class ArtistServiceTests
    {
        private IArtistDal _artistDal;
        private ArtistService _artistService;

        [SetUp]
        public void Setup()
        {
            _artistDal = Substitute.For<IArtistDal>();
            _artistService = new ArtistService(_artistDal);
        }

        [Test]
        public void GetAll_NoArtists_ReturnsEmptyList()
        {
            // Arrange
            _artistDal.GetAll().Returns(new List<ArtistDto>());

            // Act
            List<Artist> artists = _artistService.GetAll();

            // Assert
            Assert.That(artists, Is.Empty);
        }

        [Test]
        public void GetAll_Artists_ReturnsArtists()
        {
            // Arrange
            List<ArtistDto> artistDtos =
            [
                new ArtistDto { ArtistId = Guid.NewGuid(), Name = "Artist 1" },
                new ArtistDto { ArtistId = Guid.NewGuid(), Name = "Artist 2" }
            ];

            _artistDal.GetAll().Returns(artistDtos);

            // Act
            List<Artist> artists = _artistService.GetAll();

            // Assert
            Assert.That(artists, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(artists[0].ArtistId, Is.EqualTo(artistDtos[0].ArtistId));
                Assert.That(artists[0].Name, Is.EqualTo(artistDtos[0].Name));
                Assert.That(artists[1].ArtistId, Is.EqualTo(artistDtos[1].ArtistId));
                Assert.That(artists[1].Name, Is.EqualTo(artistDtos[1].Name));
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByRelease_WithExistingArtists_ReturnsAllArtists(bool? isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            List<ArtistDto> artistDtos =
            [
                new ArtistDto { ArtistId = Guid.NewGuid(), Name = "Artist 1" },
                new ArtistDto { ArtistId = Guid.NewGuid(), Name = "Artist 2" }
            ];

            _artistDal.GetByRelease(releaseId, isMainArtist).Returns(artistDtos);

            // Act
            List<Artist> artists = _artistService.GetByRelease(releaseId, isMainArtist);

            // Assert
            Assert.That(artists, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(artists[0].ArtistId, Is.EqualTo(artistDtos[0].ArtistId));
                Assert.That(artists[0].Name, Is.EqualTo(artistDtos[0].Name));
                Assert.That(artists[1].ArtistId, Is.EqualTo(artistDtos[1].ArtistId));
                Assert.That(artists[1].Name, Is.EqualTo(artistDtos[1].Name));
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByRelease_WithNoArtists_ReturnsEmptyList(bool? isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            _artistDal.GetByRelease(releaseId, isMainArtist).Returns(new List<ArtistDto>());

            // Act
            List<Artist> artists = _artistService.GetByRelease(releaseId, isMainArtist);

            // Assert
            Assert.That(artists, Is.Empty);
        }

        [Test]
        public void GetById_ArtistNotFound_ReturnsNull()
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            _artistDal.GetById(artistId).Returns((ArtistDto?)null);

            // Act
            Artist? artist = _artistService.GetById(artistId);

            // Assert
            Assert.That(artist, Is.Null);
        }

        [Test]
        public void GetById_ArtistFound_ReturnsArtist()
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            ArtistDto artistDto = new() { ArtistId = artistId, Name = "Artist 1" };
            _artistDal.GetById(artistId).Returns(artistDto);

            // Act
            Artist? artist = _artistService.GetById(artistId);

            // Assert
            Assert.That(artist, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(artist!.ArtistId, Is.EqualTo(artistDto.ArtistId));
                Assert.That(artist!.Name, Is.EqualTo(artistDto.Name));
            });
        }

        [Test]
        public void Create_CallsDal()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);

            // Act
            _artistService.Create(artist);

            // Assert
            _artistDal.Received().Create(Arg.Is<ArtistDto>(a => a.ArtistId == artist.ArtistId && a.Name == artist.Name));
        }

        [Test]
        public void Update_CallsDal()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);

            // Act
            _artistService.Update(artist);

            // Assert
            _artistDal.Received().Update(Arg.Is<ArtistDto>(a => a.ArtistId == artist.ArtistId && a.Name == artist.Name));
        }

        [Test]
        public void Delete_ArtistWithoutReleases_DeletesArtist()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);

            // Act
            _artistService.Delete(artist);

            // Assert
            _artistDal.Received().Delete(artist.ArtistId);
        }

        [Test]
        public void Delete_ArtistWithReleaseAsMainArtist_ThrowsException()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            artist.AddReleaseAsMainArtist(new(Guid.NewGuid(), "Release 1", ReleaseType.Single));

            // Act
            TestDelegate act = () => _artistService.Delete(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void Delete_ArtistWithReleaseAsFeaturedArtist_ThrowsException()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            artist.AddReleaseAsFeaturedArtist(new(Guid.NewGuid(), "Release 1", ReleaseType.Single));

            // Act
            TestDelegate act = () => _artistService.Delete(artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }
    }
}
