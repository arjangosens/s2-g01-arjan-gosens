using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Artist
{
    public record ArtistFilterDto
    {
        public string? Name { get; init; }
        public ArtistSortField SortField { get; init; } = ArtistSortField.Name;
        public bool SortOrderAsc { get; init; } = true;
    }
}
