using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RecordBox_Application.MapperExtensions
{
    public static class ReleaseMapperExtensions
    {
        public static Release ToDomain(this ReleaseCollectionItemDto releaseDTO)
        {
            Release release = new Release(releaseDTO.ReleaseId, releaseDTO.Name, releaseDTO.ReleaseType)
            {
                ImageUrl = releaseDTO.ImageUrl,
                ReleaseDate = releaseDTO.ReleaseDate
            };
            return release;
        }

        public static Release ToDomain(this ReleaseDto releaseDTO)
        {
            Release release = new Release(releaseDTO.ReleaseId, releaseDTO.Name, releaseDTO.ReleaseType)
            {
                ImageUrl = releaseDTO.ImageUrl,
                Genre = releaseDTO.Genre,
                ReleaseDate = releaseDTO.ReleaseDate,
            };

            foreach (string song in releaseDTO.Songs)
            {
                release.AddSong(song);
            }

            return release;
        }

        public static ReleaseCreationDto ToReleaseCreationDTO(this Release release, Guid artistId)
        {
            string? songs = null;

            if (release.Songs != null)
            {
                songs = string.Join("\n", release.Songs);
            }

            return new ReleaseCreationDto()
            {
                ReleaseId = release.ReleaseId,
                ArtistId = artistId,
                Name = release.Name,
                ReleaseType = release.ReleaseType,
                ReleaseDate = release.ReleaseDate,
                ImageUrl = release.ImageUrl,
                Genre = release.Genre,
                Songs = songs
            };
        }

        public static ReleaseDto ToReleaseDTO(this Release release)
        {
            return new ReleaseDto()
            {
                ReleaseId = release.ReleaseId,
                Name = release.Name,
                ReleaseType = release.ReleaseType,
                ReleaseDate = release.ReleaseDate,
                Genre = release.Genre,
                ImageUrl = release.ImageUrl,
                Songs = release.Songs.ToList()
            };
        }
    }
}
