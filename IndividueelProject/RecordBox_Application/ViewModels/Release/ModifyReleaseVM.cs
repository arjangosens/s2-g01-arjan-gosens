using RecordBox_Application.ViewModels.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.ViewModels.Release
{
    public class ModifyReleaseVM
    {
        public Guid? ReleaseId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Release type is required")]
        public ReleaseType ReleaseType { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public Guid? InitialArtistId { get; set; }

        public string? ImageUrl { get; set; }

        public string? Genre { get; set; }

        public List<string> Songs { get; set; }

        public ModifyReleaseVM()
        {
            Songs = new List<string>();
        }

        public string GetTitle()
        {
            string title = "Add new release";
            if (ReleaseId != null)
            {
                title = "Modify release";
            }

            return title;
        }
    }
}
