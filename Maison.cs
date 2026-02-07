using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
    public class Maison
    {
        public CordeALinge Corde { get; set; }
        public Personne Personne { get; set; }
        public Laveuse Laveuse { get; set; } 
        public Panier Panier { get; set; } = new Panier();
        public TasDeLinge[] LesTas { get; set; } = new TasDeLinge[2];

        public Maison() {
            Personne personne = new Personne(this);

            LesTas[0] = new TasDeLinge("rouge");
            LesTas[1] = new TasDeLinge("blanc");
        }
        public void Affiche()
        {
            Console.WriteLine($"");
            Console.WriteLine("Maison :");
            Console.WriteLine(" voici mes tas de linge :");
            for (int i = 0; i < LesTas.Length; i++)
            {
                LesTas[i].Affiche();
            }
            Laveuse.Affiche();
            
            if (Corde != null)
            {
                Corde.Affiche();
            }
            Panier.Affiche();


        }

    }
}
