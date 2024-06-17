using FluentValidation.Results;
using RecordBox_Application.Validators;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Utilities
{
    public static class ValidationUtils
    {
        public static ValidationResult ValidateUser(User user, bool requirePassword = false)
        {
            UserValidator validator = new(requirePassword);
            return validator.Validate(user);
        }

        public static ValidationResult ValidateUsers(List<User> users, bool requirePassword = false)
        {
            UserValidator validator = new UserValidator(requirePassword);
            ValidationResult validationResult = new(new List<ValidationFailure> { new ValidationFailure("Users", "Users list is empty") });

            foreach (User user in users)
            {
                validationResult = validator.Validate(user);

                if (!validationResult.IsValid)
                {
                    break;
                }
            }

            return validationResult;
        }

        public static ValidationResult ValidateArtists(List<Artist> artists)
        {
            ArtistValidator validator = new();
            ValidationResult validationResult = new(new List<ValidationFailure> { new ValidationFailure("Artists", "Artists list is empty") });

            foreach (Artist artist in artists)
            {
                validationResult = validator.Validate(artist);

                if (!validationResult.IsValid)
                {
                    break;
                }
            }

            return validationResult;
        }

        public static ValidationResult ValidateReleases(List<Release> releases)
        {
            ReleaseValidator validator = new();
            ValidationResult validationResult = new(new List<ValidationFailure> { new ValidationFailure("Releases", "Releases list is empty") });

            foreach (Release release in releases)
            {
                validationResult = validator.Validate(release);

                if (!validationResult.IsValid)
                {
                    break;
                }
            }

            return validationResult;
        }

        public static ValidationResult ValidateReleaseVariants(List<ReleaseVariant> releaseVariants)
        {
            ReleaseVariantValidator validator = new();
            ValidationResult validationResult = new(new List<ValidationFailure> { new ValidationFailure("ReleaseVariants", "ReleaseVariants list is empty") });

            foreach (ReleaseVariant releaseVariant in releaseVariants)
            {
                validationResult = validator.Validate(releaseVariant);

                if (!validationResult.IsValid)
                {
                    break;
                }
            }

            return validationResult;
        }

        public static ValidationResult ValidateRVImage(ReleaseVariantImage image, bool requireData = false)
        {
            ReleaseVariantImageValidator validator = new(requireData);
            return validator.Validate(image);
        }

        public static ValidationResult ValidateRVImages(List<ReleaseVariantImage> images, bool requireData = false)
        {
            ReleaseVariantImageValidator validator = new ReleaseVariantImageValidator(requireData);
            ValidationResult validationResult = new(new List<ValidationFailure> { new ValidationFailure("Images", "Images list is empty") });

            foreach (ReleaseVariantImage image in images)
            {
                validationResult = validator.Validate(image);

                if (!validationResult.IsValid)
                {
                    break;
                }
            }

            return validationResult;
        }
    }
}
