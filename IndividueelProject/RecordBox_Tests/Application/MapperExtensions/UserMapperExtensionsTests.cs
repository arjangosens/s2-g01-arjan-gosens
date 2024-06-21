using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class UserMapperExtensionsTests
    {
        [Test]
        public void ToDomain_WithUserDto_ReturnsUser()
        {
            // Arrange
            UserDto userDto = new()
            {
                UserId = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                Role = Role.Member
            };

            // Act
            User result = userDto.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.UserId, Is.EqualTo(userDto.UserId));
                Assert.That(result.FirstName, Is.EqualTo(userDto.FirstName));
                Assert.That(result.LastName, Is.EqualTo(userDto.LastName));
                Assert.That(result.Email, Is.EqualTo(userDto.Email));
                Assert.That(result.Role, Is.EqualTo(userDto.Role));
            });
        }

        [Test]
        public void ToDomain_WithUserCollectionItemDto_ReturnsUser()
        {
            // Arrange
            UserCollectionItemDto userDto = new()
            {
                UserId = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                Role = Role.Member
            };

            // Act
            User result = userDto.ToDomain();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.UserId, Is.EqualTo(userDto.UserId));
                Assert.That(result.FirstName, Is.EqualTo(userDto.FirstName));
                Assert.That(result.LastName, Is.EqualTo(userDto.LastName));
                Assert.That(result.Email, Is.EqualTo(userDto.Email));
                Assert.That(result.Role, Is.EqualTo(userDto.Role));
            });
        }

        [Test]
        public void ToUserDTO_WithUser_ReturnsUserDto()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member, "password123");

            // Act
            UserDto result = user.ToUserDTO();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.UserId, Is.EqualTo(user.UserId));
                Assert.That(result.FirstName, Is.EqualTo(user.FirstName));
                Assert.That(result.LastName, Is.EqualTo(user.LastName));
                Assert.That(result.Email, Is.EqualTo(user.Email));
                Assert.That(result.Role, Is.EqualTo(user.Role));
            });
        }

        [Test]
        public void ToUserCreationDto_WithUserIncludingPassword_ReturnsUserCreationDto()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member, "password123");

            // Act
            UserCreationDto result = user.ToUserCreationDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.FirstName, Is.EqualTo(user.FirstName));
                Assert.That(result.LastName, Is.EqualTo(user.LastName));
                Assert.That(result.Email, Is.EqualTo(user.Email));
                Assert.That(result.Password, Is.EqualTo(user.Password));
            });
        }

        [Test]
        public void ToUserCreationDto_WithUserExcludingPassword_ThrowsArgumentNullException()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => user.ToUserCreationDto());
        }

        [Test]
        public void ToUpdateUserDto_WithUser_ReturnsUpdateUserDto()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member, "password123");

            // Act
            UpdateUserDto result = user.ToUpdateUserDto();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.UserId, Is.EqualTo(user.UserId));
                Assert.That(result.FirstName, Is.EqualTo(user.FirstName));
                Assert.That(result.LastName, Is.EqualTo(user.LastName));
                Assert.That(result.Email, Is.EqualTo(user.Email));
                Assert.That(result.Password, Is.EqualTo(user.Password));
            });
        }
    }
}
