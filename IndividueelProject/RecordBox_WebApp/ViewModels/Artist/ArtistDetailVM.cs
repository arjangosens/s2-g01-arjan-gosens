using RecordBox_WebApp.ViewModels.Release;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistDetailVM
    {
        public required Guid ArtistId { get; init; }
        public required string Name { get; init; }
        public string? Description { get; init; }
        public string? ImageUrl { get; init; }
        public List<ReleaseItemVM> Releases { get; init; } = [];
        public List<ReleaseItemVM> Appearances { get; init; } = [];
    }
}
