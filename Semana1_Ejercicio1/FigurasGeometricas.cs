using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio1
{
    internal class FigurasGeometricas
    {

        public void CalcularAreayPerRectangulo()
        {
            Console.Write("Ingresar la medida de la base del rectángulo: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Ingresar la medida de la altura del rectángulo: ");
            int h = int.Parse(Console.ReadLine());

            int area = b * h;
            int perimetro = (2 * b) + (2 * h);

            Console.WriteLine("El área es: " + area);
            Console.WriteLine("El perímetro es: " + perimetro);


        }


        public void CalcularAreaTriangulo()
        {
            Console.Write("Ingresar la medida de la base del triángulo: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Ingresar la medida de la altura del triángulo: ");
            int h = int.Parse(Console.ReadLine());

            int area = (b * h) / 2;

            Console.WriteLine("El área es: " + area);



        }
    }
}
