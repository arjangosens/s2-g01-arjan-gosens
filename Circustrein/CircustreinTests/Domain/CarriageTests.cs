using CircustreinDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircustreinTests.Domain
{
    [TestClass]
    public class CarriageTests
    {
        [TestMethod]
        public void CarriageConstructor_ShouldCreateEmptyCarriage()
        {
            // Arrange & act
            Carriage carriage = new Carriage();

            // Assert
            Assert.AreEqual(0, carriage.Herbivores.Count);
            Assert.IsNull(carriage.Carnivore);
        }
    }
}
