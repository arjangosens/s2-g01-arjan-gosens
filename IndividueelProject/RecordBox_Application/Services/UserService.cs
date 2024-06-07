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

        public Result Register(User user)
        {
            Result result;
            DataResult<UserDto?> existingUserResult = _userDal.GetByEmail(user.Email);
            if (existingUserResult.Success && existingUserResult.Data != null)
            {
                result = Result.FailureResult("User with that email already exists");
            }
            else if (user.Password == null)
            {
                result = Result.FailureResult("Password is required");
            }
            else
            {
                user.Password = PasswordUtils.HashPassword(user.Password);
                UserCreationDto dto = UserMapper.ToUserCreationDto(user);
                result = _userDal.Create(dto);
            }

            return result;
        }

        public DataResult<List<User>> GetAll(string? name = null, string? email = null, Role? role = null)
        {
            DataResult<List<User>> result;
            UserFilterDto filterDto = new()
            {
                Name = name,
                Email = email,
                Role = role
            };

            DataResult<List<UserCollectionItemDto>> getAllUsersResult = _userDal.GetAll(filterDto);
            List<User> users = [];

            if (getAllUsersResult.Success)
            {
                foreach (UserCollectionItemDto dto in getAllUsersResult.Data!)
                {
                    users.Add(UserMapper.ToDomain(dto));
                }

                result = DataResult<List<User>>.SuccessResult(users);
            }
            else
            {
                result = DataResult<List<User>>.FailureResult(getAllUsersResult.ErrorMessage!);
            }

            return result;
        }

        public DataResult<User?> GetByEmail(string email)
        {
            DataResult<User?> result;
            DataResult<UserDto?> getUserByEmailResult = _userDal.GetByEmail(email);

            if (getUserByEmailResult.Success && getUserByEmailResult.Data != null)
            {
                result = DataResult<User?>.SuccessResult(UserMapper.ToDomain(getUserByEmailResult.Data));
            }
            else
            {
                result = DataResult<User?>.FailureResult(getUserByEmailResult.ErrorMessage!);
            }

            return result;
        }

        public DataResult<User?> GetById(Guid id)
        {
            DataResult<User?> result;
            DataResult<UserDto?> getUserByIdResult = _userDal.GetById(id);

            if (getUserByIdResult.Success && getUserByIdResult.Data != null)
            {
                result = DataResult<User?>.SuccessResult(UserMapper.ToDomain(getUserByIdResult.Data));
            }
            else
            {
                result = DataResult<User?>.FailureResult(getUserByIdResult.ErrorMessage!);
            }

            return result;
        }

        public DataResult<User?> Login(string email, string password)
        {
            DataResult<UserDto?> getByEmailResult = _userDal.GetByEmail(email, true);
            DataResult<User?> result;

            if (getByEmailResult.Success && getByEmailResult.Data != null && PasswordUtils.VerifyPassword(password, getByEmailResult.Data.Password!))
            {
                result = DataResult<User?>.SuccessResult(UserMapper.ToDomain(getByEmailResult.Data));
            }
            else
            {
                result = DataResult<User?>.FailureResult("Invalid email or password");
            }

            return result;
        }

        public Result UpdateRole(User user, Role role)
        {
            UpdateUserDto updateUserDto = new()
            {
                UserId = user.UserId,
                Role = role
            };

            return _userDal.Update(updateUserDto);
        }

        public Result Update(User user)
        {
            if (user.Password != null)
            {
                user.Password = PasswordUtils.HashPassword(user.Password);
            }

           return _userDal.Update(UserMapper.ToUpdateUserDto(user));
        }
    }
}
