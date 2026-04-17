using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Circulo : Figuras
    {
        protected float radio;
        protected float pi = 3.1416f;
        
        public Circulo(string nombre, float radio) : base(nombre)
        {
            this.radio = radio;
        }

        public override float CalcularArea()
        {
            return (radio * radio) * pi;
        }


    }
}
