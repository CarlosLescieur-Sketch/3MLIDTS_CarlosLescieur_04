using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_CarlosLescieur_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnErase_Click(object sender, EventArgs e)
        {
            txtAge.Clear();
            txtAltura.Clear();
            txtCel.Clear();
            txtName.Clear();
            txtSurname.Clear();
            rdMan.Checked = false;
            rdWom.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string sur = txtSurname.Text;
            string altura = txtAltura.Text;
            string cel = txtCel.Text;
            string age = txtAge.Text;
            string genero = "";
            if (rdMan.Checked)
            {
                genero = "Hombre";
            }
            else if (rdWom.Checked)
            {
                genero = "Mujer";
            }
            if (!string.IsNullOrEmpty(txtAge.Text) || !string.IsNullOrEmpty(txtAltura.Text) || !string.IsNullOrEmpty(txtName.Text) || !string.IsNullOrEmpty(txtCel.Text) || !string.IsNullOrEmpty(txtSurname.Text))
            {
                String datos = $"Nombre:{name}\n\rAPellido:{sur}\n\r Edad:{age} \n\r Altura: {altura} \n\r Telefono: {cel} \n\r Sex: {genero}";
                string ruta = @"C:\Users\Lesci\Downloads\REGISTRO.text";
                bool archivoExt = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExt)
                    {
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else {

                // String datos = $"Nombre:{name}\n\rAPellido:{sur}\n\r Edad:{age} \n\r Altura: {altura} \n\r Telefono: {cel} \n\r Sex: {genero}";
                MessageBox.Show("ingrese valores a los espacios en blanco", "error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
