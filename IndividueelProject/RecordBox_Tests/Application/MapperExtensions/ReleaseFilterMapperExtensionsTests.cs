using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_Application.MapperExtensions;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ReleaseFilterMapperExtensionsTests
    {
        [Test]
        public void ToDto_WithReleaseFilter_ReturnsReleaseFilterDto()
        {
            // Arrange
            ReleaseFilter releaseFilter = new()
            {
                Name = "Test",
                ReleaseType = ReleaseType.Album,
                Genre = "Rock",
                ArtistId = Guid.NewGuid(),
                SortField = ReleaseSortField.Name,
                SortOrderAsc = true
            };

            // Act
            ReleaseFilterDto result = releaseFilter.ToDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Name, Is.EqualTo(releaseFilter.Name));
                Assert.That(result.ReleaseType, Is.EqualTo(releaseFilter.ReleaseType));
                Assert.That(result.Genre, Is.EqualTo(releaseFilter.Genre));
                Assert.That(result.ArtistId, Is.EqualTo(releaseFilter.ArtistId));
                Assert.That(result.SortField, Is.EqualTo(releaseFilter.SortField));
                Assert.That(result.SortOrderAsc, Is.EqualTo(releaseFilter.SortOrderAsc));
            });
        }
    }
}
