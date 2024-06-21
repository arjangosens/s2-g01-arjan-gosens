using RecordBox_Domain.Entities;

namespace RecordBox_Tests.Domain
{
    public class ResultTests
    {
        [Test]
        public void SuccessResult_ReturnsSuccessResult()
        {
            // Arrange & Act
            Result result = Result.SuccessResult();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.True);
                Assert.That(result.ErrorMessage, Is.Null);
            });
        }

        [Test]
        public void FailureResult_WithErrorMessage_ReturnsFailureResult()
        {
            // Arrange
            string errorMessage = "Test error message";

            // Act
            Result result = Result.FailureResult(errorMessage);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Is.EqualTo(errorMessage));
            });
        }
    }
}
