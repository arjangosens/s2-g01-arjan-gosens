using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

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

            user.Password = PasswordUtils.HashPassword(user.Password);
            UserCreationDto dto = UserMapper.ToUserCreationDto(user);
            _userDal.Create(dto);
        }

        public List<User> GetAll(string? name = null, string? email = null, Role? role = null)
        {
            UserFilterDto filterDto = new()
            {
                Name = name,
                Email = email,
                Role = role
            };

            List<UserCollectionItemDto> dtos = _userDal.GetAll(filterDto);
            List<User> users = [];

            foreach (UserCollectionItemDto dto in dtos)
            {
                users.Add(UserMapper.ToDomain(dto));
            }

            return users;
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

            if (dto != null && PasswordUtils.VerifyPassword(password, dto.Password!))
            {
                user = UserMapper.ToDomain(dto);
            }

            return user;
        }

        public void UpdateRole(User user, Role role)
        {
            UpdateUserDto updateUserDto = new()
            {
                UserId = user.UserId,
                Role = role
            };

            _userDal.Update(updateUserDto);
        }

        public void Update(User user)
        {
            if (user.Password != null)
            {
                user.Password = PasswordUtils.HashPassword(user.Password);
            }

            _userDal.Update(UserMapper.ToUpdateUserDto(user));
        }
    }
}
