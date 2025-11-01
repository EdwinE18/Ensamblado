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
    public partial class MenuMatrices : Form
    {
        public MenuMatrices()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 ventana = new Form2();
            ventana.Visible = true;
            this.Close();

        }

        private void btnCramer_Click(object sender, EventArgs e)
        {
            Cramer ventana = new Cramer();
            ventana.Visible = true;
            this.Close();
        }

        private void btnInversa_Click(object sender, EventArgs e)
        {
            InversaGauus ventana = new InversaGauus();
            ventana.Show();
            this.Close();
        }

        private void btnCofactores_Click(object sender, EventArgs e)
        {
            Cofactores ventana = new Cofactores();
            ventana.Visible=true;
            this.Close();
        }

        private void btnGauss_Click(object sender, EventArgs e)
        {
            Gauss ventana = new Gauss();
            ventana.Visible= true;
            this.Close();
        }
    }
}
