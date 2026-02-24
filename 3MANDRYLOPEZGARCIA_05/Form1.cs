using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace _3MANDRYLOPEZGARCIA_05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            tbEdad.TextChanged += ValidarEdad;
            tbApellido.TextChanged += ValidarApellidos;
            tbNombre.TextChanged += ValidarNombre;
            tbEstatura.TextChanged += ValidarEstatura;
            tbTelefono.Leave += ValidarTelefono;
        }

        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox cajaNombre = (TextBox)sender;
            if (!EsTextoValido(cajaNombre.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el Nombre",
                "Error Nombre", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                cajaNombre.Clear();
            }
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox cajaApellidos = (TextBox)sender;
            if (!EsTextoValido(cajaApellidos.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el apellido",
                "Error Apellido", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                cajaApellidos.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textboxEdad = (TextBox)sender;
            if (!EsEnteroValido(textboxEdad.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la edad",
                "Error edad", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textboxEdad.Clear();
            }
        }

        private bool EsEnteroValido(String valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox textBoxEstatura = (TextBox)sender;
            if (!EsFlotanteValido(textBoxEstatura.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la estatura",
                "Error Estatura", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textBoxEstatura.Clear();
            }
        }

        private bool EsFlotanteValido(String valor)
        {
            float resultado;
            return float.TryParse(valor, out resultado);
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;
            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    textBox.BackColor = Color.Red;
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                textBox.BackColor = Color.Yellow;
            }
            else
            {
                textBox.BackColor = Color.SeaGreen;
            }
        }

        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellido.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";

            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }

            string datos = $"Nombres: {nombre}\r\n " +
                $"Apellidos: {apellidos}\r\n " +
                $"Edad: {edad}\r\n Estatura: {estatura}\r\n " +
                $"Telefono: {telefono} \r\n" +
                $"Genero: {genero}";

            string rutaArchivo = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\3M_DAtos\\3M_DAtos_20261102.txt";
            bool archivoExiste = System.IO.File.Exists(rutaArchivo);

            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                if (archivoExiste)
                {
                    escritor.WriteLine();
                }
                escritor.WriteLine(datos);
            }

            MessageBox.Show("Datos Guardados Correctamente: \r\n" + datos,
                "Información - Actividad 04 Vr. 0002",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
    }
}