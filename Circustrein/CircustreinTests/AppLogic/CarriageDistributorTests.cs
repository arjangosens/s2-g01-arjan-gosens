using CircustreinAppLogic;
using CircustreinDomain;

namespace CircustreinTests.AppLogic
{
    [TestClass]
    public class CarriageDistributorTests
    {
        [TestMethod]
        public void SortAnimalsBySize_ShouldSortAnimalsFromLargeToSmall()
        {
            // Arrange
            List<Animal> animals = new List<Animal>() {
                new Animal("Small", AnimalSize.Small, AnimalDiet.Herbivore),
                new Animal("Medium", AnimalSize.Medium, AnimalDiet.Carnivore),
                new Animal("Large", AnimalSize.Large, AnimalDiet.Herbivore),
            };

            // Act
            animals = CarriageDistributor.SortAnimalsBySize(animals);

            // Assert
            Assert.AreEqual(3, animals.Count);
            Assert.AreEqual(AnimalSize.Large, animals[0].Size);
            Assert.AreEqual(AnimalSize.Medium, animals[1].Size);
            Assert.AreEqual(AnimalSize.Small, animals[2].Size);
        }

        [TestMethod]
        public void GetAnimalsByDiet_ShouldReturnAnimalsWithGivenDiet()
        {
            // Arrange
            List<Animal> animals = new List<Animal>()
            {
                new Animal("Herbivore A", AnimalSize.Small, AnimalDiet.Herbivore),
                new Animal("Carnivore A", AnimalSize.Medium, AnimalDiet.Carnivore),
                new Animal("Herbivore B", AnimalSize.Large, AnimalDiet.Herbivore),
            };

            // Act
            List<Animal> herbivores = CarriageDistributor.GetAnimalsByDiet(animals, AnimalDiet.Herbivore);
            List<Animal> carnivores = CarriageDistributor.GetAnimalsByDiet(animals, AnimalDiet.Carnivore);

            // Assert
            Assert.AreEqual(2, herbivores.Count);
            Assert.AreEqual(1, carnivores.Count);
            Assert.AreEqual(AnimalDiet.Herbivore, herbivores[0].Diet);
            Assert.AreEqual(AnimalDiet.Herbivore, herbivores[1].Diet);
            Assert.AreEqual(AnimalDiet.Carnivore, carnivores[0].Diet);
        }

        [TestMethod]
        public void DistributeAnimals_ShouldPutLargeCarnivoresAlone()
        {
            // Arrange
            List<Animal> animals = new List<Animal>()
            {
                new Animal("Large Carnivore", AnimalSize.Large, AnimalDiet.Carnivore),
                new Animal("Large Carnivore", AnimalSize.Large, AnimalDiet.Carnivore),
                new Animal("Large Carnivore", AnimalSize.Large, AnimalDiet.Carnivore),
            };

            // Act
            List<Carriage> carriages = CarriageDistributor.DistributeAnimals(animals);

            // Assert
            Assert.AreEqual(3, carriages.Count);
            Assert.AreEqual(0, carriages[0].Herbivores.Count);
            Assert.IsNotNull(carriages[0].Carnivore);
            Assert.AreEqual(0, carriages[1].Herbivores.Count);
            Assert.IsNotNull(carriages[1].Carnivore);
            Assert.AreEqual(0, carriages[2].Herbivores.Count);
            Assert.IsNotNull(carriages[2].Carnivore);
        }

        [TestMethod]
        public void DistributeAnimals_ShouldPutCarnivoreWithLargerHerbivores()
        {
            // Arrange
            List<Animal> animals = new List<Animal>()
            {
                new Animal("Small Carnivore", AnimalSize.Small, AnimalDiet.Carnivore),
                new Animal("Small Herbivore", AnimalSize.Small, AnimalDiet.Herbivore),
                new Animal("Medium Herbivore", AnimalSize.Medium, AnimalDiet.Herbivore),
                new Animal("Large Herbivore", AnimalSize.Large, AnimalDiet.Herbivore),
            };

            // Act
            List<Carriage> carriages = CarriageDistributor.DistributeAnimals(animals);

            // Assert
            Assert.AreEqual(2, carriages.Count);
            Assert.AreEqual(2, carriages[0].Herbivores.Count);
            Assert.IsNotNull(carriages[0].Carnivore);
            Assert.AreEqual(1, carriages[1].Herbivores.Count);
            Assert.AreEqual(AnimalSize.Small, carriages[1].Herbivores[0].Size);
            Assert.IsNull(carriages[1].Carnivore);
        }

        public void DistributeAnimals_ShouldPutHerbivoresTogether()
        {
            // Arrange
            List<Animal> animals = new List<Animal>() { 
                new Animal("Small Herbivore A", AnimalSize.Small, AnimalDiet.Herbivore),
                new Animal("Small Herbivore B", AnimalSize.Small, AnimalDiet.Herbivore),
                new Animal("Medium Herbivore", AnimalSize.Medium, AnimalDiet.Herbivore),
                new Animal("Large Herbivore", AnimalSize.Large, AnimalDiet.Herbivore),
            };

            // Act
            List<Carriage> carriages = CarriageDistributor.DistributeAnimals(animals);

            // Assert
            Assert.AreEqual(1, carriages.Count);
        }
    }
}