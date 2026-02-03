using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp_Collection
{
    internal class Entree
    {
        private string cle;
        private object valeur;

        public Entree(string pCle, object pValeur)
        {
            cle = pCle;
            valeur = pValeur;
        }

        public string GetCle()
        {
            return cle;
        }

        public object GetValeur()
        {
            return valeur;
        }

        public override string ToString()
        {
            return "L'objet est: " + valeur + " Et la clé est: " + cle;
        }
    }
}
