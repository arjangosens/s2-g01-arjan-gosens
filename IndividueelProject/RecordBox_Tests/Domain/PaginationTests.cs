using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class PaginationTests
    {
        [Test]
        public void TotalPages_WhenTotalItemsIsZero_ReturnsZero()
        {
            // Arrange
            Pagination pagination = new Pagination(0, 20);

            // Act
            int totalPages = pagination.TotalPages;

            // Assert
            Assert.That(totalPages, Is.EqualTo(0));
        }

        [Test]
        public void TotalPages_WhenTotalItemsIsLessThanItemsPerPage_ReturnsOne()
        {
            // Arrange
            Pagination pagination = new Pagination(10, 20);

            // Act
            int totalPages = pagination.TotalPages;

            // Assert
            Assert.That(totalPages, Is.EqualTo(1));
        }

        [Test]
        public void TotalPages_WhenTotalItemsIsEqualToItemsPerPage_ReturnsOne()
        {
            // Arrange
            Pagination pagination = new Pagination(20, 20);

            // Act
            int totalPages = pagination.TotalPages;

            // Assert
            Assert.That(totalPages, Is.EqualTo(1));
        }

        [Test]
        public void TotalPages_WhenTotalItemsIsGreaterThanItemsPerPage_ReturnsTotalPages()
        {
            // Arrange
            Pagination pagination = new Pagination(30, 20);

            // Act
            int totalPages = pagination.TotalPages;

            // Assert
            Assert.That(totalPages, Is.EqualTo(2));
        }
    }
}
