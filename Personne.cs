using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1___Laveuse
{
    public class Personne
    {
        private Maison maison;

        public Personne(Maison laMaison)
        {
            this.maison = laMaison;
        }
        public void FaireTonLavage()
        {
            Console.WriteLine("Je fais mon lavage");

            for (int i = 0; i < maison.LesTas.Length; i++)
            {
                Console.WriteLine($"*---------Lavage{i+1}---------*");
                maison.Panier.PrendLinge(maison.LesTas[i]);
                maison.LesTas[i].Lieu = "panier";
                Console.WriteLine($"{maison.Panier.GetType().Name} : mon tas de linge :{maison.Panier.LeTas.GetType().Name} : {maison.Panier.LeTas.Couleur} {maison.Panier.LeTas.Lieu}");
                maison.Laveuse.Letas = maison.Panier.DonneLinge();
                maison.Laveuse.Letas.Lieu = "laveuse";

                if (maison.Laveuse.Letas.Couleur == "rouge")
                {
                    maison.Laveuse.Chaleur = 0;
                    maison.Laveuse.Rincage = true;
                }
                else if (maison.Laveuse.Letas.Couleur == "blanc")
                {
                    maison.Laveuse.Chaleur = 1;
                    maison.Laveuse.Rincage = false;

                }

                maison.Laveuse.Laver(maison.LesTas[i]);

                if (maison.Corde == null)
                {
                    maison.Corde = new CordeALinge();
                }
                maison.Corde.LesTas[i] = maison.Laveuse.DonneLinge();

                maison.Corde.Affiche();

                Console.WriteLine($"");


            }



        }
    }
}
