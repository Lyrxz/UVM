// Mario Andres Avalos Gutierrez - 850319080
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Botones
{
    public partial class Form1 : Form
    {
        private int contadorColor = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnMayus_Click(object sender, EventArgs e)
        {
            txtTexto.Text = txtTexto.Text.ToUpper();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            txtTexto.Text = txtTexto.Text.ToLower();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            contadorColor++;

            if (contadorColor == 1) txtTexto.ForeColor = Color.Red;
            else if (contadorColor == 2) txtTexto.ForeColor = Color.Blue;
            else if (contadorColor == 3)
            {
                txtTexto.ForeColor = Color.Green;
                contadorColor = 0;
            }
        }

        private void btnCursiva_Click(object sender, EventArgs e)
        {
            if (txtTexto.Font.Italic)
            {
                txtTexto.Font = new Font(txtTexto.Font, txtTexto.Font.Style & ~FontStyle.Italic);
                btnCursiva.Text = "Letra Cursiva";
            }
            else
            {
                txtTexto.Font = new Font(txtTexto.Font, txtTexto.Font.Style | FontStyle.Italic);
                btnCursiva.Text = "Quitar Cursiva";
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtTexto.Clear();
            txtTexto.ForeColor = Color.Black;
            txtTexto.Font = new Font(txtTexto.Font, FontStyle.Regular);
            btnCursiva.Text = "Letra Cursiva";
            contadorColor = 0;
            txtTexto.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
