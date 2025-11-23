using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ejercicio5
{
    internal class Program
    {
        //Variables de los hilos
        static readonly object l = new object();
        static bool ejecucion = true;

        //Colecciones
        static List<int> numeros = new List<int>();
        static List<int> primos = new List<int>();

        static void Main(string[] args)
        {

            //Hilo productor
            Thread productor = new Thread(() =>
            {
                Random g = new Random();

                while (ejecucion)
                {
                    lock (l)
                    {
                        if (ejecucion)
                        {
                            //Random nuevo para cada vuelta para no compartir variable

                            //Crear un numero aleatorio entre el 1000 y el 10000
                            int num = g.Next(1000, 10000);


                            Console.ForegroundColor = ConsoleColor.Blue;

                            if (!numeros.Contains(num))
                            {
                                Console.Write($"{num}\t");
                                numeros.Add(num);

                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                    }
                }
            });

            //Hilo consumidor
            Thread consumidor = new Thread(() =>
            {
                while (numeros.Count != 0 || ejecucion)
                {
                    lock (l)
                    {
                        if (numeros.Count != 0)
                        {
                            int num = numeros[0];
                            bool primo = true;

                            for (int i = 1; i < num; i++)
                            {
                                if (i != 1 && i != num)
                                {
                                    if (num % i == 0)
                                    {
                                        primo = false;
                                    }
                                }
                            }
                            numeros.RemoveAt(0);

                            if (primos.Count < 5 && primo)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.Write($"{num}\t");
                                primos.Add(num);
                            }

                            if(primos.Count == 5)
                            {
                                ejecucion = false;
                            }

                        }
                    }
                }
                if (primos.Count == 5)
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Se han encontrado 5 primos!");
                    foreach (int i in primos)
                    {
                        Console.WriteLine($"\t{i}");
                    }
                    ejecucion = false;

                }
                Console.ForegroundColor = ConsoleColor.White;
            });

            //Añadir una prioridad mas alta al consumidor
            consumidor.Priority = ThreadPriority.Highest;

            //Lanzar los hilos
            productor.Start();
            consumidor.Start();

            consumidor.Join();

            Console.WriteLine("\nFin del programa!");
        }
    }
}
