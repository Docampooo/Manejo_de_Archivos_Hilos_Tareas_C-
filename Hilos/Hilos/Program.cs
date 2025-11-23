using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hilos
{
    internal class Program
    {
        //Declarar variables para hacer uso de ellas dentro de los hilos
        static bool ejecucion = true;
        static readonly Object l = new object();
        static int num = 0;



        public static void sumar()
        {
            while (ejecucion)
            {
                lock (l)
                {
                    if (ejecucion)
                    {
                        num++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write($"{num}\t");

                        if (num >= 500)
                        {
                            ejecucion = false;
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                        }
                    }
                }
            }
        }

        public static void restar()
        {
            while (ejecucion)
            {
                lock (l)
                {
                    if (ejecucion)
                    {
                        num--;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write($"{num}\t");

                        if (num <= -500)
                        {
                            ejecucion = false;
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();

                        }
                    }
                }
            }
        }
        static void Main(string[] args)
        {

            Thread h1 = new Thread(sumar);
            Thread h2 = new Thread(restar);

            h1.Start();
            h2.Start();

            h1.Join();

            //Las ternarias en C# tienen que ir dentro de parentesis
            Console.WriteLine($"Ha ganado el hilo {(num >= 500 ? "H1!" : "H2!")}"); 
        }
    }
}
