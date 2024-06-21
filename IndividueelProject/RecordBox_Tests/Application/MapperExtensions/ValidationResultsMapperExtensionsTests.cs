using FluentValidation.Results;
using RecordBox_Application.MapperExtensions;
using RecordBox_Domain.Entities;

namespace RecordBox_Tests.Application.MapperExtensions
{
    public class ValidationResultsMapperExtensionsTests
    {
        [Test]
        public void ToResult_WithValidValidationResult_ReturnsSuccessResult()
        {
            // Arrange
            ValidationResult validationResult = new();

            // Act
            Result result = validationResult.ToResult();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.EqualTo(null));
            });
        }

        [Test]
        public void ToResult_WithInvalidValidationResult_ReturnsFailureResult()
        {
            // Arrange
            ValidationResult validationResult = new();
            validationResult.Errors.Add(new ValidationFailure("property", "error message"));

            // Act
            Result result = validationResult.ToResult();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("error message"));
            });
        }

        [Test]
        public void ToDataResult_WithValidValidationResult_ReturnsSuccessResult()
        {
            // Arrange
            ValidationResult validationResult = new();
            string data = "Hello world!";

            // Act
            DataResult<string?> result = validationResult.ToDataResult(data);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.EqualTo(null));
                Assert.That(result.Data, Is.EqualTo(data));
            });
        }

        [Test]
        public void ToDataResult_WithInvalidValidationResult_ReturnsFailureResult()
        {
            // Arrange
            ValidationResult validationResult = new();
            validationResult.Errors.Add(new ValidationFailure("property", "error message"));

            // Act
            DataResult<string?> result = validationResult.ToDataResult("Hello world!");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo("error message"));
                Assert.That(result.Data, Is.Null);
            });
        }
    }
}
