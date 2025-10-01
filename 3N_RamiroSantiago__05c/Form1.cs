using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3N_RamiroSantiago__05c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            tbnombre.TextChanged += validarNombre;
            tbapellidos.TextChanged += validarApellido;
            tbedad.TextChanged += validarEdad;
            tbestatura.TextChanged += validarEstatura;
            tbtelefono.Leave += validarTelefono;
        }

        private bool esenterovalido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private bool edadvalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private bool telefonovalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();

            }
        }
        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!edadvalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
        }
        private void validarEstatura(object sender, EventArgs e)
        {

        }
        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!telefonovalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbtelefono.Clear();
            tbestatura.Clear();
            tbedad.Clear();
            rbhombre.Checked = false;
            rbmujer.Checked = false;

        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text;
            string apellidos = tbapellidos.Text;
            string telefono = tbtelefono.Text;
            string estatura = tbestatura.Text;
            string edad = tbedad.Text;
            string genero = "";
            if (rbhombre.Checked)
            {
                genero = "masculino";
            }
            else if (rbmujer.Checked)
            {
                genero = "femenino";
            }
            else
            {
                genero = "no seleccionado";
            }
            string datos = $"nombre:{nombre}\n Apellidos:{apellidos}\r\n telefono:{telefono}\r\n estatura:{estatura}\r\n edad:{edad}\r\n" +
                $"genero: {genero}\r\n";
            MessageBox.Show(datos, "valores guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
