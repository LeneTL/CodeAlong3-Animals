using System;
using System.Collections.Generic;
using System.Text;

namespace CodeAlong3
{
    internal class AnimalList
    {
        public List<Animals> animalList;

        public AnimalList()
        {
            //temporary to test
            animalList = new List<Animals>();
            animalList.Add(new Animals("Kåre", "Katt", 10));
            animalList.Add(new Animals("Luzy", "Katt", 8));
            animalList.Add(new Animals("Bob", "Ugle", 5));
            animalList.Add(new Animals("Bjarne", "Bjørn", 12));
            animalList.Add(new Animals("Katsu", "Hund", 1));
            animalList.Add(new Animals("Shee", "Engel", 4));
            animalList.Add(new Animals("Ponyo", "Hund", 3));
            //

        }
    }
}
