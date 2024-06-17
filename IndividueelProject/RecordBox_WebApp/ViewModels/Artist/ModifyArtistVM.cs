using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ModifyArtistVM
    {
        public string? Title { get; init; }

        public Guid? ArtistId { get; init; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; init; }

        public string? Description { get; init; }

        [Url(ErrorMessage = "Invalid URL")]
        public string? ImageUrl { get; init; }
    }
}
