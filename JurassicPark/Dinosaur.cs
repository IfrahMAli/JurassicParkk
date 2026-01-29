using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JurassicPark
{
    public class Dinosaur
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Weight { get; set; }
        public int Speed { get; set; }
        public int DangerLevel { get; set; } 

      
        public string DisplayName
        {
            get { return Name + " (" + Id + ")"; }
        }

      
        public string TypeName
        {
            get { return GetType().Name; }
        }

        public virtual string MakeSound()
        {
            return "Dinosaurieljud";
        }
    }
}
