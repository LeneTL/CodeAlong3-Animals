using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Xml.Linq;
namespace CodeAlong3
{
    internal class Run
    {
        public AnimalList list = new AnimalList();
        public void Start()
        {
           
            Meny();
            MenyAnswer();
        }

        public void Meny()
        {
            Console.WriteLine("1. Legge til nytt dyr");
            Console.WriteLine("2. Se alle dyr");
            Console.WriteLine("3. Søke etter art");
        }

        public void MenyAnswer()
        {
            string answer = Console.ReadLine();
            Console.Clear();
            switch (answer)
            {
                case "1":
                    AddAnimals();
                    break;
                case "2":
                    ShowAllAnimals();
                    break;
                case "3":
                    SearchForSpecies();
                    break;
                default:
                    Console.WriteLine("Vennligst skriv 1, 2 eller 3");
                    Start();
                    break;
            }
            Start();

        }

        public void AddAnimals()
        {
            Console.WriteLine("Navn:");
            string name = Console.ReadLine();
            Console.WriteLine("Art:");
            string species = Console.ReadLine();
            Age:
            Console.WriteLine("Alder:");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Vennligst skriv inn et nummer");
                goto Age;
            }
            list.animalList.Add(new Animals(name, species, age));
            Console.Clear();
            Console.WriteLine($"Du har lagt inn:\nNavn: {name}\nArt: {species}\nAlder: {age}");
            Thread.Sleep(3000);
            Console.Clear();
        }

        public void ShowAllAnimals()
        {
            foreach (Animals animals in list.animalList)
            {
                Console.WriteLine("---------------------");
                animals.WriteInfo();


            }
            Console.WriteLine("---------------------");
        }

        public void SearchForSpecies()
        {
            string answer = Console.ReadLine();
            bool match = false;
            foreach (Animals animals in list.animalList)
            {
            
                if (animals.FindSpecies(answer))
                {   Console.WriteLine("---------------------");
                    animals.WriteInfo();
                    match = true;
                }
            }

            if (match == false)
            {
                Console.WriteLine($"{answer} er ikke en art i vår database");
            }
            Console.WriteLine("---------------------");
        }
    }
}
