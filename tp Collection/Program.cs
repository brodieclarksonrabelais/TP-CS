using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Collection MaCollection;
            MaCollection = new Collection();
            MaCollection.Ajouter("22", "Côtes d'armor"); // retourne True
            MaCollection.Ajouter("35", "Ille Et Vilaine"); // retourne True
            MaCollection.Ajouter("29", "Finistère"); // retourne True
            MaCollection.Ajouter("56", "Morbihan"); // retourne True



            Console.WriteLine(MaCollection.Supprimer("22")); // retourne True
            Console.WriteLine(MaCollection.Supprimer("35")); // retourne True
            Console.WriteLine(MaCollection.Supprimer("45")); // retourne False
            Console.WriteLine(MaCollection.ToString());
            Console.ReadLine();
        }
    }
}
