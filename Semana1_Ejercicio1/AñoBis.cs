using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio1
{
    internal class AñoBis
    {
        public void Bisiesto()
        {
            Console.Write("Ingrese el año a comprobar: ");
            int año = int.Parse(Console.ReadLine());

            if (año % 4 == 0 && año % 100 != 0 || año % 400 == 0)
            {
                Console.WriteLine("El año ingresado es bisiesto");
            }
            else
                Console.WriteLine("El año ingresado NO es bisiesto");

        }
    }
}
