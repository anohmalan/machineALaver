using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
    public class CordeALinge
    {
        public TasDeLinge[] LesTas { get; set; } = new TasDeLinge[3] ;

        public void Affiche() {
            Console.WriteLine($"*-------------------------*");
            Console.Write($"{this.GetType().Name} : ");
            Console.WriteLine(" voici mes tas de linge ");
            for (int i = 0; i < LesTas.Length; i++)
            {
                
                if (LesTas[i] != null)
                {
                    LesTas[i].Lieu = "corde";
                    
                    LesTas[i].Affiche();
                }
                else
                {
                    Console.WriteLine($"null");
                }
            }


        }
    }
}
