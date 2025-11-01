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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnmenu_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Usted a seleccionado el meno de operciones","Selcción",MessageBoxButtons.OK,MessageBoxIcon.Information);
            Form2 ventan= new Form2();
            ventan.Visible = true;
            this.Hide();

        }
    }
}
