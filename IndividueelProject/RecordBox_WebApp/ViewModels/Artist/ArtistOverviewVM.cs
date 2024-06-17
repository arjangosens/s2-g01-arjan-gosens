using RecordBox_WebApp.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistOverviewVM
    {
        public List<ArtistItemVM> Artists { get; init; } = [];
        public LoggedInUserVM? LoggedInUser { get; init; }
        public ArtistFilterVM? Filter { get; init; }
    }
}
