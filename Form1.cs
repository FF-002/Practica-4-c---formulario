using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace c___formulario_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text;
            string apellido = txtapellido.Text;
            string telefono = txttelefono.Text;
            string estatura = txtestatura.Text;
            string edad = txtedad.Text;
            string genero;
            if (rdh.Checked)
            {
                genero = "hombre";
            }
            else if (rdm.Checked)
            {
                genero = "mujer";
            }
            else
            {
                MessageBox.Show("PORFAVOR ELIJA UN GENERO");
                return;
            }

            string datos = $"Nombres: {nombre}\r\n" +
                $"Apellido: {apellido}\r\n" +
                $"Telefono: {telefono}\r\n" +
                $"Estatura: {estatura}\r\n" +
                $"Edad: {edad}\r\n" +
                $"Genero: {genero}";

            string rutadearchivo = "C:\\Users\\Flavio Francisco\\OneDrive\\Escritorio\\prueba.txt";
            bool archivoesixte = File.Exists(rutadearchivo);
            using (StreamWriter escritor = new StreamWriter(rutadearchivo, true)) {
                if (archivoesixte)
                {
                    escritor.WriteLine();
                }
                escritor.WriteLine(datos);
            }
            MessageBox.Show("Datos Guardados Correctamente:\r\n" + datos ,
                "Informacion - Actividad 04", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnombre.Clear();
            txtapellido.Clear();
            txttelefono.Clear();
            txtestatura.Clear();
            txtedad.Clear();
            rdh.Checked = false;
            rdm.Checked = false;
        }
    }
}
