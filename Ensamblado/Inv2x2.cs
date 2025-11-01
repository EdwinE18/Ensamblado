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
    public partial class Inv2x2 : Form
    {
        public Inv2x2()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            InversaGauus ventana = new InversaGauus();
            this.Close();
            ventana.Show();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string resultado = "";
            double a1 = double.Parse(txtA1.Text);
            double a2 = double.Parse(txtA2.Text);
            double b1 = double.Parse(txtB1.Text);
            double b2 = double.Parse(txtB2.Text);

            double det = (a1 * b2) - (a2 * b1);
            DialogResult Resultado = MessageBox.Show("¿Ha verificado bien sus datos?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (det == 0)
            {
                MessageBox.Show("La determinante es igual a cero, por lo tanto el sistema no tiene solución");
                return;
            }

            if (a1 == 0)
            {
                MessageBox.Show("Intercambie la fila con valor 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            string determinantes = det.ToString();
            MessageBox.Show("Determinante: " + determinantes);

            double i1 = 1, i2 = 0, i3 = 0, i4 = 1;

            MessageBox.Show("Matriz inicial: " + "\n" +
                a1 + " " + a2 + " | " + i1 + " " + i2 + "\n" +
                b1 + " " + b2 + " | " + i3 + " " + i4);
            double a = a1, aa = a2, b = b1, bb = b2;
            double divisor1 = a1;
            if (divisor1 != 0)
            {
                a2 = a2 / divisor1;
                i1 = i1 / divisor1;
                i2 = i2 / divisor1;
                a1 = a1 / divisor1;
            }

            MessageBox.Show("Después del paso 1: " + "\n" +
                a1 + " " + a2 + " | " + i1 + " " + i2 + "\n" +
                b1 + " " + b2 + " | " + i3 + " " + i4);

            double multiplicador1 = b1;
            b2 = b2 - (multiplicador1 * a2);
            i3 = i3 - (multiplicador1 * i1);
            i4 = i4 - (multiplicador1 * i2);
            b1 = b1 - (multiplicador1 * a1);

            MessageBox.Show("Después del paso 2: " + "\n" +
                a1 + " " + a2 + " | " + i1 + " " + i2 + "\n" +
                b1 + " " + b2 + " | " + i3 + " " + i4);

            double divisor2 = b2;
            if (divisor2 != 0)
            {
                i3 = i3 / divisor2;
                i4 = i4 / divisor2;
                b1 = b1 / divisor2;
                b2 = b2 / divisor2;
            }

            MessageBox.Show("Después del paso 3: " + "\n" +
                a1 + " " + a2 + " | " + i1 + " " + i2 + "\n" +
                b1 + " " + b2 + " | " + i3 + " " + i4);

            double multiplicador2 = a2;
            a1 = a1 - (multiplicador2 * b1);
            i1 = i1 - (multiplicador2 * i3);
            i2 = i2 - (multiplicador2 * i4);
            a2 = a2 - (multiplicador2 * b2);

            MessageBox.Show("Matriz final (Inversa): " + "\n" +
                a1 + " " + a2 + " | " + i1 + " " + i2 + "\n" +
                b1 + " " + b2 + " | " + i3 + " " + i4);

            double ind1 = Double.Parse(txtX1.Text), ind2 = Double.Parse(txtX2.Text);

            double x1 = (i1 * ind1) + (i2 * ind2);
            double x2 = (i3 * ind1) + (i4 * ind2);
            resultado = "x1 = " + x1 + "\n" + "x2 = " + x2;


            double com1 = (a * x1) + (aa * x2);
            double com2 = (b * x1) + (bb * x2);
            string comprobacion = "Primer resultado: " + com1 + "\n" + "Segundo resultado: " + com2;


            MessageBox.Show(resultado);
            MessageBox.Show(comprobacion);
        }
    }
}
