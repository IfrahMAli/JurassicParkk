using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JurassicPark
{
    public class Enclosure
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int Level { get; set; } 
        public List<Dinosaur> Animals { get; set; }

        public Enclosure()
        {
            Animals = new List<Dinosaur>();
        }

        public bool TryAdd(Dinosaur dinosaur)
        {
            if (Animals.Count >= Capacity)
                return false;

            if (dinosaur.DangerLevel > Level)
                return false;

            Animals.Add(dinosaur);
            return true;
        }
    }
}