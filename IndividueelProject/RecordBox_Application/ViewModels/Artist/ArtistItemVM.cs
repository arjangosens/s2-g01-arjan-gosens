using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Artist
{
    public class ArtistItemVM
    {
        public Guid ArtistId { get; private set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }

        public ArtistItemVM(Guid artistId, string name, string? imageUrl)
        {
            ArtistId = artistId;
            Name = name;
            ImageUrl = imageUrl;
        }
    }
}
