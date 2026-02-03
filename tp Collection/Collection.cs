using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp_Collection
{
    internal class Collection
    {
        public const int MAX = 10;
        private Entree[] tableau = new Entree[MAX];
        private int posLibre;
        Entree e;

        public Collection()
        {
            posLibre = 0;
        }

        public bool Ajouter(string cle, object valeur)
        {
            if (posLibre >= MAX)
            {
                return false;
            }
            else
            {
                tableau[posLibre] = new Entree(cle, valeur);
                posLibre++;
                return true;
            }
        }

        public object Retourner(string cle)
        {
            object res = new Entree("", "");
            for (int i = 0; i <= posLibre - 1; i++)
            {
                if (tableau[i].GetCle() == cle)
                {
                    res = tableau[i];
                    break;
                }
                else
                {
                    res = null;
                }
            }
            return res;
        }


        public bool Supprimer(string cle)
        {
            int indice = 0;
            if (posLibre <= 0)
            {
                return false;
            }
            for (int i = 0;i <= posLibre - 1;i++)
            {
                if (tableau[i].GetCle() == cle)
                {
                    indice = i;
                }
                for (int j = indice; j < posLibre - 1; j++)
                {
                    tableau[j] = tableau[j + 1];
                }
            }
            posLibre--;
            return true;
        }

        public bool Existe(string cle)
        {
            for (int i = 0; i <= posLibre - 1; i++)
            {
                if (tableau[i].GetCle() == cle)
                {
                    return true;
                }
            }
            return false;
        }

        public void Vider()
        {
            posLibre = 0;
        }

        public int NombreDElements()
        {
            return posLibre;
        }

        public override string ToString()
        {
            string toutTab = "";
            for (int i = 0; i <= posLibre - 1; i++)
            {
                toutTab += tableau[i].GetCle() + " , " + tableau[i].GetValeur().ToString() + "\n";
            }
            return toutTab;
        }
    }
}
