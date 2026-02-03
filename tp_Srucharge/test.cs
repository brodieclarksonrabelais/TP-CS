using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace tp_Persistance
{
    internal class test
    {
        static void Main(string[] args)
        {
            // //////////////////////////////////
            // //// ECRITURE DANS UN FICHIER ////
            // //////////////////////////////////
            try
            {
                // Instanciation du StreamWriter avec passage du nom du CheminDuFichier
                StreamWriter monStreamWriter = new StreamWriter(@"C:\Temp\Test.txt");
                // Ecriture du texte dans votre CheminDuFichier
                monStreamWriter.WriteLine("Ma toute première ligne...");
                monStreamWriter.WriteLine("Ma seconde ligne...");
                monStreamWriter.WriteLine("Ma troisième ligne...");
                // Fermeture du StreamWriter (Trés important)
                monStreamWriter.Close();
            }
            catch (Exception ex)
            {
                // Code exécuté en cas d'exception
                Console.WriteLine(ex.Message);
            }
            // //////////////////////////////////
            // //// LECTURE DANS UN FICHIER ////
            // //////////////////////////////////
            try
            {
                // Création d'une instance de StreamReader pour permettre
                // la lecture du fichier "C:\Temp\Test.txt"
                StreamReader monStreamReader = new StreamReader(@"C:\Temp\Test.txt");
                string ligne;
                // Lecture de toutes les lignes et affichage de chacune sur la page
                ligne = monStreamReader.ReadLine();
                while (ligne != null)
                {
                    Console.WriteLine(ligne);
                    ligne = monStreamReader.ReadLine();
                }
                // Fermeture du StreamReader (! Ne pas oublier)
                monStreamReader.Close();
            }
            catch (Exception ex)
            {
                // Code exécuté en cas d'exception
                Console.WriteLine("Une erreur à la lecture du fichier!");
                Console.WriteLine(ex.Message);
            }
            Console.ReadLine();
        }
    }
}
