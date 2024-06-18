using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Domain
{
    public class ReleaseFilterTests
    {
        [Test]
        public void Constructor_SetsAllPropertiesDefaultOrNull()
        {
            // Arrange & Act
            ReleaseFilter filter = new();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(filter.Name, Is.Null);
                Assert.That(filter.ReleaseType, Is.Null);
                Assert.That(filter.Genre, Is.Null);
                Assert.That(filter.ArtistId, Is.Null);
                Assert.That(filter.SortField, Is.EqualTo(ReleaseSortField.Name));
                Assert.That(filter.SortOrderAsc, Is.True);
            });
        }
    }
}
