using CircustreinDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircustreinTests.Domain
{
    [TestClass]
    public class AnimalTests
    {
        [TestMethod]
        public void AnimalConstructor_ShouldGiveSmallAnimal1Point()
        {
            // Arrange & act
            Animal animal = new Animal("Test", AnimalSize.Small, AnimalDiet.Carnivore);

            // Assert
            Assert.AreEqual(1, animal.Points);
        }

        [TestMethod]
        public void AnimalConstructor_ShouldGiveMediumAnimal3Points()
        {
            // Arrange & act
            Animal animal = new Animal("Test", AnimalSize.Medium, AnimalDiet.Carnivore);

            // Assert
            Assert.AreEqual(3, animal.Points);
        }

        [TestMethod]
        public void AnimalConstructor_ShouldGiveLargeAnimal5Points()
        {
            // Arrange & act
            Animal animal = new Animal("Test", AnimalSize.Large, AnimalDiet.Carnivore);

            // Assert
            Assert.AreEqual(5, animal.Points);
        }
    }
}
