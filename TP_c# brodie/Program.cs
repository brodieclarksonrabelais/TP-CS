using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tp1_C_
{
    internal class Test
    {
        static Complexe SaisirComplexe()
        {
            Complexe z;
            double x;
            double y;
            Console.WriteLine("Entrez la partie réelle du nombre");
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Entrez la partie imaginaire du nombre");
            y = Convert.ToInt32(Console.ReadLine());
            z = new Complexe(x, y);
            return z;
        }
        static void Main(string[] args)
        {
            int max = 5;
            int choix;
            int posLibre = 0;
            Complexe[] tabComplexe = new Complexe[max];
            do
            {
                Complexe a;
                Complexe b;
                Complexe z;
                double module;
                Console.WriteLine("\n 1. Afficher la somme de deux nombres complexes saisis par l’utilisateur\n   2. Afficher la soustraction de deux nombres complexes saisis par l’utilisateur\n   3. Afficher le produit de deux nombres complexes saisis par l’utilisateur\n   4. Afficher l’inverse d’un nombre complexe saisi par l’utilisateur\r\n   5. Afficher le module d’un nombre complexe saisi par l’utilisateur\r\n   6. Ajouter un Complexe dans un tableau\n   7. Faire la somme des nombres complexes du tableau.\n   8. Quitter\n");
                Console.WriteLine("\n Saissez votre choix :");
                choix = Convert.ToInt32(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        Console.WriteLine("Saisissez un premier nombre complexe.");
                        a = SaisirComplexe();
                        Console.WriteLine("Saisissez un second nombre complexe.");
                        b = SaisirComplexe();
                        z = a.Addition(b);
                        Console.WriteLine("Voici la somme des deux nombres complexes: " + Convert.ToString(z));

                        break;
                    case 2:
                        Console.WriteLine("Saisissez un premier nombre complexe.");
                        a = SaisirComplexe();
                        Console.WriteLine("Saisissez un second nombre complexe.");
                        b = SaisirComplexe();
                        z = a.Soustraction(b);
                        Console.WriteLine("Voici la soustraction des deux nombres complexes: " + z.ToString());
                        break;
                    case 3:
                        Console.WriteLine("Saisissez un premier nombre complexe.");
                        a = SaisirComplexe();
                        Console.WriteLine("Saisissez un second nombre complexee.");
                        b = SaisirComplexe();
                        z = a.Produit(b);
                        Console.WriteLine(" Voici le produit des deux nombres complexes: " + z.ToString());
                        break;
                    case 4:
                        Console.WriteLine("Saisissez un premier nombre complexe.");
                        a = SaisirComplexe();
                        z = a.Inverse();
                        Console.WriteLine("Voici l'inverse de votre nombre complexe: " + z.ToString()); ;
                        break;
                    case 5:
                        Console.WriteLine("Saisissez un premier nombre complexe.");
                        a = SaisirComplexe();
                        module = a.GetModule();
                        Console.WriteLine("Voici le module de votre nombre complexe: " + module.ToString()); ;
                        break;
                    case 6:
                        if (posLibre >= max & posLibre < 0)
                        {
                            Console.WriteLine("Le tableau est plein.");
                        }
                        else
                        {
                            Console.WriteLine("Saisissez le nombre complexe que vous voulez ajouter au tableau. \n");
                            a = SaisirComplexe();
                            tabComplexe[posLibre] = a;
                            posLibre += 1;
                        }
                        break;
                    case 7:
                        Complexe somme;
                        double x0 = 0;
                        double y0 = 0;
                        somme = new Complexe(x0, y0);
                        for (int i = 0; i < posLibre; i++)
                        {
                            somme = somme.Addition(tabComplexe[i]);
                        }
                        Console.WriteLine("La somme des valeurs du tableau est :" + somme.ToString());
                        break;
                    case 8:
                        Console.WriteLine("\n Vous quittez le programme.");
                        break;
                    default:
                        Console.WriteLine("\n Le votre choix ne figure pas dans la liste des choix.");
                        break;
                }
            } while (choix != 8);
        }
    }
}
