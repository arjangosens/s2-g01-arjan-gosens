using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.Services
{
    public class UserService
    {
        private readonly IUserDal _userDal;

        public UserService(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public void Register(User user)
        {
            UserDto? existingUser = _userDal.GetByEmail(user.Email);
            if (existingUser != null)
            {
                throw new ArgumentException("User with that email already exists");
            }
            else if (user.Password == null)
            {
                throw new ArgumentNullException(nameof(user), "User.Password cannot be null");
            }

            user.Password = PasswordHandler.HashPassword(user.Password);
            UserCreationDto dto = UserMapper.ToUserCreationDto(user);
            _userDal.Create(dto);
        }

        public User? GetByEmail(string email)
        {
            UserDto? dto = _userDal.GetByEmail(email);

            if (dto == null)
            {
                return null;
            }

            return UserMapper.ToDomain(dto);
        }

        public User? GetById(Guid id)
        {
            User? user = null;
            UserDto? dto = _userDal.GetById(id);

            if (dto != null)
            {
                user = UserMapper.ToDomain(dto);
            }

            return user;
        }

        public User? Login(string email, string password)
        {
            UserDto? dto = _userDal.GetByEmail(email, true);
            User? user = null;

            if (dto != null && PasswordHandler.VerifyPassword(password, dto.Password!))
            {
                user = UserMapper.ToDomain(dto);
            }

            return user;
        }
    }
}
