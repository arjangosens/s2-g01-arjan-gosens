using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Artist
{
    public class ArtistOverviewVM
    {
        public List<ArtistItemVM> Artists { get; set; }

        public ArtistOverviewVM()
        {
            Artists = new List<ArtistItemVM>();
        }

        public ArtistOverviewVM(List<ArtistItemVM> artists)
        {
            Artists = artists;
        }
    }
}
