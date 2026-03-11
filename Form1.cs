using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jurnal_ModulTiga
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            lblHasil.Text = "Jawaban benar"; 
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            lblHasil.Text = "Jawaban salah"; 
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            lblHasil.Text = "Jawaban salah"; 
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            lblHasil.Text = "Jawaban salah"; 
        }
    }
}
