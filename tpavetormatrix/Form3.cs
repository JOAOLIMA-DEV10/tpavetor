using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tpavetormatrix
{
    public partial class frmcubo : Form
    {
        public frmcubo()
        {
            InitializeComponent();
        }
        int i = 0;
        Double[] a = new double[30];

        private void btnadicionar_Click(object sender, EventArgs e)
        {
            if (i < 30)
            {
                a[i] = Convert.ToDouble(txtnumero.Text);
                txta.Text += Convert.ToString(a[i] + Environment.NewLine);
                i++;
                txtnumero.Clear();
                txtnumero.Focus();
            }
            else
            {
                MessageBox.Show("matriz cheia");
                btnadicionar.Hide();
                btncalcular.Show();
                i = 0;
            }
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double[] b = new Double[30];
            while (i < 30)
            {
                b[i] = a[i] * a[i] * a[i];
                txtb.Text += b[i] + Environment.NewLine;
                i++;
            }
        }

        private void lbla_Click(object sender, EventArgs e)
        {

        }

        private void lblnumero_Click(object sender, EventArgs e)
        {

        }
    }
}
