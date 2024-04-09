using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseArtist
{
    public record ReleaseArtistCreationDto
    {
        public required Guid ReleaseId { get; init; }
        public required Guid ArtistId { get; init; }
        public required bool IsMainArtist { get; init; }
    }
}
