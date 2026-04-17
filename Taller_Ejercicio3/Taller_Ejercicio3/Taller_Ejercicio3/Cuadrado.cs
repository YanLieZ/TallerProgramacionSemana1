using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Cuadrado : Figuras
    {
        protected float ladoCuadrado;

        public Cuadrado(string nombre, float ladoCuadrado) : base(nombre)
        {
            this.ladoCuadrado = ladoCuadrado;
        }

        public override float CalcularArea()
        {
            return ladoCuadrado * ladoCuadrado;
        }



    }
}
