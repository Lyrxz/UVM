// Mario Andres Avalos Gutierrez - 850319080
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Registro
{
    public partial class Form1 : Form
    {
        private readonly TimeSpan HORA_ENTRADA = new TimeSpan(7, 0, 0);
        private const int MINUTOS_TOLERANCIA = 10;
        private const int MINUTOS_FALTA = 30;
        private readonly TimeSpan HORA_SALIDA = new TimeSpan(14, 0, 0);

        private readonly string ruta = Path.Combine(Application.StartupPath, "asistencias.txt");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
            dtpFecha.Value = DateTime.Now;
            lblHorario.Text = "Horario: Entrada " + HORA_ENTRADA.ToString(@"hh\:mm") +
                              " (tolerancia " + MINUTOS_TOLERANCIA + " min)   |   Salida " +
                              HORA_SALIDA.ToString(@"hh\:mm");
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Por favor escribe el código del maestro.", "Falta código",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (!rbEntrada.Checked && !rbSalida.Checked)
            {
                MessageBox.Show("Selecciona si es ENTRADA o SALIDA.", "Falta tipo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = rbEntrada.Checked ? "ENTRADA" : "SALIDA";
            DateTime fechaHora = dtpFecha.Value;
            string fecha = fechaHora.ToString("yyyy-MM-dd");
            string hora = fechaHora.ToString("HH:mm:ss");

            if (ExisteRegistro(codigo, fecha, tipo))
            {
                MessageBox.Show("El maestro " + codigo + " ya registró su " + tipo +
                                " el día " + fecha + ".\nNo se permiten registros duplicados.",
                                "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == "SALIDA" && !ExisteRegistro(codigo, fecha, "ENTRADA"))
            {
                MessageBox.Show("El maestro " + codigo + " no tiene ENTRADA registrada el día " +
                                fecha + ".\nRegistra primero la entrada.",
                                "Sin entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string estado = CalcularEstado(tipo, fechaHora.TimeOfDay);

            string registro =
                "--------------------------" + Environment.NewLine +
                "Código: " + codigo + Environment.NewLine +
                "Tipo: " + tipo + Environment.NewLine +
                "Fecha: " + fecha + Environment.NewLine +
                "Hora: " + hora + Environment.NewLine +
                "Estado: " + estado + Environment.NewLine +
                "--------------------------" + Environment.NewLine;

            File.AppendAllText(ruta, registro);

            MessageBoxIcon icono = estado.StartsWith("PUNTUAL") || estado.StartsWith("NORMAL")
                                   ? MessageBoxIcon.Information
                                   : MessageBoxIcon.Warning;

            MessageBox.Show("Asistencia registrada\n\n" +
                            "Código: " + codigo + "\n" +
                            "Tipo: " + tipo + "\n" +
                            "Fecha: " + fecha + "   Hora: " + hora + "\n" +
                            "Estado: " + estado,
                            "Registro de Asistencia", MessageBoxButtons.OK, icono);

            txtCodigo.Clear();
            rbEntrada.Checked = false;
            rbSalida.Checked = false;
            dtpFecha.Value = DateTime.Now;
            txtCodigo.Focus();
        }

        private string CalcularEstado(string tipo, TimeSpan hora)
        {
            if (tipo == "ENTRADA")
            {
                TimeSpan limitePuntual = HORA_ENTRADA.Add(TimeSpan.FromMinutes(MINUTOS_TOLERANCIA));
                TimeSpan limiteRetardo = HORA_ENTRADA.Add(TimeSpan.FromMinutes(MINUTOS_FALTA));

                if (hora <= limitePuntual)
                    return "PUNTUAL";

                int minutosTarde = (int)(hora - HORA_ENTRADA).TotalMinutes;

                if (hora <= limiteRetardo)
                    return "RETARDO (" + minutosTarde + " min)";

                return "FALTA POR RETARDO (" + minutosTarde + " min)";
            }
            else
            {
                if (hora < HORA_SALIDA)
                {
                    int minutosAntes = (int)(HORA_SALIDA - hora).TotalMinutes;
                    return "SALIDA ANTICIPADA (" + minutosAntes + " min antes)";
                }
                return "NORMAL";
            }
        }

        private bool ExisteRegistro(string codigo, string fecha, string tipo)
        {
            if (!File.Exists(ruta)) return false;

            string c = null, f = null, t = null;

            foreach (string linea in File.ReadAllLines(ruta))
            {
                if (linea.StartsWith("Código: ")) c = linea.Substring(8).Trim();
                else if (linea.StartsWith("Tipo: ")) t = linea.Substring(6).Trim();
                else if (linea.StartsWith("Fecha: ")) f = linea.Substring(7).Trim();
                else if (linea.StartsWith("----"))
                {
                    if (c == codigo && f == fecha && t == tipo) return true;
                    c = f = t = null;
                }
            }
            return c == codigo && f == fecha && t == tipo;
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ruta))
            {
                MessageBox.Show("Todavía no hay registros guardados.", "Sin registros",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            System.Diagnostics.Process.Start("notepad.exe", ruta);
        }
    }
}
