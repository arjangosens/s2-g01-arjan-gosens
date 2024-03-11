using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Artist
{
    public class ModifyArtistVM
    {
        public Guid? ArtistId { get; set; }

        [StringLength(60, MinimumLength = 1)]
        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public ModifyArtistVM()
        {
 
        }

        public ModifyArtistVM(Guid artistId, string name, string description, string imageUrl)
        {
            ArtistId = artistId;
            Name = name;
            Description = description;
            ImageUrl = imageUrl;
        }

        public string GetTitle()
        {
            string title = "Add new Artist";
            if (ArtistId != null)
            {
                title = "Modify Artist";
            }
            return title;
        }
    }
}
