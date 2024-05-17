using NSubstitute;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Tests.Application.Services
{
    public class ReleaseServiceTests
    {
        private IReleaseDal _releaseDal;
        private IArtistDal _artistDal;
        private ReleaseService _releaseService;

        [SetUp]
        public void Setup()
        {
            _releaseDal = Substitute.For<IReleaseDal>();
            _artistDal = Substitute.For<IArtistDal>();
            _releaseService = new ReleaseService(_releaseDal, _artistDal);
        }

        [Test]
        public void GetAll_NoReleases_ReturnsEmptyList()
        {
            // Arrange
            _releaseDal.GetAll().Returns(new List<ReleaseCollectionItemDto>());

            // Act
            List<Release> releases = _releaseService.GetAll();

            // Assert
            Assert.That(releases, Is.Empty);
        }

        [Test]
        public void GetAll_Releases_ReturnsReleases()
        {
            // Arrange
            List<ReleaseCollectionItemDto> releaseDtos =
            [
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 1", ReleaseType = ReleaseType.Single },
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 2", ReleaseType = ReleaseType.Album }
            ];

            _releaseDal.GetAll().Returns(releaseDtos);

            // Act
            List<Release> releases = _releaseService.GetAll();

            // Assert
            Assert.That(releases, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(releases[0].ReleaseId, Is.EqualTo(releaseDtos[0].ReleaseId));
                Assert.That(releases[0].Name, Is.EqualTo(releaseDtos[0].Name));
                Assert.That(releases[0].ReleaseType, Is.EqualTo(releaseDtos[0].ReleaseType));
                Assert.That(releases[1].ReleaseId, Is.EqualTo(releaseDtos[1].ReleaseId));
                Assert.That(releases[1].Name, Is.EqualTo(releaseDtos[1].Name));
                Assert.That(releases[1].ReleaseType, Is.EqualTo(releaseDtos[1].ReleaseType));
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByArtist_WithNoReleases_ReturnsEmptyList(bool? isMainArtist)
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            _releaseDal.GetByArtist(artistId, isMainArtist).Returns(new List<ReleaseCollectionItemDto>());

            // Act
            List<Release> releases = _releaseService.GetByArtist(artistId, isMainArtist);

            // Assert
            Assert.That(releases, Is.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByArtist_WithExistingReleases_ReturnsReleases(bool? isMainArtist)
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            List<ReleaseCollectionItemDto> releaseDtos =
            [
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 1", ReleaseType = ReleaseType.Single },
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 2", ReleaseType = ReleaseType.Album }
            ];

            _releaseDal.GetByArtist(artistId, isMainArtist).Returns(releaseDtos);

            // Act
            List<Release> releases = _releaseService.GetByArtist(artistId, isMainArtist);

            // Assert
            Assert.That(releases, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(releases[0].ReleaseId, Is.EqualTo(releaseDtos[0].ReleaseId));
                Assert.That(releases[0].Name, Is.EqualTo(releaseDtos[0].Name));
                Assert.That(releases[0].ReleaseType, Is.EqualTo(releaseDtos[0].ReleaseType));
                Assert.That(releases[1].ReleaseId, Is.EqualTo(releaseDtos[1].ReleaseId));
                Assert.That(releases[1].Name, Is.EqualTo(releaseDtos[1].Name));
                Assert.That(releases[1].ReleaseType, Is.EqualTo(releaseDtos[1].ReleaseType));
            });
        }

        [Test]
        public void GetById_ReleaseNotFound_ReturnsNull()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            _releaseDal.GetById(releaseId).Returns((ReleaseDto?)null);

            // Act
            Release? release = _releaseService.GetById(releaseId);

            // Assert
            Assert.That(release, Is.Null);
        }

        [Test]
        public void GetById_ReleaseFound_ReturnsRelease()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            ReleaseDto releaseDto = new() { ReleaseId = releaseId, Name = "Test release", ReleaseType = ReleaseType.Single };
            _releaseDal.GetById(releaseId).Returns(releaseDto);

            // Act
            Release? release = _releaseService.GetById(releaseId);

            // Assert
            Assert.That(release, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(release.ReleaseId, Is.EqualTo(releaseDto.ReleaseId));
                Assert.That(release.Name, Is.EqualTo(releaseDto.Name));
                Assert.That(release.ReleaseType, Is.EqualTo(releaseDto.ReleaseType));
            });
        }

        [Test]
        public void Create_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Guid artistId = Guid.NewGuid();

            // Act
            _releaseService.Create(release, artistId);

            // Assert
            _releaseDal.Received().Create(Arg.Is<ReleaseCreationDto>(r => r.ReleaseId == release.ReleaseId && r.Name == release.Name && r.ReleaseType == release.ReleaseType && r.ArtistId == artistId));
        }

        [Test]
        public void Update_CallsDal()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);

            // Act
            _releaseService.Update(release);

            // Assert
            _releaseDal.Received().Update(Arg.Is<ReleaseDto>(r => r.ReleaseId == release.ReleaseId && r.Name == release.Name && r.ReleaseType == release.ReleaseType));
        }

        [Test]
        public void Delete_CallsDal()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();

            // Act
            _releaseService.Delete(releaseId);

            // Assert
            _releaseDal.Received().Delete(releaseId);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AddArtist_NotYetAdded_AddsArtist(bool isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            Guid artistId = Guid.NewGuid();
            _artistDal.GetByRelease(releaseId, null).Returns(new List<ArtistDto>());

            // Act
            _releaseService.AddArtist(releaseId, artistId, isMainArtist);

            // Assert
            _releaseDal.Received().AddArtist(Arg.Is<ReleaseArtistCreationDto>(r => r.ReleaseId == releaseId && r.ArtistId == artistId && r.IsMainArtist == isMainArtist));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AddArtist_AlreadyAdded_ThrowsException(bool isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            Guid artistId = Guid.NewGuid();
            List<ArtistDto> artistDtos =
                [
                new ArtistDto { ArtistId = artistId, Name = "Test artist" }
                ];

            _artistDal.GetByRelease(releaseId, null).Returns(artistDtos);

            // Act
            TestDelegate act = () => _releaseService.AddArtist(releaseId, artistId, isMainArtist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveArtist_WithMultipleMainArtists_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);
            release.AddMainArtist(new(Guid.NewGuid(), "Test artist 2", null, null));

            // Act
            _releaseService.RemoveArtist(release, artist);

            // Assert
            _releaseDal.Received().RemoveArtist(release.ReleaseId, artist.ArtistId);
        }

        [Test]
        public void RemoveArtist_WithSingleMainArtist_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            TestDelegate act = () => _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.That(act, Throws.InvalidOperationException);
        }

        [Test]
        public void RemoveArtist_WithFeaturedArtist_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddMainArtist(new(Guid.NewGuid(), "Test artist 1", null, null));
            Artist artist = new(Guid.NewGuid(), "Test artist 2", null, null);
            
            release.AddFeaturedArtist(artist);

            // Act
            _releaseService.RemoveArtist(release, artist);

            // Assert
            _releaseDal.Received().RemoveArtist(release.ReleaseId, artist.ArtistId);
        }

        [Test]
        public void RemoveArtist_ArtistNotInRelease_ThrowsException()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            TestDelegate act = () => _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.That(act, Throws.TypeOf<KeyNotFoundException>());
        }
    }
}