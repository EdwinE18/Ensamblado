using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Ensamblado
{
    public partial class MenuRaices : Form
    {
        public MenuRaices()
        {
            InitializeComponent();
        }

        private void btnBiseccion_Click(object sender, EventArgs e)
        {
            Bolzano ventana = new Bolzano();
            ventana.Visible = true;
            this.Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form2 menuprincipal = new Form2();
            menuprincipal.Visible = true;
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Regula ventana = new Regula();
            ventana.Visible = true;
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Newton ventana = new Newton();
            ventana.Visible = true;
            this.Close();
        }

        private void MenuRaices_Load(object sender, EventArgs e)
        {

        }
    }
}
