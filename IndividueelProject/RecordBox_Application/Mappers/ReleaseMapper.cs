using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RecordBox_Application.Mappers
{
    public static class ReleaseMapper
    {
        public static Release ToDomain(ReleaseCollectiontemDTO releaseDTO)
        {
            Release release = new Release(releaseDTO.ReleaseId, releaseDTO.Name, releaseDTO.ReleaseType)
            {
                ImageUrl = releaseDTO.ImageUrl,
                ReleaseDate = releaseDTO.ReleaseDate
            };
            return release;
        }

        public static Release ToDomain(ReleaseDTO releaseDTO)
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

        public static ReleaseCreationDTO ToReleaseCreationDTO(Release release, Guid artistId)
        {
            string? songs = null;

            if (release.Songs != null)
            {
                songs = string.Join("\n", release.Songs);
            }

            return new ReleaseCreationDTO(release.ReleaseId, artistId, release.Name, release.ReleaseType, release.ReleaseDate, release.ImageUrl, release.Genre, songs);
        }

        public static ReleaseDTO ToReleaseDTO(Release release)
        {
            return new ReleaseDTO(release.ReleaseId, release.Name, release.ReleaseType)
            {
                ReleaseDate = release.ReleaseDate,
                Genre = release.Genre,
                ImageUrl = release.ImageUrl,
                Songs = release.Songs.ToList()
            };
        }
    }
}
