using FluentValidation.Results;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Application.MapperExtensions;
using RecordBox_Application.Utilities;
using RecordBox_Application.Validators;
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
            Result result = ValidationUtils.ValidateUser(user, requirePassword: true).ToResult();
            if (result.Success)
            {
                DataResult<UserDto?> existingUserResult = _userDal.GetByEmail(user.Email);
                if (existingUserResult.IsSuccessWithData())
                {
                    result = Result.FailureResult("User with that email already exists");
                }
                else
                {
                    user.Password = PasswordUtils.HashPassword(user.Password!);
                    UserCreationDto dto = user.ToUserCreationDto();
                    result = _userDal.Create(dto);
                }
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
                    users.Add(dto.ToDomain());
                }

                result = ValidationUtils.ValidateUsers(users).ToDataResult(users)!;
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

            if (getUserByEmailResult.IsSuccessWithData())
            {
                User user = getUserByEmailResult.Data!.ToDomain();
                result = ValidationUtils.ValidateUser(user, false).ToDataResult(user);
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

            if (getUserByIdResult.IsSuccessWithData())
            {
                User user = getUserByIdResult.Data!.ToDomain();
                result = ValidationUtils.ValidateUser(user, false).ToDataResult(user);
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

            if (getByEmailResult.IsSuccessWithData() && PasswordUtils.VerifyPassword(password, getByEmailResult.Data!.Password!))
            {
                User user = getByEmailResult.Data!.ToDomain();
                result = ValidationUtils.ValidateUser(user, false).ToDataResult(user);
            }
            else
            {
                result = DataResult<User?>.FailureResult("Invalid email or password");
            }

            return result;
        }

        public Result UpdateRole(User user, Role role)
        {
            Result result = ValidationUtils.ValidateUser(user, false).ToResult();
            if (result.Success)
            {
                UpdateUserDto updateUserDto = new()
                {
                    UserId = user.UserId,
                    Role = role
                };

                result = _userDal.Update(updateUserDto);
            }

            return result;
        }

        public Result Update(User user)
        {
            Result result = ValidationUtils.ValidateUser(user, false).ToResult();
            if (result.Success)
            {
                if (user.Password != null)
                {
                    user.Password = PasswordUtils.HashPassword(user.Password);
                }

                result = _userDal.Update(user.ToUpdateUserDto());
            }

            return result;
        }
    }
}
