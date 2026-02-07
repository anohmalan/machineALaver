using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
	public class Laveuse
	{
		private TasDeLinge? letas;
		public bool Rincage { get; set; } = false;
		public int Chaleur { get; set; } = 0;

		public TasDeLinge? Letas
		{
			get { return letas; }
			set { 
				if (letas == null) 
				{
                    letas = value;
                }  
			}
		}

		public TasDeLinge? DonneLinge()
		{
			TasDeLinge? linge = letas;
			letas = null;
			return linge;
		}

		public void Affiche()
		{
            Console.WriteLine(" voici ma laveuse :");

			Console.WriteLine($"{this.GetType().Name} : {(Chaleur == 0 ? "eau froide" : "eau chaude")} rincage programmé : {(Rincage == true ? "oui" : "non")}, mon tas de linge : {(letas == null ? "null" : letas)} ");

        }
		public void Laver(TasDeLinge LeLinge)
		{
            letas = LeLinge;
			letas.Lieu = "laveuse";
			letas.Couleur = letas.Couleur;

            if (letas != null)
            {
                Console.WriteLine($"Un tas de linge dans la {letas.Lieu}");
                Console.WriteLine($"");
                Console.WriteLine($"*-------------------------*");
                Console.WriteLine($"Je lave à l'{(Chaleur == 0 ? "eau froide" : "eau chaude")} du linge {letas.Couleur} {letas.Lieu}");


                if (Rincage)
                {
                    Console.WriteLine("Je rinçe...");
                }
            }
            else
            {
                Console.WriteLine("Je ne peux pas laver, je n'ai pas de linge.");
            }
            Console.WriteLine($"");
        }

	}
}
