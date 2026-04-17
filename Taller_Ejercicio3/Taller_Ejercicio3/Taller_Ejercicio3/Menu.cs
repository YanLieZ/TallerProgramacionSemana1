using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Ejercicio3
{
    internal class Menu
    {

        private List<Figuras> listaFiguras;

        public void Ejecutar()
        {
            listaFiguras = new List<Figuras>();
            int opcion = 0;

            while (opcion != 3)
            {
                Console.WriteLine(" ---- MENÚ ---- ");
                Console.WriteLine(" 1. Agregar una figura ");
                Console.WriteLine(" 2. Mostrar figuras agregadas ");
                Console.WriteLine(" 3. Salir ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: AgregarUnaFigura(); break;
                    case 2: MostrarListaFiguras(); break;
                }
            }
        }

        private void AgregarUnaFigura()
        {
            int figuraElegida = 0;

            Console.WriteLine(" Seleccione la figura: ");
            Console.WriteLine(" 1: Rectángulo ");
            Console.WriteLine(" 2: Cuadrado ");
            Console.WriteLine(" 3: Círculo  ");
            Console.WriteLine(" 4: Triangulo ");

            figuraElegida = int.Parse(Console.ReadLine());

            Console.WriteLine("Nombre de la figura: ");
            string nombreFigura = Console.ReadLine();

            switch (figuraElegida)
            {
                case 1:
                    Console.WriteLine("Ingresar base y altura del rectángulo: ");
                    Console.Write("Base: "); float b = float.Parse(Console.ReadLine());
                    Console.Write("Altura: "); float h = float.Parse(Console.ReadLine());  

                    listaFiguras.Add(new Rectangulo(nombreFigura, b, h)); break;

                case 2:
                    Console.WriteLine("Ingresar el lado del cuadrado: ");
                    float ladoCuadrado = float.Parse(Console.ReadLine());

                    listaFiguras.Add(new Cuadrado(nombreFigura, ladoCuadrado)); break;


                case 3:
                    Console.WriteLine("Ingresar el radio del círculo: ");
                    float radio = float.Parse(Console.ReadLine());

                    listaFiguras.Add(new Circulo(nombreFigura, radio)); break;

                case 4:
                    Console.WriteLine("Ingresar la base y la altura del triángulo: ");
                    Console.Write("Base: "); float baseTri = float.Parse(Console.ReadLine());
                    Console.Write("Altura: "); float alturaTri = float.Parse(Console.ReadLine());

                    listaFiguras.Add(new Triangulo(nombreFigura, baseTri, alturaTri)); break;   
            }

            Console.WriteLine("Figura agregada con éxito");
        }

        private void MostrarListaFiguras()
        {
            Console.WriteLine(" -- Lista de Figuras Agregadas -- ");

            foreach (Figuras f in listaFiguras)
            {
                Console.WriteLine("Nombre de la figura: " + f.nombre);
                Console.WriteLine("Area de la figura: " + f.CalcularArea());
            }
        }


    }
}
