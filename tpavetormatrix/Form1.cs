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
    public partial class frmquadrado : Form
    {
        public frmquadrado()
        {
            InitializeComponent();
        }
        int i = 0;
        Double[] a=new double[15];
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnadicionar_Click(object sender, EventArgs e)
        {
            if (i < 15) {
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
            Double[] b = new Double[15];
            while (i < 15)
            {
                b[i] = a[i] * a[i];
                txtb.Text += b[i] + Environment.NewLine;
                i++;
            }
        }
    }
}
