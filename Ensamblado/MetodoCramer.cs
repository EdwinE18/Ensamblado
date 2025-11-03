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
    public partial class MetodoCramer : Form
    {
        public MetodoCramer()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            MenuMatrices venta = new MenuMatrices();
            venta.Visible = true;

        }

        private void MetodoCramer_Load(object sender, EventArgs e)
        {

        }
    }
}
