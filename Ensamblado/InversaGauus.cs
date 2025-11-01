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
    public partial class InversaGauus : Form
    {
        public InversaGauus()
        {
            InitializeComponent();
        }

        private void btnmenu_Click(object sender, EventArgs e)
        {
            MenuMatrices ventana = new MenuMatrices();
            ventana.Visible = true;
            this.Close();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (rbtnMatriz3x3.Checked == true)
            {
                MessageBox.Show("Usted ha seleccionado la matriz 3x3.", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Inv3x3 formulario3x3 = new Inv3x3();
                formulario3x3.Show();
                //Esconde el menú para abrir el otro 
                this.Hide();
            }
            else if (rbtn2x2.Checked==true)
            {
                MessageBox.Show("Usted ha seleccionado la matriz 2x2.", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Inv2x2 formulario2x2 = new Inv2x2();
                formulario2x2.Show();
                this.Hide();
            }
        }
    }
}
