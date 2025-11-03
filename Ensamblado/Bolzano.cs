using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ensamblado
{
    public partial class Bolzano : Form
    {
        public string seleccion;
        public Bolzano()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            MenuRaices ventana = new MenuRaices();
            ventana.Show();
            this.Close();
        }

        private void btnAceptar1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Usted ha seleccionado la ecuación " + seleccion, "Información",
           MessageBoxButtons.OK, MessageBoxIcon.Information);

            MessageBox.Show("A continuación, se le pedirá ingresar los datos correspondientes",
            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Bis4 Datos = new Bis4();
            Bis3 Datos2 = new Bis3();
            Bis2 Datos3 = new Bis2();
            //Oculta el programa principal
            this.Hide();
            //Valida que grado se realizará
            if (rbtnGrado4.Checked)
            {
                Datos.Show();
            }
            else if (rbtnGrado3.Checked)
            {
                Datos2.Show();

            }
            else if (rbtnGrado2.Checked)
            {
                Datos3.Show();
            }
        }

        private void rbtnGrado4_CheckedChanged(object sender, EventArgs e)
        {
           
            seleccion = "Grado 4";
        }

        private void rbtnGrado3_CheckedChanged(object sender, EventArgs e)
        {
           
            seleccion = "Grado 3";
        }

        private void rbtnGrado2_CheckedChanged(object sender, EventArgs e)
        {
           
            seleccion = "Grado 2";
        }

        private void Bolzano_Load(object sender, EventArgs e)
        {

        }
    }
}
