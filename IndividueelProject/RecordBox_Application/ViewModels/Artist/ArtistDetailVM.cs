using RecordBox_Application.ViewModels.Release;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Artist
{
    public class ArtistDetailVM
    {
        public Guid ArtistId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public List<ReleaseItemVM> Releases { get; set; }
        public List<ReleaseItemVM> Appearances { get; set; }

        public ArtistDetailVM(Guid artistId, string name) { 
            Releases = new List<ReleaseItemVM>();
            Appearances = new List<ReleaseItemVM>();
            ArtistId = artistId;
            Name = name;
        }
    }
}
