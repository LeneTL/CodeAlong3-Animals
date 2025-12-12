using System;
using System.Collections.Generic;
using System.Text;

namespace CodeAlong3
{
    internal class Animals
    {
        private string Name;
        private string Species;
        private int Age;

        public Animals(string name, string species, int age)
        {
            Name = name;
            Species = species;
            Age = age;
        }

        public void ShowAllAnimals(List<Animals> animal)
        {
            foreach (Animals animals in animal)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine($"\nNavn: {Name}\nArt: {Species}\nAlder: {Age}");
            }
        }

    }
}
