using FluentValidation;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator(bool requirePassword = false)
        {
            RuleFor(user => user.FirstName)
                .NotEmpty()
                .WithMessage("First name is required");

            RuleFor(user => user.LastName)
                .NotEmpty()
                .WithMessage("Last name is required");

            RuleFor(user => user.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Email is not a valid email address")
                .MaximumLength(320)
                .WithMessage("Email is too long");

            RuleFor(user => user.Role)
                .IsInEnum()
                .WithMessage("Role is required");

            RuleFor(user => user.UserId)
                .NotEqual(Guid.Empty)
                .WithMessage("UserId is required");

            When(_ => requirePassword, () =>
            {
                RuleFor(user => user.Password)
                .NotEmpty()
                .WithMessage("Password is required");
            });
        }
    }
}