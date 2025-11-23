using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{

    /**Funciones de los arrays con delegados 
     * 
     *Array.foreach(vector, funcion) --> Array.foreach(v, colorear)
     *
     *Array.findIndex(vector, booleano) --> Array.foreach(v, n>=5) --> Primer parametro que cumpla la condicion
    */

    public delegate double Operacion(double num);
    internal class Program
    {
        static void Main(string[] args)
        {
            //Delegado con las operaciones
            Operacion op = (num) => num*num;

            Console.WriteLine("Introduce una base y un exponente");

            double numero = double.Parse(Console.ReadLine());

            Console.WriteLine("Quieres saber el cuadrado(2) o el cubo(3)?");
            string eleccion = Console.ReadLine();

           if (eleccion == "3")
            {
                op = (num) => num * num * num;
            }

            Console.WriteLine($"El resultado es: {op(numero)}");
        }
    }
}
