using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        //Crear las variables que se van a utilizar dentro de los hilos

        //indice del caballo ganador
        static int ganador = 0;

        static bool ejecucion = true;
        static readonly object l = new object();

        static Random g = new Random();

        public static void correr(object indice)
        {
            int[] pos = (int[])indice;

            while (ejecucion)
            {
                lock (l)
                {
                    if (ejecucion)
                    {
                        //Colocacion del cursor
                        pos[0] += g.Next(0, 5);

                        Console.SetCursorPosition(pos[0], pos[1]);
                        Console.Write("*");


                        //establecer como ganador
                        if (pos[0] >= 100){

                            ganador = pos[1] + 1;
                            ejecucion = false;
                        }
                    }
                }
                Thread.Sleep(g.Next(20, 60));

            }
        }
        static void Main(string[] args)
        {

            Thread[] caballos = new Thread[5];

            //Creador de caballos
            for (int i = 0; i < caballos.Length; i++)
            {
                //Crear hilo y añadirlo al array
                Thread t = new Thread(correr);
                caballos[i] = t;
            }

            int eleccion = -1;
            while (eleccion < 1 || eleccion > caballos.Length)
            {

                Console.WriteLine("Elige un caballo!");

                for(int i = 0; i < caballos.Length; i++)
                {
                    Console.WriteLine($"{i+1}");
                }
                Console.WriteLine("");

                if(!int.TryParse(Console.ReadLine(), out eleccion))
                {
                    eleccion = -1;
                }
            }

            //lanzador de caballos

            Console.Clear();
            for (int i = 0; i < caballos.Length; i++)
            {
                caballos[i].Start(new int[] {0, i});
            }

            //Fin del juego
            caballos[0].Join();

            Console.SetCursorPosition(0, 7);
            Console.WriteLine($"Ha ganado el caballo numero: {ganador}");

        }
    }
}
