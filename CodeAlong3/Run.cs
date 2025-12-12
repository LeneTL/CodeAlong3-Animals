using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CodeAlong3
{
    internal class Run
    {
        public List<Animals> animal = new List<Animals>();
        public void Start()
        {
            Console.WriteLine("1. Legge til nytt dyr:");
            Console.WriteLine("2. Se alle dyr");
            Console.WriteLine("3. Søke etter art");
            string answer = Console.ReadLine();
            Console.Clear();
            switch (answer)
            {
                case "1":
                    AddAnimals();
                    break;
                case "2":
                    Animals.ShowAllAnimals(animal);
                    break;
                case "3":

                    break;
                default:
                    Console.WriteLine("Vensligst skriv 1, 2 eller 3");
                    Start();
                    break;
            }
            
            

            Start();

        }

        public void AddAnimals()
        {
            Console.WriteLine("Venligst skriv inn navn");
            string name = Console.ReadLine();
            Console.WriteLine("Venligst skriv inn art");
            string species = Console.ReadLine();
            Console.WriteLine("Venligst skriv inn alder");
            int age = Convert.ToInt32(Console.ReadLine());
            animal.Add(new Animals(name, species, age));
            Console.Clear();
            Console.WriteLine($"Du har lagt inn:\nNavn: {name}\nArt: {species}\nAlder: {age}");
        }

        
    }
}
