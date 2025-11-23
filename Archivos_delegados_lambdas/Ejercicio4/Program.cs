using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio para practicar funciones lambda con funciones de arrays

            int[] notas = { 5, 2, 8, 1, 9, 4 };

            string[] palabras = { "sol", "Luna", "Estrellas", "Cielo" , "GALAXIA", "COMETA"};

            //Comprobar si hay algun aprobado en el array Notas
            if (Array.Find(notas, item => item >= 5) != null)
            {
                Console.WriteLine("Hay aprobados en la lista!");
            }
            else
            {
                Console.WriteLine("NO hay aprobados en la lista!");
            }

            //Mostrar los aprobados del array notas
            int[] aprobados = Array.FindAll(notas, item => item >= 5);

            if (aprobados.Length != 0)
            {
                Console.WriteLine("En notas, los aprobados son:");
                foreach (int i in aprobados)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("No hay aprobados en notas!");
            }
            //Posicion del ultimo aprobado
            Console.WriteLine($"La posicion del ultimo aprobado es: {Array.FindLastIndex(notas, item => item >= 5)}");

            //Mostrar el ultimo aprobado de notas
            Console.WriteLine($"El ultimo aprobado es: {Array.FindLast(notas, item => item >= 5)}");

            //Mostrar los alumnos que tengan una nota par
            int[] pares = Array.FindAll(notas, item => item % 2 == 0);

            Console.WriteLine("Los alumnos con nota par son: ");
            foreach (int i in pares)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine("");

            //Primera palabra con mas de tres caracteres
            string palabra = Array.Find(palabras, item => item.Length > 3);
            Console.WriteLine($"La primera palabra con mas de tres caracteres es: {palabra}");

            //Todas las palabras en mayusculas
            string[] mayus = Array.FindAll(palabras, item => item == item.ToUpper());

            Console.WriteLine("Las palabras en mayusculas son: ");
            foreach(string s in mayus)
            {
                Console.Write($"{s} ");
            }
            Console.WriteLine();

            //Posicion de la primera palabra que empieza por E
            string comienzo = Array.Find(palabras, item => item[0] == 'E');

            Console.WriteLine($"La primera palabra que empieza por E es: {comienzo}");
        }
    }
}
