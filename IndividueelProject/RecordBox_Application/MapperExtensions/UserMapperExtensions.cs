using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.MapperExtensions
{
    public static class UserMapperExtensions
    {
        public static User ToDomain(this UserDto dto)
        {
            return new User(dto.UserId, dto.FirstName, dto.LastName, dto.Email, dto.Role);
        }

        public static User ToDomain(this UserCollectionItemDto dto)
        {
            return new User(dto.UserId, dto.FirstName, dto.LastName, dto.Email, dto.Role);
        }

        public static UserDto ToUserDTO(this User user)
        {
            return new UserDto()
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            };
        }

        public static UserCreationDto ToUserCreationDto(this User user)
        {
            if (user.Password == null)
            {
                throw new ArgumentNullException(nameof(user), "user.Password cannot be null");
            }

            return new UserCreationDto()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password
            };
        }

        public static UpdateUserDto ToUpdateUserDto(this User user)
        {
            return new UpdateUserDto()
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password
            };
        }
    }
}
