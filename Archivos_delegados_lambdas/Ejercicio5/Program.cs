using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    public delegate void MyDelegate();
    internal class Program
    {
        public static bool MenuGenerator(string[] opciones, MyDelegate[] delegados)
        {
            if (delegados.Length == 0 || delegados.Length != opciones.Length)
            {
                return false;
            }

            int opcion = 0;
            while (true)
            {
                int indice = 1;
                Console.WriteLine("Elige una de las opciones");

                for (int i = 0; i < delegados.Length; i++)
                {
                    Console.WriteLine($"\t{i + 1} {opciones[i]}");

                    indice++;
                }
                Console.WriteLine($"\t{indice} Salir");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Solo se permite elegir estas opciones por sus indices");

                }
                else
                {
                    if(opcion == indice)
                    {
                        return true;
                    }

                    if (opcion > delegados.Length || opcion < 1)
                    {
                        Console.WriteLine("Indice fuera de rango");
                    }
                    else
                    {
                        delegados[opcion - 1].DynamicInvoke();

                    }
                }
            }
        }
        static void Main(string[] args)
        {
            //Array con delegados void
            MyDelegate[] delegados = { () => Console.WriteLine("A"), () => Console.WriteLine("B"), () => Console.WriteLine("C") };

            string[] opciones = { "A", "B", "C" };

            if (!MenuGenerator(opciones, delegados))
            {
                Console.WriteLine("Error con los parametros pasados");
            }
            else
            {
                Console.WriteLine("Has salido!");
            }

                Console.ReadKey();
        }

    }
}
