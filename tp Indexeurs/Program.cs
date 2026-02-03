using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace tp_Indexeurs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choix;
            Hashtable Catalogue = new Hashtable();
        do {
            
            Console.WriteLine("\n1. Ajouter un produit au catalogue\r\n\r\n2. Augmenter le prix HT d'un produit\r\n\r\n3. Baisser le prix HT d'un produit\r\n\r\n4. Modifier le taux de TVA d'un produit\r\n\r\n5. Augmenter tous les produits du catalogue\r\n\r\n6. Supprimer un produit du catalogue\r\n\r\n7. Afficher toutes les informations sur tous les produits (inc. Prix TTC)\r\n\r\n8. Afficher toutes les informations sur un produit (inc. Prix TTC)\r\n\r\n9. Vider le catalogue\r\n\r\n10. Quitter");
            choix = int.Parse(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        string designation;
                        double prixHorsTaxes;
                        double tauxDeTVA;
                        string reference;
                        Console.WriteLine("Saisir la désignation du produit.");
                        designation = Console.ReadLine();
                        Console.WriteLine("Saisir le prix HT du produit.");
                        prixHorsTaxes = double.Parse(Console.ReadLine());
                        Console.WriteLine("Saisir le taux de TVA du produit.");
                        tauxDeTVA = double.Parse(Console.ReadLine());
                        Console.WriteLine("Saisir la référence du produit.");
                        reference = Console.ReadLine();
                        Produit objetCatalogue = new Produit(designation, prixHorsTaxes, tauxDeTVA);
                        Catalogue.Add(reference, objetCatalogue);
                        break;
                    case 2:
                        double pourcentageHausse;
                        Console.WriteLine("\n Saisissez le pourcentage d'augmentation. ");
                        pourcentageHausse = double.Parse(Console.ReadLine());
                        string cleHausse;
                        Console.WriteLine("Saisir la référence du produit.");
                        cleHausse = Console.ReadLine();
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            if ((string)entrée.Key == cleHausse)
                            {
                                ((Produit)entrée.Value).AugmenterPrix(pourcentageHausse);
                                break;
                            }
                        }
                        break;
                    case 3:
                        double pourcentageBaisse;
                        Console.WriteLine("\n Saisissez le pourcentage de réduction. ");
                        pourcentageBaisse = double.Parse(Console.ReadLine());
                        string cleBaisse;
                        Console.WriteLine("Saisir la référence du produit.");
                        cleBaisse = Console.ReadLine();
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            if ((string)entrée.Key == cleBaisse)
                            {
                                ((Produit)entrée.Value).AugmenterPrix(pourcentageBaisse);
                                break;
                            }
                        }
                        break;
                    case 4:
                        double taux;
                        Console.WriteLine("\n Saisissez le taux de TVA. ");
                        taux = double.Parse(Console.ReadLine());
                        string cleTaux;
                        Console.WriteLine("Saisir la référence du produit.");
                        cleTaux = Console.ReadLine();
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            if ((string)entrée.Key == cleTaux)
                            {
                                ((Produit)entrée.Value).SetTauxTVA(taux);
                                break;
                            }
                        }
                        break;
                    case 5:
                        double hausseGlobale;
                        Console.WriteLine("\n Saisissez le pourcentage d'augmentation. ");
                        hausseGlobale = double.Parse(Console.ReadLine());
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            ((Produit)entrée.Value).AugmenterPrix(hausseGlobale);
                        }
                        break;
                    case 6:
                        string cleSupr;
                        Console.WriteLine("Saisir la référence du produit à supprimer.");
                        cleSupr = Console.ReadLine();
                        if (Catalogue.ContainsKey(cleSupr))
                        { 
                            Console.WriteLine("Présent dans la collection");
                            Catalogue.Remove(cleSupr);
                        }
                        else
                            Console.WriteLine("Absent de la collection");

                        Console.WriteLine("Le produit a été suprimmé");
                        break;
                    case 7:
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            Console.WriteLine("Référence du produit. " + entrée.Key);
                            Console.WriteLine("Désignation du produit. " + ((Produit)entrée.Value).GetDesignation());
                            Console.WriteLine("Prix HT du produit. " + ((Produit)entrée.Value).GetPrixHT());
                            Console.WriteLine("Taux de TVA du produit. " + ((Produit)entrée.Value).GetTauxTVA());
                            Console.WriteLine("Prix TTC du produit. " + ((Produit)entrée.Value).GetPrixTTC());
                        }
                        break;
                    case 8:
                        string cleAffich;
                        Console.WriteLine("Saisir la référence du produit à afficher.");
                        cleAffich = Console.ReadLine();
                        foreach (DictionaryEntry entrée in Catalogue)
                        {
                            if (Catalogue.ContainsKey(cleAffich))
                            {
                                Console.WriteLine("Référence du produit. " + entrée.Key);
                                Console.WriteLine("Désignation du produit. " + ((Produit)entrée.Value).GetDesignation());
                                Console.WriteLine("Prix HT du produit. " + ((Produit)entrée.Value).GetPrixHT());
                                Console.WriteLine("Taux de TVA du produit. " + ((Produit)entrée.Value).GetTauxTVA());
                                Console.WriteLine("Prix TTC du produit. " + ((Produit)entrée.Value).GetPrixTTC());
                                break;
                            }
                        }
                        break;
                    case 9:
                        Catalogue.Clear();
                        Console.WriteLine("Le contenu du catalogue a été vidé.");
                        break;
                    case 10:
                        Console.WriteLine("Vous quittez le programme.");
                        break;
                    default:
                        Console.WriteLine("Saisissez un choix valide.");
                        break;
                }
            } while (choix != 10);
        }
    }
}
