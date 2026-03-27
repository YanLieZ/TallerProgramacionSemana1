using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            FigurasGeometricas figGeo = new FigurasGeometricas();
            AñoBis año = new AñoBis();
            Calculadora calcu = new Calculadora();

            figGeo.CalcularAreayPerRectangulo();
            Console.WriteLine("-------------------");

            figGeo.CalcularAreaTriangulo();
            Console.WriteLine("------------------");

            año.Bisiesto();
            Console.WriteLine("------------------");

            calcu.EjecucionDeCalculadora();




        }
    }
}
