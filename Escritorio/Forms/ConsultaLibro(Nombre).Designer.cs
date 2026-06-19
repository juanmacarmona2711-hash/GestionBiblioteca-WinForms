namespace Escritorio.Forms
{
    partial class ConsultaLibro_Nombre_
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbMensaje = new System.Windows.Forms.Label();
            this.btRegresar = new System.Windows.Forms.Button();
            this.btBorrar = new System.Windows.Forms.Button();
            this.btConsul = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txNom = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txResultados = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pbPortada = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMensaje
            // 
            this.lbMensaje.AutoSize = true;
            this.lbMensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMensaje.Location = new System.Drawing.Point(400, 271);
            this.lbMensaje.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbMensaje.Name = "lbMensaje";
            this.lbMensaje.Size = new System.Drawing.Size(0, 18);
            this.lbMensaje.TabIndex = 44;
            // 
            // btRegresar
            // 
            this.btRegresar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btRegresar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegresar.Location = new System.Drawing.Point(460, 178);
            this.btRegresar.Margin = new System.Windows.Forms.Padding(2);
            this.btRegresar.Name = "btRegresar";
            this.btRegresar.Size = new System.Drawing.Size(92, 29);
            this.btRegresar.TabIndex = 43;
            this.btRegresar.Text = "Regresar";
            this.btRegresar.UseVisualStyleBackColor = false;
            this.btRegresar.Click += new System.EventHandler(this.btRegresar_Click);
            // 
            // btBorrar
            // 
            this.btBorrar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btBorrar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBorrar.Location = new System.Drawing.Point(460, 136);
            this.btBorrar.Margin = new System.Windows.Forms.Padding(2);
            this.btBorrar.Name = "btBorrar";
            this.btBorrar.Size = new System.Drawing.Size(92, 29);
            this.btBorrar.TabIndex = 42;
            this.btBorrar.Text = "Borrar";
            this.btBorrar.UseVisualStyleBackColor = false;
            this.btBorrar.Click += new System.EventHandler(this.btBorrar_Click);
            // 
            // btConsul
            // 
            this.btConsul.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btConsul.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsul.Location = new System.Drawing.Point(460, 90);
            this.btConsul.Margin = new System.Windows.Forms.Padding(2);
            this.btConsul.Name = "btConsul";
            this.btConsul.Size = new System.Drawing.Size(92, 29);
            this.btConsul.TabIndex = 41;
            this.btConsul.Text = "Consultar";
            this.btConsul.UseVisualStyleBackColor = false;
            this.btConsul.Click += new System.EventHandler(this.btConsul_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 123);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 21);
            this.label3.TabIndex = 32;
            this.label3.Text = "Titulo:";
            // 
            // txNom
            // 
            this.txNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txNom.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txNom.Location = new System.Drawing.Point(152, 122);
            this.txNom.Margin = new System.Windows.Forms.Padding(2);
            this.txNom.Name = "txNom";
            this.txNom.Size = new System.Drawing.Size(192, 25);
            this.txNom.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 189);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Descripción: ";
            // 
            // txResultados
            // 
            this.txResultados.Location = new System.Drawing.Point(106, 186);
            this.txResultados.Margin = new System.Windows.Forms.Padding(2);
            this.txResultados.Multiline = true;
            this.txResultados.Name = "txResultados";
            this.txResultados.Size = new System.Drawing.Size(270, 158);
            this.txResultados.TabIndex = 46;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(130, 40);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(318, 32);
            this.label4.TabIndex = 60;
            this.label4.Text = "Consultar Libro por Nombre";
            // 
            // pbPortada
            // 
            this.pbPortada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPortada.Location = new System.Drawing.Point(403, 239);
            this.pbPortada.Name = "pbPortada";
            this.pbPortada.Size = new System.Drawing.Size(186, 105);
            this.pbPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPortada.TabIndex = 61;
            this.pbPortada.TabStop = false;
            // 
            // ConsultaLibro_Nombre_
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(660, 429);
            this.Controls.Add(this.pbPortada);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txResultados);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbMensaje);
            this.Controls.Add(this.btRegresar);
            this.Controls.Add(this.btBorrar);
            this.Controls.Add(this.btConsul);
            this.Controls.Add(this.txNom);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ConsultaLibro_Nombre_";
            this.Text = "Consultar Libro por Nombre";
            this.Load += new System.EventHandler(this.ConsultaLibro_Nombre__Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbMensaje;
        private System.Windows.Forms.Button btRegresar;
        private System.Windows.Forms.Button btBorrar;
        private System.Windows.Forms.Button btConsul;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txNom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txResultados;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pbPortada;
    }
}