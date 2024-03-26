using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseCollectiontemDTO
    {
        public Guid ReleaseId { get; init; }
        public string Name { get; init; }
        public ReleaseType ReleaseType { get; init; }
        public string? ImageUrl { get; init; }
        public DateOnly? ReleaseDate { get; init; }

        public ReleaseCollectiontemDTO(Guid releaseId, string name, ReleaseType releaseType)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
        }

        public ReleaseCollectiontemDTO(Guid releaseId, string name, ReleaseType releaseType, string? imageUrl, DateOnly? releaseDate)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
            ImageUrl = imageUrl;
            ReleaseDate = releaseDate;
        }
    }
}
