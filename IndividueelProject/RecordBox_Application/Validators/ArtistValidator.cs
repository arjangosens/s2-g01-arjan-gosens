using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.Validators
{
    public class ArtistValidator : AbstractValidator<Artist>
    {
        public ArtistValidator()
        {
            RuleFor(artist => artist.Name)
                .NotEmpty()
                .WithMessage("Name is required");

            RuleFor(artist => artist.ArtistId)
                .NotEqual(Guid.Empty)
                .WithMessage("ArtistId is required");

            RuleFor(artist => artist.ImageUrl)
                .Must(url => url == null || Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("ImageUrl must be a valid URL");
        }
    }
}
