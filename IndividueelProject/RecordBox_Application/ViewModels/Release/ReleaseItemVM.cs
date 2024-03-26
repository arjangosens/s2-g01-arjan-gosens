using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Release
{
    public class ReleaseItemVM
    {
        public Guid ReleaseId { get; private set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public string? ImageUrl { get; set; }
        public DateOnly? ReleaseDate { get; set; }

        public ReleaseItemVM(Guid releaseId, string name, ReleaseType releaseType, string? imageUrl, DateOnly? releaseDate)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
            ImageUrl = imageUrl;
            ReleaseDate = releaseDate;
        }
    }
}
