using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = btn;
        }

        async Task<string> DownloadFileAsync(string fileName, int delayMs)
        {

            string cad = $"File {fileName} downlanded in {delayMs}";

            await Task.Delay(delayMs*1000);

            return cad;
        }

        Random g = new Random();


        private async void btn_Click(object sender, EventArgs e)
        {
            string cad = txtFileName.Text;

            if (!string.IsNullOrEmpty(cad))
            {
                btn.BackColor = Color.White;
                int tiempo = g.Next(0, 10);

                //Recoger el resultado de la funcion con el await
                string result = await DownloadFileAsync(cad, tiempo);

                txtResult.Text += $"{result}{Environment.NewLine}";

            }
            else
            {
                btn.BackColor = Color.Red;
            }
        }
    }
}
