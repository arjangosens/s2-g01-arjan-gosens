using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseArtist
{
    public class ReleaseArtistCreationDTO
    {
        public Guid ReleaseId { get; set; }
        public Guid ArtistId { get; set; }
        public bool IsMainArtist { get; set; }

        public ReleaseArtistCreationDTO(Guid artistId, Guid releaseId, bool isMainArtist)
        {
            ArtistId = artistId;
            ReleaseId = releaseId;
            IsMainArtist = isMainArtist;
        }
    }
}
