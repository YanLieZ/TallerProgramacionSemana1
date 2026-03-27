using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_Ejercicio1
{
    internal class Calculadora
    {
        public void EjecucionDeCalculadora()
        {
            string seguir = "s";

            while (seguir == "s")
            {
                Console.Write("Ingrese el primer número: ");
                float num1 = float.Parse(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                float num2 = float.Parse(Console.ReadLine());

                Console.Write("Ingrese la operación a realizar (+, -, *, /): ");
                string operacion = Console.ReadLine();

                float resultado = 0;

                switch (operacion)
                {
                    case "+": resultado = num1 + num2; break;
                    case "-": resultado = num1 - num2; break;
                    case "*": resultado = num1 * num2; break;
                    case "/": resultado = num1 / num2; break;
                }

                Console.WriteLine("El resultado de la operación es: " + resultado);

                Console.Write("¿Desea seguir usando la calculadora? (s/n): s ");
                seguir = Console.ReadLine().ToLower();
            }
        }

    }
}
