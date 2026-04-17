using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Figuras
    {
        protected string nombreFig;

        public string nombre { get { return nombreFig; } }

        public Figuras(string nombre)
        {
            this.nombreFig = nombre;
        }

        public virtual float CalcularArea()
        {
            return 0;
        }



    }
}
