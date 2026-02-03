using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tp1_C_
{
    public class Complexe
    {
        private double x;
        private double y;

        public Complexe(double nouvX, double nouvY)
        // ! ! CONSTRUCTEUR ! !
        {
            x = nouvX;
            y = nouvY;

        }

        public Complexe()
        // ! ! CONSTRUCTEUR ! !
        {
            x = 0;
            y = 0;
        }
        public double GetPartieReelle()
        {
            return x;
        }

        public double GetPartieImaginaire()
        {
            return y;
        }
        public Complexe Addition(Complexe nombre)
        {
            Complexe c;
            x = x + nombre.x;
            y = y + nombre.y;
            c = new Complexe(x, y);
            return c;
        }
        public Complexe Soustraction(Complexe nombre)
        {
            Complexe c;
            x = x - nombre.x;
            y = y - nombre.y;
            c = new Complexe(x, y);
            return c;
        }
        public Complexe Produit(Complexe nombre)
        {
            Complexe c;
            x = x * nombre.x - y * nombre.y;
            y = x * nombre.y + nombre.x * y;
            c = new Complexe(x, y);
            return c;
        }
        public Complexe Inverse()
        {
            Complexe c;
            x = x / (Math.Pow(x, 2) + Math.Pow(y, 2));
            y = -y / (Math.Pow(x, 2) + Math.Pow(y, 2));
            c = new Complexe(x, y);

            return c;
        }

        public double GetModule()
        {
            double module;
            module = Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2));
            return module;
        }

        public override string ToString()
        {
            return "\n Partie réelle : " + x + "\n Partie imaginaire : " + y;
        }
    }
}
