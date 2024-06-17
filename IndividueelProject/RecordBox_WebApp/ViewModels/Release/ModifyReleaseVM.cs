using RecordBox_WebApp.ViewModels.Artist;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ModifyReleaseVM
    {
        public string? Title { get; init; }
        public Guid? ReleaseId { get; init; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; init; }

        [Required(ErrorMessage = "Release type is required")]
        public ReleaseType ReleaseType { get; init; }

        public DateOnly? ReleaseDate { get; init; }

        public Guid? InitialArtistId { get; init; }

        [Url(ErrorMessage = "Invalid URL")]
        public string? ImageUrl { get; init; }

        public string? Genre { get; init; }

        public string? Songs { get; init; }
    }
}
