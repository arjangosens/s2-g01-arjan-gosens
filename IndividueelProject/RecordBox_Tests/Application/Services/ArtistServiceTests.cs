using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_Tests.Mocks;

namespace RecordBox_Tests.Application.Services
{
    public class ArtistServiceTests
    {
        private MockArtistDal _artistDal;
        private ArtistService _artistService;

        [SetUp]
        public void Setup()
        {
            _artistDal = new MockArtistDal();
            _artistService = new ArtistService(_artistDal);
        }

        [Test]
        public void GetAll_NoArtists_ReturnsNotFoundFailureResult()
        {
            // Arrange
            _artistDal.SetResult(nameof(IArtistDal.GetAll), DataResult<List<ArtistDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<Artist>> result = _artistService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetAll)), Is.True);
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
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

            _artistDal.SetResult(nameof(IArtistDal.GetAll), DataResult<List<ArtistDto>>.SuccessResult(artistDtos));

            // Act
            DataResult<List<Artist>> result = _artistService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetAll)), Is.True);
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Has.Count.EqualTo(2));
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

            _artistDal.SetResult(nameof(IArtistDal.GetByRelease), DataResult<List<ArtistDto>>.SuccessResult(artistDtos));

            // Act
            DataResult<List<Artist>> result = _artistService.GetByRelease(releaseId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetByRelease)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.GetByRelease)), Is.EqualTo(new { releaseId, isMainArtist }));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Has.Count.EqualTo(2));
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetByRelease_WithNoArtists_ReturnsNotFoundFailureResult(bool? isMainArtist)
        {
            // Arrange
            Guid releaseId = Guid.NewGuid();
            _artistDal.SetResult(nameof(IArtistDal.GetByRelease), DataResult<List<ArtistDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<Artist>> result = _artistService.GetByRelease(releaseId, isMainArtist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetByRelease)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.GetByRelease)), Is.EqualTo(new { releaseId, isMainArtist }));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
        }

        [Test]
        public void GetById_ArtistNotFound_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            _artistDal.SetResult(nameof(IArtistDal.GetById), DataResult<ArtistDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<Artist?> result = _artistService.GetById(artistId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetById)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.GetById)), Is.EqualTo(artistId));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
                Assert.That(result.Data, Is.Null);
            });
        }

        [Test]
        public void GetById_ArtistFound_ReturnsArtist()
        {
            // Arrange
            Guid artistId = Guid.NewGuid();
            ArtistDto artistDto = new() { ArtistId = artistId, Name = "Artist 1" };
            _artistDal.SetResult(nameof(IArtistDal.GetById), DataResult<ArtistDto?>.SuccessResult(artistDto));

            // Act
            DataResult<Artist?> result = _artistService.GetById(artistId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.GetById)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.GetById)), Is.EqualTo(artistId));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!.ArtistId, Is.EqualTo(artistId));
                Assert.That(result.Data!.Name, Is.EqualTo("Artist 1"));
            });
        }

        [Test]
        public void Create_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            _artistDal.SetResult(nameof(IArtistDal.Create), Result.SuccessResult());

            // Act
            Result result = _artistService.Create(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Create)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.Create)), Is.EqualTo(ArtistMapper.ToArtistDTO(artist)));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Create_Failed_ReturnsFailureResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            string errorMsg = "Database error";
            _artistDal.SetResult(nameof(IArtistDal.Create), Result.FailureResult(errorMsg));

            // Act
            Result result = _artistService.Create(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Create)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.Create)), Is.EqualTo(ArtistMapper.ToArtistDTO(artist)));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Update_Succeeded_ReturnsSuccessResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            _artistDal.SetResult(nameof(IArtistDal.Update), Result.SuccessResult());

            // Act
            Result result = _artistService.Update(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Update)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.Update)), Is.EqualTo(ArtistMapper.ToArtistDTO(artist)));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Update_Failed_ReturnsFailureResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            string errorMsg = "Database error";
            _artistDal.SetResult(nameof(IArtistDal.Update), Result.FailureResult(errorMsg));

            // Act
            Result result = _artistService.Update(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Update)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.Update)), Is.EqualTo(ArtistMapper.ToArtistDTO(artist)));
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMsg));
            });
        }

        [Test]
        public void Delete_ArtistWithoutReleases_DeletesArtist()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            _artistDal.SetResult(nameof(IArtistDal.Delete), Result.SuccessResult());

            // Act
            Result result = _artistService.Delete(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Delete)), Is.True);
                Assert.That(_artistDal.GetParameters(nameof(IArtistDal.Delete)), Is.EqualTo(artist.ArtistId));
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Delete_ArtistWithReleaseAsMainArtist_ReturnsFailureResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            artist.AddReleaseAsMainArtist(new(Guid.NewGuid(), "Release 1", ReleaseType.Single));
            _artistDal.SetResult(nameof(IArtistDal.Delete), Result.FailureResult("Database error"));

            // Act
            Result result = _artistService.Delete(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Delete)), Is.False);
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist cannot be deleted"));
            });
        }

        [Test]
        public void Delete_ArtistWithReleaseAsFeaturedArtist_ReturnsFailureResult()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Artist 1", null, null);
            artist.AddReleaseAsFeaturedArtist(new(Guid.NewGuid(), "Release 1", ReleaseType.Single));
            _artistDal.SetResult(nameof(IArtistDal.Delete), Result.FailureResult("Database error"));

            // Act
            Result result = _artistService.Delete(artist);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_artistDal.IsCalled(nameof(IArtistDal.Delete)), Is.False);
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Artist cannot be deleted"));
            });
        }
    }
}
