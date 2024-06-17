using FluentValidation;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Validators
{
    public class ReleaseVariantImageValidator : AbstractValidator<ReleaseVariantImage>
    {
        public ReleaseVariantImageValidator(bool requireData = false)
        {
            RuleFor(image => image.Name)
                .NotEmpty()
                .WithMessage("Name is required");

            RuleFor(image => image.RvImageId)
                .NotEqual(Guid.Empty)
                .WithMessage("RvImageId is required");

            RuleFor(image => image.ReleaseVariantId)
                .NotEqual(Guid.Empty)
                .WithMessage("ReleaseVariantId is required");

            When(_ => requireData, () =>
            {
                RuleFor(image => image.Data)
                    .NotNull()
                    .WithMessage("Data is required");
            });
        }
    }
}
