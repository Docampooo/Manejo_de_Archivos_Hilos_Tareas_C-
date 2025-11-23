using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace newFile
{
    internal class Program
    {

        public static int crearArchivo(string[] args)
        {
            bool añadir = false;

            if (args.Length < 3 || args.Length > 4)
            {
                Console.WriteLine("Parametros incorrectos");
                return -1;

            }
            else if (args.Length == 4)
            {
                if (args[3] == "-a")
                {
                    añadir = true;

                }
                else
                {
                    Console.WriteLine("Modificador incorrecto");
                    return 1;
                }
            }

            string ruta = args[1];
            try
            {
                using (StreamWriter sw = new StreamWriter(ruta, añadir))
                {

                    sw.WriteLine(args[2]);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("No se puede abrir el archivo");
            }

            return 0;

        }
        static int Main(string[] args)
        {
            if (args.Length != 0)
            {
                if (args[0] == "newfile")
                {

                    return crearArchivo(args);
                }
                else
                {
                    return 3;
                }

            }
            else
            {
                return 2;
            }
        }
    }
}
