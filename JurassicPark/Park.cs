using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JurassicPark;

namespace JurassicPark
{
    public class Park
    {
        private List<Dinosaur> _dinosaurs;

        public List<Enclosure> Enclosures { get; set; }
        public List<Dinosaur> WildDinosaurs { get; set; }

        public Park()
        {
            DinoFactory factory = new DinoFactory();

           
            _dinosaurs = factory.GenerateSampleDinos();
          

            Enclosures = new List<Enclosure>();
            WildDinosaurs = new List<Dinosaur>();

            CreateEnclosures();
            DistributeDinosaurs();
        }


        private void CreateEnclosures()
        {
            Enclosures.Add(new Enclosure
            {
                Name = "Lugn bur",
                Capacity = 10,
                Level = 1
            });

            Enclosures.Add(new Enclosure
            {
                Name = "Mellan bur",
                Capacity = 10,
                Level = 2
            });

            Enclosures.Add(new Enclosure
            {
                Name = "Hög säkerhet",
                Capacity = 10,
                Level = 3
            });
        }





        private void DistributeDinosaurs()
        {
            int index = 0;

            while (index < _dinosaurs.Count)
            {
                Dinosaur dino = _dinosaurs[index];
                bool placed = false;

                int i = 0;
                while (i < Enclosures.Count && placed == false)
                {
                    if (Enclosures[i].TryAdd(dino))
                    {
                        placed = true;
                        _dinosaurs.RemoveAt(index);
                    }
                    else
                    {
                        i++;
                    }
                }

                if (placed == false)
                {
                    WildDinosaurs.Add(dino);
                    _dinosaurs.RemoveAt(index);
                }
            }
        }

       
        public List<Dinosaur> PowerOutage()
        {
            List<Dinosaur> escaped = new List<Dinosaur>();
            Random random = new Random();

            foreach (Enclosure enclosure in Enclosures)
            {
                int index = 0;

                while (index < enclosure.Animals.Count)
                {
                    Dinosaur dino = enclosure.Animals[index];
                    int chance = random.Next(100); 

                    bool runAway = false;

                    if (dino.DangerLevel == 1 && chance < 20) runAway = true;
                    else if (dino.DangerLevel == 2 && chance < 55) runAway = true;
                    else if (dino.DangerLevel == 3 && chance < 75) runAway = true;

                    if (runAway)
                    {
                        escaped.Add(dino);
                        WildDinosaurs.Add(dino);
                        enclosure.Animals.RemoveAt(index);
                    }
                    else
                    {
                        index++;
                    }
                }
            }

            return escaped;
        }
        public List<Dinosaur> GetAllDinosaurs()
        {
            List<Dinosaur> all = new List<Dinosaur>();

            foreach (Enclosure e in Enclosures)
            {
                foreach (Dinosaur d in e.Animals)
                {
                    all.Add(d);
                }
            }

            foreach (Dinosaur d in WildDinosaurs)
            {
                all.Add(d);
            }

            return all;
        }
    }
}
