using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public class ReleaseCollectiontemDTO
    {
        public Guid ReleaseId { get; private set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public string? ImageUrl { get; set; }
        public DateOnly? ReleaseDate { get; set; }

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
