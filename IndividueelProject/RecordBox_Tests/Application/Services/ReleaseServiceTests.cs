using NSubstitute;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Common;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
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
        public void GetAll_NoReleases_ReturnsNotFoundFailureResult()
        {
            // Arrange
            ReleaseFilterDto filterDto = new();
            PaginationDto paginationDto = new();
            _releaseDal.GetAll(filterDto, paginationDto).Returns(DataResult<List<ReleaseCollectionItemDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<Release>> result = _releaseService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
        }

        [Test]
        public void GetAll_WithExistingReleases_ReturnsReleases()
        {
            // Arrange
            ReleaseFilterDto filterDto = new();
            PaginationDto paginationDto = new();
            List<ReleaseCollectionItemDto> releaseDtos =
            [
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 1", ReleaseType = ReleaseType.Single },
                new ReleaseCollectionItemDto { ReleaseId = Guid.NewGuid(), Name = "Release 2", ReleaseType = ReleaseType.Album }
            ];

            _releaseDal.GetAll(filterDto, paginationDto).Returns(DataResult<List<ReleaseCollectionItemDto>>.SuccessResult(releaseDtos));

            // Act
            DataResult<List<Release>> result = _releaseService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Has.Count.EqualTo(2));
            });
        }

        [Test]
        public void GetAllPaginationInfo_ReturnsPaginationInfo()
        {
            // Arrange
            ReleaseFilterDto filterDto = new();
            int itemsPerPage = 20;
            _releaseDal.GetAllCount(filterDto).Returns(DataResult<int>.SuccessResult(100));

            // Act
            DataResult<Pagination> result = _releaseService.GetAllPaginationInfo();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!.TotalItems, Is.EqualTo(100));
                Assert.That(result.Data.ItemsPerPage, Is.EqualTo(itemsPerPage));
                Assert.That(result.Data.TotalPages, Is.EqualTo(5));
            });
        }

        [Test]
        public void GetAllPaginationInfo_Failure_ReturnsFailureResult()
        {
            // Arrange
            ReleaseFilterDto filterDto = new();
            _releaseDal.GetAllCount(filterDto).Returns(DataResult<int>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<Pagination> result = _releaseService.GetAllPaginationInfo();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByArtist_WithNoReleases_ReturnsNotFoundFailureResult(bool? isMainArtist)
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            _releaseDal.GetByArtist(artistId, isMainArtist).Returns(DataResult<List<ReleaseCollectionItemDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<Release>> result = _releaseService.GetByArtist(artistId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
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

            _releaseDal.GetByArtist(artistId, isMainArtist).Returns(DataResult<List<ReleaseCollectionItemDto>>.SuccessResult(releaseDtos));

            // Act
            DataResult<List<Release>> result = _releaseService.GetByArtist(artistId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Has.Count.EqualTo(2));
            });
        }

        [Test]
        public void GetById_ReleaseNotFound_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            _releaseDal.GetById(releaseId).Returns(DataResult<ReleaseDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<Release?> result = _releaseService.GetById(releaseId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
        }

        [Test]
        public void GetById_ReleaseFound_ReturnsRelease()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            ReleaseDto releaseDto = new() { ReleaseId = releaseId, Name = "Test release", ReleaseType = ReleaseType.Single };
            _releaseDal.GetById(releaseId).Returns(DataResult<ReleaseDto?>.SuccessResult(releaseDto));

            // Act
            DataResult<Release?> result = _releaseService.GetById(releaseId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Is.Not.Null);
            });
        }

        [Test]
        public void Create_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Guid artistId = Guid.NewGuid();
            _releaseDal.Create(Arg.Any<ReleaseCreationDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.Create(release, artistId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Create_Failed_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Guid artistId = Guid.NewGuid();
            string errorMsg = "Database error";
            _releaseDal.Create(Arg.Any<ReleaseCreationDto>()).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseService.Create(release, artistId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Update_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            _releaseDal.Update(Arg.Any<ReleaseDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.Update(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Update_Failed_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            string errorMsg = "Database error";
            _releaseDal.Update(Arg.Any<ReleaseDto>()).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseService.Update(release);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Delete_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            _releaseDal.Delete(releaseId).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.Delete(releaseId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Delete_Failed_ReturnsFailureResult()
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            string errorMsg = "Database error";
            _releaseDal.Delete(releaseId).Returns(Result.FailureResult(errorMsg));

            // Act
            Result result = _releaseService.Delete(releaseId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AddArtist_NotYetAdded_AddsArtist(bool isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            Guid artistId = Guid.NewGuid();
            _artistDal.GetByRelease(releaseId, null).Returns(DataResult<List<ArtistDto>>.FailureResult(ErrorMessage.NotFound));
            _releaseDal.AddArtist(Arg.Any<ReleaseArtistCreationDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.AddArtist(releaseId, artistId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AddArtist_AlreadyAdded_ReturnsFailureResult(bool isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            Guid artistId = Guid.NewGuid();
            List<ArtistDto> artistDtos =
                [
                new ArtistDto { ArtistId = artistId, Name = "Test artist" }
                ];

            _artistDal.GetByRelease(releaseId, null).Returns(DataResult<List<ArtistDto>>.SuccessResult(artistDtos));

            // Act
            Result result = _releaseService.AddArtist(releaseId, artistId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist is already added to release"));
            });
        }

        [Test]
        public void RemoveArtist_WithMultipleMainArtists_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);
            release.AddMainArtist(new(Guid.NewGuid(), "Test artist 2", null, null));
            _releaseDal.RemoveArtist(release.ReleaseId, artist.ArtistId).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void RemoveArtist_WithSingleMainArtist_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);
            release.AddMainArtist(artist);

            // Act
            Result result = _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Release must have at least one main artist"));
            });
        }

        [Test]
        public void RemoveArtist_WithFeaturedArtist_RemovesArtist()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            release.AddMainArtist(new(Guid.NewGuid(), "Test artist 1", null, null));
            Artist artist = new(Guid.NewGuid(), "Test artist 2", null, null);
            release.AddFeaturedArtist(artist);
            _releaseDal.RemoveArtist(release.ReleaseId, artist.ArtistId).Returns(Result.SuccessResult());

            // Act
            Result result = _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void RemoveArtist_ArtistNotInRelease_ReturnsFailureResult()
        {
            // Arrange
            Release release = new(Guid.NewGuid(), "Test release", ReleaseType.Single);
            Artist artist = new(Guid.NewGuid(), "Test artist", null, null);

            // Act
            Result result = _releaseService.RemoveArtist(release, artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist not found in release"));
            });
        }
    }
}