using NSubstitute;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Application.Services
{
    public class UserServiceTests
    {
        private IUserDal _userDal;
        private UserService _userService;

        [SetUp]
        public void Setup()
        {
            _userDal = Substitute.For<IUserDal>();
            _userService = new UserService(_userDal);
        }

        [Test]
        public void Register_NewUser_CreatesUser()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member, "qwerty123");
            _userDal.GetByEmail(user.Email).Returns((UserDto?)null);
            _userDal.Create(Arg.Any<UserCreationDto>());

            // Act
            _userService.Register(user);

            // Assert
            _userDal.Received().Create(Arg.Any<UserCreationDto>());
        }

        [Test]
        public void Register_UserWithExistingEmail_ThrowsArgumentException()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "j.doe@test.com", Role.Member, "qwerty123");
            UserDto existingUserDto = new() { UserId = Guid.NewGuid(), Email = "j.doe@tes.com", FirstName = "Jane", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(user.Email).Returns(existingUserDto);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _userService.Register(user));
        }

        [Test]
        public void Register_UserWithNullPassword_ThrowsArgumentNullException()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            _userDal.GetByEmail(user.Email).Returns((UserDto?)null);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _userService.Register(user));
        }

        [Test]
        public void GetByEmail_ExistingEmail_ReturnsUser()
        {
            // Arrange
            string email = "j.doe@test.com";
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, FirstName = "Jane", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(email).Returns(userDto);

            // Act
            User? user = _userService.GetByEmail(email);

            // Assert
            Assert.That(user, Is.Not.Null);
        }

        [Test]
        public void GetByEmail_NonExistingEmail_ReturnsNull()
        {
            // Arrange
            string email = "j.doe@test.com";
            _userDal.GetByEmail(email).Returns((UserDto?)null);

            // Act
            User? user = _userService.GetByEmail(email);

            // Assert
            Assert.That(user, Is.Null);
        }

        [Test]
        public void GetById_ExistingId_ReturnsUser()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            UserDto userDto = new() { UserId = userId, Email = "j.doe@test.com", FirstName = "John", LastName = "Doe", Role = Role.Member };
            _userDal.GetById(userId).Returns(userDto);

            // Act
            User? user = _userService.GetById(userId);

            // Assert
            Assert.That(user, Is.Not.Null);
        }

        [Test]
        public void GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            _userDal.GetById(userId).Returns((UserDto?)null);

            // Act
            User? user = _userService.GetById(userId);

            // Assert
            Assert.That(user, Is.Null);
        }

        [Test]
        public void Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            string email = "john.doe@test.com";
            string password = "qwerty123";
            string hashedPassword = PasswordUtils.HashPassword(password);
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, Password = hashedPassword, FirstName = "John", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(email, true).Returns(userDto);

            // Act
            User? user = _userService.Login(email, password);

            // Assert
            Assert.That(user, Is.Not.Null);
        }

        [Test]
        public void Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            string email = "john.doe@test.com";
            string password = "qwerty123";
            string hashedPassword = PasswordUtils.HashPassword("password123");
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, Password = hashedPassword, FirstName = "John", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(email, true).Returns(userDto);

            // Act
            User? user = _userService.Login(email, password);

            // Assert
            Assert.That(user, Is.Null);
        }

        [Test]
        public void Login_NonExistingEmail_ReturnsNull()
        {
            // Arrange
            string email = "john.doe@test.com";
            _userDal.GetByEmail(email, true).Returns((UserDto?)null);

            // Act
            User? user = _userService.Login(email, "qwerty123");

            // Assert
            Assert.That(user, Is.Null);
        }
    }
}
