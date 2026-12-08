// Mario Andres Avalos Gutierrez - 850319080
namespace Botones
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTexto = new System.Windows.Forms.TextBox();
            this.btnMayus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnCursiva = new System.Windows.Forms.Button();
            this.btnColor = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.lblAlumno = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTitulo.Location = new System.Drawing.Point(290, 40);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(200, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Escribe el Texto a Modificar";
            this.txtTexto.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTexto.Location = new System.Drawing.Point(200, 80);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTexto.Size = new System.Drawing.Size(380, 120);
            this.txtTexto.TabIndex = 1;
            this.btnMayus.BackColor = System.Drawing.Color.White;
            this.btnMayus.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMayus.Location = new System.Drawing.Point(200, 225);
            this.btnMayus.Name = "btnMayus";
            this.btnMayus.Size = new System.Drawing.Size(115, 30);
            this.btnMayus.TabIndex = 2;
            this.btnMayus.Text = "MAYÚSCULAS";
            this.btnMayus.UseVisualStyleBackColor = false;
            this.btnMayus.Click += new System.EventHandler(this.btnMayus_Click);
            this.btnMinus.BackColor = System.Drawing.Color.White;
            this.btnMinus.ForeColor = System.Drawing.Color.Blue;
            this.btnMinus.Location = new System.Drawing.Point(332, 225);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(115, 30);
            this.btnMinus.TabIndex = 3;
            this.btnMinus.Text = "minúsculas";
            this.btnMinus.UseVisualStyleBackColor = false;
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            this.btnCursiva.BackColor = System.Drawing.Color.White;
            this.btnCursiva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.btnCursiva.Location = new System.Drawing.Point(465, 225);
            this.btnCursiva.Name = "btnCursiva";
            this.btnCursiva.Size = new System.Drawing.Size(115, 30);
            this.btnCursiva.TabIndex = 4;
            this.btnCursiva.Text = "Letra Cursiva";
            this.btnCursiva.UseVisualStyleBackColor = false;
            this.btnCursiva.Click += new System.EventHandler(this.btnCursiva_Click);
            this.btnColor.BackColor = System.Drawing.Color.White;
            this.btnColor.Location = new System.Drawing.Point(250, 275);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(280, 30);
            this.btnColor.TabIndex = 5;
            this.btnColor.Text = "Cambiar color";
            this.btnColor.UseVisualStyleBackColor = false;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            this.btnBorrar.BackColor = System.Drawing.Color.White;
            this.btnBorrar.Location = new System.Drawing.Point(340, 325);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(100, 30);
            this.btnBorrar.TabIndex = 6;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            this.lblAlumno.AutoSize = true;
            this.lblAlumno.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAlumno.Location = new System.Drawing.Point(12, 375);
            this.lblAlumno.Name = "lblAlumno";
            this.lblAlumno.Size = new System.Drawing.Size(300, 13);
            this.lblAlumno.TabIndex = 7;
            this.lblAlumno.Text = "Alumno: Mario Andres Avalos Gutierrez - 850319080";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(180)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(784, 400);
            this.Controls.Add(this.lblAlumno);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.btnCursiva);
            this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btnMayus);
            this.Controls.Add(this.txtTexto);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Texto_Modificado";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.Button btnMayus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnCursiva;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Label lblAlumno;
    }
}
