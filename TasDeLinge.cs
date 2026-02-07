using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
    public class TasDeLinge
    {
        public string Lieu { get; set; }
        public string Couleur { get; set; }

        public TasDeLinge(string color) {
            Couleur = color;
            Lieu = "lit";
        }
        public void Affiche()
        {
            Console.WriteLine($"{this.GetType().Name} : {Couleur} {Lieu} ");
        }
    }
}
