using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
    public class Panier
    {
        public TasDeLinge? LeTas { get; private set; }

        public void PrendLinge(TasDeLinge leTas)
        {
            LeTas = leTas;
        }
        public TasDeLinge? DonneLinge()
        {
            TasDeLinge?  tas = LeTas;
            LeTas = null;
            return tas;
        }

        public void Affiche()
        {
            Console.WriteLine(" voici mon panier : ");
            Console.WriteLine($"{this.GetType().Name} : mon tas de linge : {(LeTas == null ? "null" : LeTas)} ");
        }
    }
}
