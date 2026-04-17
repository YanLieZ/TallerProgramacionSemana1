using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Rectangulo : Figuras
    {

        protected float b;
        protected float h;

        public Rectangulo(string nombre, float b, float h) : base(nombre)
        {
            this.b = b;
            this.h = h;
        }

        public override float CalcularArea()
        {
            return b * h;
        }



    }
}
