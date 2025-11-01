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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Inicio_Click(object sender, EventArgs e)
        {
            Form1 ventana= new Form1();
            ventana.Visible = true;
            this.Hide();
        }

        private void btnMatrices_Click(object sender, EventArgs e)
        {
            MenuMatrices ventana = new MenuMatrices();
            ventana.Visible=true;
            this.Hide();
        }

        private void btnRaices_Click(object sender, EventArgs e)
        {
            MenuRaices ventana = new MenuRaices();
            ventana.Visible=true;
            this.Hide();
        }
    }
}
