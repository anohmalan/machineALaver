using TP1___Laveuse;


namespace TP1___Laveuse
{
    internal class Program
    {
        static void Main(string[] args)
        {

           Maison maison = new Maison();
            Laveuse laveuse = new Laveuse();
            maison.Laveuse = laveuse;

            Personne personne = new Personne(maison);

            personne.FaireTonLavage();

            maison.Affiche();

        }
    }
}
