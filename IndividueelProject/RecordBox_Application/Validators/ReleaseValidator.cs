using FluentValidation;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Validators
{
    public class ReleaseValidator : AbstractValidator<Release>
    {
        public ReleaseValidator()
        {
            RuleFor(release => release.Name)
                .NotEmpty()
                .WithMessage("Name is required");

            RuleFor(release => release.ReleaseType)
                .IsInEnum()
                .WithMessage("ReleaseType is required");

            RuleFor(release => release.ReleaseId)
                .NotEqual(Guid.Empty)
                .WithMessage("ReleaseId is required");

            RuleFor(release => release.ImageUrl)
                .Must(url => url == null || Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("ImageUrl must be a valid URL");

            RuleFor(release => release.Songs)
                .Must(songs => songs.All(song => !string.IsNullOrWhiteSpace(song)))
                .WithMessage("All songs must have a name")
                .Must(songs => songs.Count == songs.Distinct().Count())
                .WithMessage("All songs must be unique");

            RuleFor(release => release.AllArtists)
                .Must(allArtists => allArtists.Count == allArtists.Distinct().Count())
                .WithMessage("All artists must be unique");

            RuleFor(release => release.Variants)
                .Must(variants => variants.Count == variants.Distinct().Count())
                .WithMessage("All variants must be unique");
        }
    }
}
