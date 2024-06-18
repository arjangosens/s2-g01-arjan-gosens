using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class DataResultTests
    {
        [Test]
        public void IsSuccessWithData_WithSuccessAndData_ReturnsTrue()
        {
            // Arrange
            DataResult<string> dataResult = new()
            {
                Success = true,
                Data = "Test"
            };

            // Act
            bool result = dataResult.IsSuccessWithData();

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void IsSuccessWithData_WithSuccessAndNoData_ReturnsFalse()
        {
            // Arrange
            DataResult<string> dataResult = new()
            {
                Success = true,
                Data = null
            };

            // Act
            bool result = dataResult.IsSuccessWithData();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void IsSuccessWithData_WithFailure_ReturnsFalse()
        {
            // Arrange
            DataResult<string> dataResult = new()
            {
                Success = false,
                ErrorMessage = "Test error"
            };

            // Act
            bool result = dataResult.IsSuccessWithData();

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void SuccessResult_ReturnsSuccessDataResult()
        {
            // Arrange
            string data = "Test";

            // Act
            DataResult<string> result = DataResult<string>.SuccessResult(data);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.Data, Is.EqualTo(data));
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void FailureResult_ReturnsFailureDataResult()
        {
            // Arrange
            string errorMessage = "Test error";

            // Act
            DataResult<string> result = DataResult<string>.FailureResult(errorMessage);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.Data, Is.Null);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMessage));
            });
        }
    }
}
