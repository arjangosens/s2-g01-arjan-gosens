using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircustreinDomain
{
    public class Carriage
    {
        private Animal? _carnivore;
        private List<Animal> _herbivores;
        private readonly int _capacity;
        private int _capacityLeft;

        public Animal? Carnivore { get => _carnivore; }
        public List<Animal> Herbivores { get => _herbivores; }
        public int Capacity { get => _capacity; }
        public int CapacityLeft { get => _capacityLeft; }

        public Carriage()
        {
            _capacity = 10;
            _capacityLeft = _capacity;
            _herbivores = [];
        }

        public void AddAnimal(Animal animal)
        {
            if (animal.Diet == AnimalDiet.Carnivore)
            {
                if (_carnivore == null)
                {
                    _carnivore = animal;
                    _capacityLeft -= animal.Points;
                }
            }
            else
            {
                if (_capacityLeft >= animal.Points)
                {
                    _herbivores.Add(animal);
                    _capacityLeft -= animal.Points;
                }
            }
        }

        public bool CanAddAnimal(Animal animal)
        {
            bool canAddAnimal = false;

            if (animal.Diet == AnimalDiet.Carnivore)
            {
                canAddAnimal = _carnivore == null;
            }
            else
            {
                bool hasEnoughCapactiy = _capacityLeft >= animal.Points;

                if (_carnivore != null)
                {
                    canAddAnimal = hasEnoughCapactiy && _carnivore.Size < animal.Size;
                }
                else
                {
                    canAddAnimal = hasEnoughCapactiy;
                }
            }

            return canAddAnimal;
        }
    }
}
