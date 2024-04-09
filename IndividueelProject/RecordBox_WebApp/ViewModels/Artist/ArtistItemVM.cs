using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistItemVM
    {
        public required Guid ArtistId { get; init; }
        public required string Name { get; init; }
        public string? ImageUrl { get; init; }
    }
}
