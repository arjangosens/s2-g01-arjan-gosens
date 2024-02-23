using CircustreinDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircustreinAppLogic
{
    public static class CarriageDistributor
    {
        public static List<Carriage> DistributeAnimals(List<Animal> animals)
        {
            List<Carriage> carriages = new List<Carriage>();
            animals = SortAnimalsBySize(animals);
            List<Animal> carnivores = GetAnimalsByDiet(animals, AnimalDiet.Carnivore);
            List<Animal> herbivores = GetAnimalsByDiet(animals, AnimalDiet.Herbivore);

            while (carnivores.Count > 0 || herbivores.Count > 0)
            {
                Carriage carriage = new Carriage();

                if (carnivores.Count > 0)
                {
                    carriage.AddAnimal(carnivores[0]);
                    carnivores.RemoveAt(0);
                }

                if (herbivores.Count > 0)
                {
                    List<Animal> herbivoresWithoutCarriage = new List<Animal>();
                    foreach (Animal herbivore in herbivores)
                    {
                        if (carriage.CanAddAnimal(herbivore))
                        {
                            carriage.AddAnimal(herbivore);
                        } else
                        {
                            herbivoresWithoutCarriage.Add(herbivore);
                        }
                    }

                    herbivores = herbivoresWithoutCarriage;
                }

                carriages.Add(carriage);
            }

            return carriages;
        }

        public static List<Animal> SortAnimalsBySize(List<Animal> animals)
        {
            return animals.OrderByDescending(a => a.Size).ToList();
        }

        public static List<Animal> GetAnimalsByDiet(List<Animal> animals, AnimalDiet diet)
        {
            return animals.Where(a => a.Diet == diet).ToList();
        }
    }
}
