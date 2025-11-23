using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public async Task<string> BuscaPalabra(string archivo, string nombreArchivo, string cad)
        {
            int contPalabras = 0;
            string res = "";

            try
            {
                using (StreamReader sr = new StreamReader(archivo))
                {
                    string linea = sr.ReadLine();

                    while (linea != null)
                    {
                        string[] palabras = linea.Split();

                        foreach (string s in palabras)
                        {
                            //Ralentizar el programa en cada palabra leida por el bucle
                            await Task.Delay(250);

                            if (s.Equals(cad, StringComparison.OrdinalIgnoreCase))
                            {
                                //Aumentar el contador de las palabras cada vez que aparezca la palabra pasada como parametro
                                contPalabras++;
                            }
                        }

                        linea = sr.ReadLine();
                    }

                    res = $"{nombreArchivo}: {contPalabras}";
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("No se puede abrir el archivo");
            }

            return res;
        }

        public async Task<string> BuscaPosicion(string archivo, string nombreArchivo, string cad)
        {
            int posicion = 0;
            int contLineas = 0;
            string res = nombreArchivo;

            try
            {
                using(StreamReader sr = new StreamReader(archivo))
                {
                    string linea = sr.ReadLine();

                    while(linea != null)
                    {
                        contLineas++;
                        string[] palabras = linea.Split();

                        for(int i = 0; i < palabras.Length; i++)
                        {
                            //Comprobar posicion de la cadena dentro de la linea

                            //Retardo al leer las cadenas para ver los resultados en el ejercicio de forma clara
                            await Task.Delay(250);
                            string s = palabras[i];
                            if(s.Equals(cad, StringComparison.OrdinalIgnoreCase)){

                                res += $" Linea: {contLineas} Posicion: {i}";
                            }
                        }

                        //Coger nueva linea!!!
                        linea = sr.ReadLine();
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("No se puede acceder al archivo");
            }

            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Falta de permisos");
            }

            if(res == nombreArchivo)
            {
                res += " 0 ocurrencias";
            }

            return res;
        }

        private void txtUrl_TextChanged(object sender, EventArgs e)
        {
            //Desactivar los botones si no hay texto en el textBox
            if (string.IsNullOrEmpty(txtUrl.Text))
            {
                btnBusqueda.Enabled = false;
                btnPosicion.Enabled = false;
                btnHttp.Enabled = false;
            }
            else
            {
                btnBusqueda.Enabled = true;
                btnPosicion.Enabled = true;
                btnHttp.Enabled = true;
            }
        }

        private async void btnBusqueda_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                btnBusqueda.Enabled = false;
                lsResult.Items.Add($"- - - BOTON BUSCAR - - - {Environment.NewLine}");


                //Varibables de la funcion 
                string ruta = txtUrl.Text;
                string cad = txtBusqueda.Text;

                //booleana que indica si hay archivos txt en el directorio
                bool bandera = false;

                List<Task<string>> tareas = new List<Task<string>>();

                try
                {
                    if (Directory.Exists(ruta))
                    {
                        DirectoryInfo dir = new DirectoryInfo(ruta);

                        foreach (FileInfo fi in dir.GetFiles("*.txt"))
                        {
                            bandera = true;

                            //Ruta con el archivo .txt
                            string archivo = fi.FullName;
                            string nombreArchivo = fi.Name;

                            //Añadir las tareas a la coleccion de tareas
                            tareas.Add(BuscaPalabra(archivo, nombreArchivo, cad));
                        }
                    }
                    else
                    {
                        Console.WriteLine("El directorio no existe!");
                    }
                }
                catch (IOException)
                {
                    btnBusqueda.BackColor = Color.Red;
                    Console.WriteLine("Error al abrir el archivo");

                }
                catch (UnauthorizedAccessException)
                {
                    btnBusqueda.BackColor = Color.Red;
                    Console.WriteLine("No se tiene acceso al archivo");

                }

                if (bandera)
                {
                    lsResult.ForeColor = Color.Blue;

                    while (tareas.Count > 0)
                    {
                        //Recoger la tarea de la coleccion con un await
                        Task<string> tarea = await Task.WhenAny(tareas);

                        //Recoger el string contenido en la tarea con el segundo await
                        string res = await tarea;

                        tareas.Remove(tarea);
                        lsResult.Items.Add(res);
                    }

                    lsResult.ForeColor = Color.Black;
                    lsResult.Items.Add($"{Environment.NewLine}{Environment.NewLine}");
                }

                btnBusqueda.Enabled = true;
            }
        }

        private async void btnPosicion_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPosicion.Text))
            {
                btnPosicion.Enabled = false;
                lsResult.Items.Add($"- - - BOTON POSICION - - - {Environment.NewLine}");

                string ruta = txtUrl.Text;
                string cad = txtPosicion.Text;
                bool bandera = false;

                List<Task<string>> tareas = new List<Task<string>>();

                try
                {
                    if (Directory.Exists(ruta))
                    {

                        DirectoryInfo dir = new DirectoryInfo(ruta);

                        foreach(FileInfo fi in dir.GetFiles("*.txt"))
                        {
                            bandera = true;

                            string archivo = fi.FullName;
                            string nombreArchivo = fi.Name;

                            //Lanzar tarea
                            tareas.Add(BuscaPosicion(archivo, nombreArchivo, cad));
                        }
                    }
                    else
                    {
                        Console.WriteLine("El directorio no existe!");
                    }

                }
                catch (IOException)
                {
                    btnBusqueda.BackColor = Color.Red;
                }

                catch (UnauthorizedAccessException)
                {
                    btnBusqueda.BackColor = Color.Red;
                }

                if (bandera)
                {
                    lsResult.ForeColor = Color.Green;

                    //Recoger los resultados con el Task.WhenAll, como es When all solo se utiliza una await!!!
                    string[] res = await Task.WhenAll(tareas);

                    foreach(string s in res)
                    {
                        lsResult.Items.Add(s);
                    }

                    lsResult.ForeColor = Color.Black;
                    lsResult.Items.Add($"{Environment.NewLine} {Environment.NewLine}");
                }
            }
            btnPosicion.Enabled = true;
        }

        private async void btnHttp_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHttp.Text))
            {
                btnHttp.Enabled = false;
                HttpClient http = new HttpClient();

                try
                {
                    lsResult.Items.Add("- - -BOTON HTTP- - -");
                    lsResult.Items.Add(await http.GetAsync(txtHttp.Text));
                }
                catch (Exception ex)
                {

                }

                btnHttp.Enabled = true;
            }
        }
    }
}
