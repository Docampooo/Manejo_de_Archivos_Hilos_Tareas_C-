using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio6
{
    internal class Program
    {
        static bool encontrado = false;

        public static async Task<int[]> buscarNumero(int num, int[] fila, int posicion)
        {

            for (int i = 0; i < fila.Length; i++)
            {
                if (fila[i] == num)
                {
                    encontrado = true;
                    int[] res = { posicion, i };

                    return res;
                }
            }
            return new int[] { -1, -1 };
        }

        static async Task Main(string[] args)
        {
            int[,] numeros = new int[10, 10000000];

            int num = 42;
            int mitadElementos = 10000000 * 5;

            Random g = new Random();

            //Coleccion de las tareas que buscaran el numero en las posiciones del array
            List<Task<int[]>> buscadores = new List<Task<int[]>>();

            //Añadir valores al array
            for (int i = 0; i < numeros.GetLength(0); i++)
            {

                //Crear nuevo vector, no se puede mandar un vector del array bidimensional
                int[] fila = new int[numeros.GetLength(1)];

                for (int j = 0; j < numeros.GetLength(1); j++)
                {
                    int valor = g.Next(1, mitadElementos);

                    numeros[i, j] = valor;
                    fila[j] = valor;
                }

                //Añadir la tarea
                buscadores.Add(buscarNumero(num, fila, i));
            }

            while (buscadores.Count > 0)
            {
                Task<int[]> tarea = await Task.WhenAny(buscadores);

                int[] res = await tarea;

                if (res[0] != -1)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;

                    Console.WriteLine($"Fila: {res[0]} Posicion: {res[1]}");

                }
                buscadores.Remove(tarea);
            }

            if (encontrado == false)
            {
                Console.WriteLine("No se ha encontrado el numero!");
            }
        }
    }
}
