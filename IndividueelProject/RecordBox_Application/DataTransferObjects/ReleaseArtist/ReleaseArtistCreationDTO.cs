using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseArtist
{
    public record ReleaseArtistCreationDTO
    {
        public Guid ReleaseId { get; init; }
        public Guid ArtistId { get; init; }
        public bool IsMainArtist { get; init; }

        public ReleaseArtistCreationDTO(Guid artistId, Guid releaseId, bool isMainArtist)
        {
            ArtistId = artistId;
            ReleaseId = releaseId;
            IsMainArtist = isMainArtist;
        }
    }
}
