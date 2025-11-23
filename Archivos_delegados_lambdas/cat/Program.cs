using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace cat
{
    internal class Program
    {
        public static int mostrarArchivo(string[] args)
        {
            int lineas = 0;
            String ruta = "";

            if (args.Length < 2 || args.Length > 3)
            {
                Console.WriteLine("Has de pasar un archivo txt para leerlo por consola");
                return -1;

            }
            else if (args.Length == 2)
            {
                ruta = args[1];

            }
            else if (args.Length == 3)
            {
                ruta = args[1];

                if (args[2][0] == '-' && args[2][1] == 'n')
                {

                    if (!(int.TryParse(args[2].Substring(2), out lineas)))
                    {
                        Console.WriteLine("Solo se admiten numeros como modificador de n");
                        return 1;
                    }
                }
                else
                {
                    Console.WriteLine("mal formato de modificador");
                    return 1;
                }
            }

            try
            {
                using (StreamReader sr = new StreamReader(ruta))
                {
                    if (lineas == 0)
                    {

                        Console.WriteLine(sr.ReadToEnd());
                    }
                    else
                    {
                        for (int i = 0; i < lineas; i++)
                        {
                            string cad = sr.ReadLine();

                            if (cad != null)
                            {
                                Console.WriteLine(cad);
                            }
                        }
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("No se puede abrir el archivo");
            }
            catch (OutOfMemoryException e)
            {
                Console.WriteLine("Mucha memoria");
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine("No hay permisos para este archivo");
            }

            return 0;
        }
        static int Main(string[] args)
        {
            return mostrarArchivo(args);
        }
    }
}
