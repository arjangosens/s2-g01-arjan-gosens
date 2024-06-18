using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class ReleaseFilter
    {
        public string? Name { get; set; }
        public ReleaseType? ReleaseType { get; set; }
        public string? Genre { get; set; }
        public Guid? ArtistId { get; set; }
        public ReleaseSortField SortField { get; set; } = ReleaseSortField.Name;
        public bool SortOrderAsc { get; set; } = true;

        public ReleaseFilter() { }
    }
}
