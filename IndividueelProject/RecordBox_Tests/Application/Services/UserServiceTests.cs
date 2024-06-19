using NSubstitute;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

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
            _userDal.GetByEmail(user.Email).Returns(DataResult<UserDto?>.FailureResult(ErrorMessage.NotFound));
            _userDal.Create(Arg.Any<UserCreationDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _userService.Register(user);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Register_UserWithExistingEmail_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "j.doe@test.com", Role.Member, "qwerty123");
            UserDto existingUserDto = new() { UserId = Guid.NewGuid(), Email = "j.doe@tes.com", FirstName = "Jane", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(user.Email).Returns(DataResult<UserDto?>.SuccessResult(existingUserDto));

            // Act
            Result result = _userService.Register(user);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("User with that email already exists"));
            });
        }

        [Test]
        public void Register_UserWithNullPassword_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            _userDal.GetByEmail(user.Email).Returns(DataResult<UserDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            Result result = _userService.Register(user);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Password is required"));
            });
        }

        [Test]
        public void GetAll_NoUsersFound_ReturnsFailureResult()
        {
            // Arrange
            _userDal.GetAll(Arg.Any<UserFilterDto>()).Returns(DataResult<List<UserCollectionItemDto>>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<List<User>> result = _userService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }

        [Test]
        public void GetAll_WithValidUsers_ReturnsUsers()
        {
            // Arrange
            List<UserCollectionItemDto> userCollectionItemDtos = new()
            {
                new UserCollectionItemDto { UserId = Guid.NewGuid(), Email = "john.doe@test.com", FirstName = "John", LastName = "Doe", Role = Role.Member},
                new UserCollectionItemDto { UserId = Guid.NewGuid(), Email = "jane.doe@test.com", FirstName = "Jane", LastName = "Doe", Role = Role.Member}
            };

            _userDal.GetAll(Arg.Any<UserFilterDto>()).Returns(DataResult<List<UserCollectionItemDto>>.SuccessResult(userCollectionItemDtos));

            // Act
            DataResult<List<User>> result = _userService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!, Has.Count.EqualTo(2));
            });
        }

        [Test]
        public void GetAll_WithInvalidUser_ReturnsFailureResult()
        {
            // Arrange
            List<UserCollectionItemDto> userCollectionItemDtos = new()
            {
                new UserCollectionItemDto { UserId = Guid.Empty, Email = "", FirstName = "", LastName = "", Role = Role.Member},
                new UserCollectionItemDto { UserId = Guid.NewGuid(), Email = "jane.doe@test.com", FirstName = "Jane", LastName = "Doe", Role = Role.Member}
            };

            _userDal.GetAll(Arg.Any<UserFilterDto>()).Returns(DataResult<List<UserCollectionItemDto>>.SuccessResult(userCollectionItemDtos));

            // Act
            DataResult<List<User>> result = _userService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
            });
        }

        [Test]
        public void GetByEmail_ExistingEmail_ReturnsUser()
        {
            // Arrange
            string email = "j.doe@test.com";
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, FirstName = "Jane", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(email).Returns(DataResult<UserDto?>.SuccessResult(userDto));

            // Act
            DataResult<User?> result = _userService.GetByEmail(email);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!.Email, Is.EqualTo(email));
            });
        }

        [Test]
        public void GetByEmail_NonExistingEmail_ReturnNotFoundFailureResult()
        {
            // Arrange
            string email = "j.doe@test.com";
            _userDal.GetByEmail(email).Returns(DataResult<UserDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<User?> result = _userService.GetByEmail(email);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }

        [Test]
        public void GetById_ExistingId_ReturnsUser()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            UserDto userDto = new() { UserId = userId, Email = "j.doe@test.com", FirstName = "John", LastName = "Doe", Role = Role.Member };
            _userDal.GetById(userId).Returns(DataResult<UserDto?>.SuccessResult(userDto));

            // Act
            DataResult<User?> result = _userService.GetById(userId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!.UserId, Is.EqualTo(userId));
            });
        }

        [Test]
        public void GetById_NonExistingId_ReturnsNotFoundFailureResult()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            _userDal.GetById(userId).Returns(DataResult<UserDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<User?> result = _userService.GetById(userId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(ErrorMessage.NotFound));
            });
        }

        [Test]
        public void Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            string email = "john.doe@test.com";
            string password = "qwerty123";
            string hashedPassword = PasswordUtils.HashPassword(password);
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, Password = hashedPassword, FirstName = "John", LastName = "Doe", Role = Role.Member };
            _userDal.GetByEmail(email, true).Returns(DataResult<UserDto?>.SuccessResult(userDto));

            // Act
            DataResult<User?> result = _userService.Login(email, password);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.Not.Null);
                Assert.That(result.Data!.Email, Is.EqualTo(email));
            });
        }

        [Test]
        public void Login_WrongPassword_ReturnsFailureResult()
        {
            // Arrange
            string email = "john.doe@test.com";
            string password = "qwerty123";
            string hashedPassword = PasswordUtils.HashPassword("password123");
            UserDto userDto = new() { UserId = Guid.NewGuid(), Email = email, Password = hashedPassword, FirstName = "John", LastName = "Doe", Role = Role.Member };

            _userDal.GetByEmail(email, true).Returns(DataResult<UserDto?>.SuccessResult(userDto));

            // Act
            DataResult<User?> result = _userService.Login(email, password);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Invalid email or password"));
            });
        }

        [Test]
        public void Login_NonExistingEmail_ReturnsFailureResult()
        {
            // Arrange
            string email = "john.doe@test.com";
            _userDal.GetByEmail(email, true).Returns(DataResult<UserDto?>.FailureResult(ErrorMessage.NotFound));

            // Act
            DataResult<User?> result = _userService.Login(email, "qwerty123");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Invalid email or password"));
            });
        }

        [Test]
        public void UpdateRole_ValidUser_ReturnsSuccessResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Role role = Role.Admin;

            _userDal.Update(Arg.Any<UpdateUserDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _userService.UpdateRole(user, role);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void UpdateRole_InvalidUser_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.Empty, "", "", "", Role.Member);
            Role role = Role.Admin;

            // Act
            Result result = _userService.UpdateRole(user, role);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Null);
            });
        }

        [Test]
        public void UpdateRole_DalFailure_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member);
            Role role = Role.Admin;

            _userDal.Update(Arg.Any<UpdateUserDto>()).Returns(Result.FailureResult("Error"));

            // Act
            Result result = _userService.UpdateRole(user, role);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("Error"));
            });
        }

        [Test]
        public void Update_ValidUser_ReturnsSuccessResult()
        {
            // Arrange
            User user = new(Guid.NewGuid(), "John", "Doe", "john.doe@test.com", Role.Member, "qwerty123");

            _userDal.Update(Arg.Any<UpdateUserDto>()).Returns(Result.SuccessResult());

            // Act
            Result result = _userService.Update(user);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void Update_InvalidUser_ReturnsFailureResult()
        {
            // Arrange
            User user = new(Guid.Empty, "", "", "", Role.Member);

            // Act
            Result result = _userService.Update(user);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.Not.Null);
            });
        }
    }
}
