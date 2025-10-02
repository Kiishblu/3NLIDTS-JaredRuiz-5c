using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_JaredRuiz_5c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbApellido.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMaculino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellido = tbApellido.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";
            if (rbMaculino.Checked)
            {
                genero = "Masculino";
            } else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            string datos = $"Nombre: {nombre}\r\nApellidos :{apellido}\r\n" +
                $"Edad :{edad}\r\n" + $"Estatura :{estatura}\r\n";
            MessageBox.Show(datos, "Valores Resgistrados", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
