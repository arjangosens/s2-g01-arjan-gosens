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
            UserValidator validator = new UserValidator(requirePassword);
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
    }
}
