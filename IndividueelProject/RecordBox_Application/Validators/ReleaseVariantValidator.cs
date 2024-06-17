using FluentValidation;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Validators
{
    public class ReleaseVariantValidator : AbstractValidator<ReleaseVariant>
    {
        public ReleaseVariantValidator()
        {
            RuleFor(variant => variant.ReleaseVariantId)
                .NotEqual(Guid.Empty)
                .WithMessage("ReleaseVariantId is required");

            RuleFor(variant => variant.Release)
                .NotNull()
                .WithMessage("Release is required");

            RuleFor(variant => variant.Format)
                .NotNull()
                .WithMessage("Format is required");

            RuleFor(variant => variant.ReleaseDate)
                .NotEmpty()
                .WithMessage("ReleaseDate is required");

            RuleFor(variant => variant.Location)
                .NotEmpty()
                .WithMessage("Location is required");
        }
    }
}
