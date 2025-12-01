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
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void quadradoToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmquadrado quadrado = new frmquadrado();
            this.Hide();
            quadrado.Show();

        }

        private void negativoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmnegativo Negativo = new frmnegativo();   
            this.Hide();
            Negativo.Show();   
        }

        private void cuboToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmcubo cubo = new frmcubo();
            this.Hide();    
            cubo.Show();   

        }
    }
}
