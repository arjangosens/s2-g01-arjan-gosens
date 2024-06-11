using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ArtistMapperExtensionsTests
    {
        [Test]
        public void ToDomain_WithArtistDto_ReturnsArtist()
        {
            // Arrange
            ArtistDto artistDto = new()
            {
                ArtistId = Guid.NewGuid(),
                Name = "Test Artist",
                Description = "Test Description",
                ImageUrl = "Test Image Url"
            };

            // Act
            Artist result = artistDto.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ArtistId, Is.EqualTo(artistDto.ArtistId));
                Assert.That(result.Name, Is.EqualTo(artistDto.Name));
                Assert.That(result.Description, Is.EqualTo(artistDto.Description));
                Assert.That(result.ImageUrl, Is.EqualTo(artistDto.ImageUrl));
            });
        }

        [Test]
        public void ToArtistDTO_WithArtist_ReturnsArtistDto()
        {
            // Arrange
            Artist artist = new(Guid.NewGuid(), "Test Artist", "Test Description", "Test Image Url");

            // Act
            ArtistDto result = artist.ToArtistDTO();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.ArtistId, Is.EqualTo(artist.ArtistId));
                Assert.That(result.Name, Is.EqualTo(artist.Name));
                Assert.That(result.Description, Is.EqualTo(artist.Description));
                Assert.That(result.ImageUrl, Is.EqualTo(artist.ImageUrl));
            });
        }
    }
}
