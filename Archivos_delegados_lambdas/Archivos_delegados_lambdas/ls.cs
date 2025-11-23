using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archivos_delegados_lambdas
{
    internal class ls
    {

        //Funcion con la logica del comando ls
        public static int mostrarDirectorio(string[] args)
        {
            if (args.Length != 2)
            {
                Console.WriteLine("Solo se permite pasar un parametro con la ruta del directorio a listar");
                return -1;
            }
            else
            {
                string ruta = args[1];
                DirectoryInfo dir;

                //Comprobar que la ruta se trate de una variable de entorno o un directorio

                if (Directory.Exists(ruta))
                {
                    dir = new DirectoryInfo(ruta);

                }
                else
                {
                    string vEntorno = Environment.GetEnvironmentVariable(ruta);

                    if (vEntorno != null && Directory.Exists(vEntorno))
                    {
                        dir = new DirectoryInfo(vEntorno);

                    }
                    else
                    {
                        Console.WriteLine($"{ruta} no es una variable de entorno ni un directorio");
                        return 1;
                    }
                }

                //control de excepciones
                try
                {
                    //Informacion de los subdirectorios

                    if (dir.GetDirectories().Length != 0)
                    {
                        Console.WriteLine("Subdirectorios: ");

                        foreach (DirectoryInfo dirs in dir.GetDirectories())
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine($"\t{dirs.Name}");
                        }
                    }
                    Console.ResetColor();

                    //Informacion de los archivos
                    if (dir.GetFiles().Length != 0)
                    {
                        Console.WriteLine("Archivos: ");
                        foreach (FileInfo f in dir.GetFiles())
                        {

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\t{f.Name}");
                        }
                    }
                    Console.ResetColor();

                }
                catch (PathTooLongException e)
                {
                    Console.WriteLine("La ruta es demasiado larga");
                    return 2;

                }
                catch (UnauthorizedAccessException e)
                {
                    Console.WriteLine("No tienes acceso a esta ruta");
                    return 2;

                }
                catch (IOException e)
                {
                    Console.WriteLine("No se puede abrir el archivo o directorio");
                    return 2;

                }
                catch(Exception e)
                {
                    Console.WriteLine("Error inesperado");
                    return 2;
                }
            }
            return 0;
        }

        static int Main(string[] args)
        {
            //Comando ls

            return mostrarDirectorio(args);
        }
    }
}
