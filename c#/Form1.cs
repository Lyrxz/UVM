namespace ActividadFormularios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            string nombre = "Mario Andres Avalos";
            MessageBox.Show("Bienvenido " + nombre,
                            "Mensaje",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}
