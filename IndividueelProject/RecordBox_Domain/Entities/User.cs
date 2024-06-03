using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class User
    {
        private readonly List<ReleaseVariant> _collectedVariants;

        public Guid UserId { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }
        public string? Password { get; set; }
        public IReadOnlyList<ReleaseVariant> CollectedVariants => _collectedVariants.AsReadOnly();

        public User(Guid userId, string firstName, string lastName, string email, Role role, string password)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = role;
            Password = password;
            _collectedVariants = [];
        }

        public User(Guid userId, string firstName, string lastName, string email, Role role)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = role;
            _collectedVariants = [];
        }

        public Result AddToCollection(ReleaseVariant releaseVariant)
        {
            Result result = Result.FailureResult("Release variant already exists in collected variants");
            if (!_collectedVariants.Contains(releaseVariant))
            {
                _collectedVariants.Add(releaseVariant);
                result = Result.SuccessResult();
            }

            return result;
        }

        public Result RemoveFromCollection(ReleaseVariant releaseVariant)
        {
            Result result = Result.SuccessResult();
            if (!_collectedVariants.Remove(releaseVariant))
            {
                result = Result.FailureResult("Release variant not found in collected variants");
            }

            return result;
        }

        public override bool Equals(object? obj)
        {
            return obj is User user && (
                   UserId.Equals(user.UserId) ||
                   Email == user.Email);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(UserId, Email);
        }
    }
}
