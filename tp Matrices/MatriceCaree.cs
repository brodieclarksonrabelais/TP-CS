using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp_Matrices
{
    internal class MatriceCarree
    {
        private int[,] coeff;
        private int ordre;

        public MatriceCarree(int pOrdre, int pMin, int pMax)
        {
            Random rand = new Random();
            ordre = pOrdre;
            coeff = new int[ordre, ordre];
            for (int i = 0; i < ordre; i++)
            {
                for (int j = 0; j < ordre; j++)
                {
                    coeff[i, j] = rand.Next(pMin, pMax);
                }
            }
        }

        public MatriceCarree(int[,] pTableau)
        {
            int[,] tab = pTableau;
            ordre = pTableau.GetLength(0);
        }


        public MatriceCarree MuliplierParScalaire(int scalaire)
        {
            int[,] tabMS = new int[ordre, ordre];
            for (int i = 0; i < ordre; i++)
            {
                for (int j = 0; j < ordre; j++)
                {
                    tabMS[i,j] = coeff[i, j] * scalaire;
                }
            }
            return new MatriceCarree(tabMS);
        }

        public MatriceCarree Addition(MatriceCarree m)
        {
            int[,] tabA = new int[ordre, ordre];
            for (int i = 0; i < ordre; i++)
            {
                for (int j = 0; j < ordre; j++)
                {
                    tabA = tabA[i, j] + m[i, j];
                }
            }
            return new MatriceCarree(tabA) ;
        }

        public MatriceCarree Soustraction(MatriceCarree m)
        {
            int[,] tabS = new int[ordre, ordre];
            for (int i = 0; i < ordre; i++)
            {
                for (int j = 0; j < ordre; j++)
                {
                    tabS = tabS[i, j] - m[i, j];
                }
            }
            return new MatriceCarree(tabS);
        }

        public MatriceCarree Multiplication(MatriceCarree m)
        {
            int[,] tabM = new int[ordre, ordre];

            return new MatriceCarree(tabM);
        }

        public void Transposer()
        {
            int[,] tabT = new int[ordre, ordre];
            for (int i = 0; i < ordre; i++)
            {
                for (int j = 0; j < ordre; j++)
                {
                    tabT[i, j] = coeff[j, i];
                }
            }
        }

        override string ToString()
        {
            return ;
        }
    }
}
