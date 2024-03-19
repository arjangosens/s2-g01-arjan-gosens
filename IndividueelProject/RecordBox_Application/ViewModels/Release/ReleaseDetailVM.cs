using RecordBox_Application.ViewModels.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Release
{
    public class ReleaseDetailVM
    {
        public Guid ReleaseId { get; set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? Genre { get; set; }
        public List<string> Songs { get; set; }
        public List<ArtistItemVM> MainArtists { get; set; }
        public List<ArtistItemVM> FeaturedArtists { get; set; }

        public ReleaseDetailVM(Guid releaseId, string name, ReleaseType releaseType)
        {
            Songs = new List<string>();
            MainArtists = new List<ArtistItemVM>();
            FeaturedArtists = new List<ArtistItemVM>();

            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
        }
    }
}
