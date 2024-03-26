using RecordBox_Application.ViewModels.Artist;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Release
{
    public class ReleaseArtistVM
    {
        public List<ArtistItemVM> AvailableArtists { get; init; }
        public List<ArtistItemVM> ExistingArtists { get; init; }
        public Guid ReleaseId { get; init; }
        public string? ReleaseName { get; init; }
        [Required(ErrorMessage = "Please select an artist.")]
        public Guid? ArtistId { get; init; }
        public bool IsMainArtist { get; init; }

        public ReleaseArtistVM()
        {
            AvailableArtists = new List<ArtistItemVM>();
            ExistingArtists = new List<ArtistItemVM>();
        }
    }
}
