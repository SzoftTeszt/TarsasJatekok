using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TarsasRaktar.Model
{
    public class Aru
    {
        public int Id { get; set; }
        public string Megnevezes { get; set; }
        public int Darab { get; set; }

        public Aru() { }

        public Aru(int id, string megnevezes, int darab)
        {
            Id = id;
            Megnevezes = megnevezes;
            Darab = darab;
        }
        public Aru (string megnevezes, int darab)
        {            
            Megnevezes = megnevezes;
            Darab = darab;
        }
        public Aru(string sor) { 
            var adatok = sor.Split(';');
            Id = int.Parse(adatok[0]);
            Megnevezes = adatok[1];
            Darab = int.Parse(adatok[2]);
        }

        public override string ToString()
        {
            return $"{Id} - {Megnevezes}, {Darab} db";
        }

    }
}
