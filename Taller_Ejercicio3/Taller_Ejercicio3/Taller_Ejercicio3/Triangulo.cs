using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Triangulo : Figuras
    {
        protected float baseTri;
        protected float alturaTri;

        public Triangulo(string nombre, float baseTri, float alturaTri) : base(nombre)
        {
            this.baseTri = baseTri;
            this.alturaTri = alturaTri;
        }

        public override float CalcularArea()
        {
            return (baseTri * alturaTri) / 2;
        }



    }
}
