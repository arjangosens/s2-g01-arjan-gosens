using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircustreinDomain
{
    public class Animal
    {
        private string _name;
        private AnimalSize _size;
        private AnimalDiet _diet;
        private int _points;

        public string Name { get { return _name; } }
        public AnimalSize Size { get { return _size; } }
        public AnimalDiet Diet { get { return _diet; } }
        public int Points { get { return _points; } }

        public Animal(string name, AnimalSize size, AnimalDiet diet)
        {
            _name = name;
            _size = size;
            _diet = diet;
            _points = CalculatePoints(size);
        }

        private int CalculatePoints(AnimalSize size)
        {
            int points = 0;
            switch (size)
            {
                case AnimalSize.Small:
                    points = 1;
                    break;
                case AnimalSize.Medium:
                    points = 3;
                    break;
                case AnimalSize.Large:
                    points = 5;
                    break;
            }

            return points;
        }

        public override string ToString()
        {
            return $"[{_size}] [{_diet}] {_name}";
        }
    }
}
