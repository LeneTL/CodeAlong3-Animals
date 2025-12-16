using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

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

        public void WriteInfo()
        {
            Console.WriteLine($"Navn: {Name}\nArt: {Species}\nAlder: {Age}");
        }

        public bool FindSpecies(string answer)
        {
            if (Species.Equals(answer, StringComparison.CurrentCultureIgnoreCase))
            {
                return true;
            }
            return false;

        }
    }
}
