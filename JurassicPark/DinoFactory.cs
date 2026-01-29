using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using JurassicPark;

namespace JurassicPark
{
    public class DinoFactory
    {
        private Random _random = new Random();

        public List<Dinosaur> GenerateSampleDinos()
        {
            List<Dinosaur> dinos = new List<Dinosaur>();

            dinos.Add(new Triceratops
            {
                Id = 1,
                Name = "Tricy",
                Weight = 6000,
                Speed = 30,
                DangerLevel = 1
            });

            dinos.Add(new Stegosaurus
            {
                Id = 2,
                Name = "Steggy",
                Weight = 5000,
                Speed = 25,
                DangerLevel = 2
            });

            dinos.Add(new Tyrannosaurus
            {
                Id = 3,
                Name = "Rex",
                Weight = 7000,
                Speed = 35,
                DangerLevel = 3
            });

            dinos.Add(new Triceratops
            {
                Id = 4,
                Name = "Leafy",
                Weight = 5800,
                Speed = 28,
                DangerLevel = 1
            });

            dinos.Add(new Stegosaurus
            {
                Id = 5,
                Name = "Spike",
                Weight = 5200,
                Speed = 22,
                DangerLevel = 2
            });

            dinos.Add(new Tyrannosaurus
            {
                Id = 6,
                Name = "Crusher",
                Weight = 7500,
                Speed = 40,
                DangerLevel = 3
            });

            dinos.Add(new Triceratops { Id = 7, Name = "Buddy", Weight = 5900, Speed = 27, DangerLevel = 1 });
            dinos.Add(new Triceratops { Id = 8, Name = "Herby", Weight = 6100, Speed = 29, DangerLevel = 1 });
            dinos.Add(new Triceratops { Id = 9, Name = "Clover", Weight = 5700, Speed = 26, DangerLevel = 1 });

            dinos.Add(new Stegosaurus { Id = 10, Name = "Plates", Weight = 5100, Speed = 23, DangerLevel = 2 });
            dinos.Add(new Stegosaurus { Id = 11, Name = "Tank", Weight = 5400, Speed = 21, DangerLevel = 2 });
            dinos.Add(new Stegosaurus { Id = 12, Name = "Rusty", Weight = 5300, Speed = 24, DangerLevel = 2 });

            dinos.Add(new Tyrannosaurus { Id = 13, Name = "Nightfang", Weight = 7300, Speed = 38, DangerLevel = 3 });
            dinos.Add(new Tyrannosaurus { Id = 14, Name = "Bloodclaw", Weight = 7600, Speed = 41, DangerLevel = 3 });
            dinos.Add(new Tyrannosaurus { Id = 15, Name = "Ironjaw", Weight = 7100, Speed = 36, DangerLevel = 3 });
            dinos.Add(new Tyrannosaurus { Id = 16, Name = "Stormrex", Weight = 7800, Speed = 42, DangerLevel = 3 });

            return dinos;
        }
      

public List<Dinosaur> GenerateRandomDinos(int count)
        {
            List<Dinosaur> dinos = new List<Dinosaur>();

            for (int i = 1; i <= count; i++)
            {
                int type = _random.Next(3);
                Dinosaur dino;

                if (type == 0)
                {
                    dino = new Triceratops();
                    dino.DangerLevel = 1;
                }
                else if (type == 1)
                {
                    dino = new Stegosaurus();
                    dino.DangerLevel = 2;
                }
                else
                {
                    dino = new Tyrannosaurus();
                    dino.DangerLevel = 3;
                }

                dino.Id = i;
                dino.Name = "Dino" + i;
                dino.Weight = _random.Next(4000, 8000);
                dino.Speed = _random.Next(20, 45);

                dinos.Add(dino);
            }

            return dinos;
        }
    }
}
