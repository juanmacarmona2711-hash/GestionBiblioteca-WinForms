namespace Escritorio.Forms
{
    partial class ConsultaLibro_code_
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
            this.txCodigo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txAutor = new System.Windows.Forms.TextBox();
            this.txEstado = new System.Windows.Forms.TextBox();
            this.txTitulo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pbPortadaLibro = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbPortadaLibro)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMensaje
            // 
            this.lbMensaje.AutoSize = true;
            this.lbMensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMensaje.Location = new System.Drawing.Point(240, 264);
            this.lbMensaje.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbMensaje.Name = "lbMensaje";
            this.lbMensaje.Size = new System.Drawing.Size(0, 26);
            this.lbMensaje.TabIndex = 29;
            // 
            // btRegresar
            // 
            this.btRegresar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btRegresar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegresar.Location = new System.Drawing.Point(475, 199);
            this.btRegresar.Margin = new System.Windows.Forms.Padding(2);
            this.btRegresar.Name = "btRegresar";
            this.btRegresar.Size = new System.Drawing.Size(92, 31);
            this.btRegresar.TabIndex = 28;
            this.btRegresar.Text = "Regresar";
            this.btRegresar.UseVisualStyleBackColor = false;
            this.btRegresar.Click += new System.EventHandler(this.btRegresar_Click);
            // 
            // btBorrar
            // 
            this.btBorrar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btBorrar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBorrar.Location = new System.Drawing.Point(475, 154);
            this.btBorrar.Margin = new System.Windows.Forms.Padding(2);
            this.btBorrar.Name = "btBorrar";
            this.btBorrar.Size = new System.Drawing.Size(92, 31);
            this.btBorrar.TabIndex = 27;
            this.btBorrar.Text = "Borrar";
            this.btBorrar.UseVisualStyleBackColor = false;
            this.btBorrar.Click += new System.EventHandler(this.btBorrar_Click);
            // 
            // btConsul
            // 
            this.btConsul.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btConsul.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsul.Location = new System.Drawing.Point(475, 108);
            this.btConsul.Margin = new System.Windows.Forms.Padding(2);
            this.btConsul.Name = "btConsul";
            this.btConsul.Size = new System.Drawing.Size(92, 31);
            this.btConsul.TabIndex = 26;
            this.btConsul.Text = "Consultar";
            this.btConsul.UseVisualStyleBackColor = false;
            this.btConsul.Click += new System.EventHandler(this.btConsul_Click);
            // 
            // txCodigo
            // 
            this.txCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txCodigo.Location = new System.Drawing.Point(245, 89);
            this.txCodigo.Margin = new System.Windows.Forms.Padding(2);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.Size = new System.Drawing.Size(192, 25);
            this.txCodigo.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(162, 168);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 21);
            this.label4.TabIndex = 18;
            this.label4.Text = "Autor:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(163, 133);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 21);
            this.label3.TabIndex = 17;
            this.label3.Text = "Título:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(153, 89);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 21);
            this.label2.TabIndex = 16;
            this.label2.Text = "Código:";
            // 
            // txAutor
            // 
            this.txAutor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txAutor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txAutor.Location = new System.Drawing.Point(245, 168);
            this.txAutor.Margin = new System.Windows.Forms.Padding(2);
            this.txAutor.Name = "txAutor";
            this.txAutor.ReadOnly = true;
            this.txAutor.Size = new System.Drawing.Size(192, 25);
            this.txAutor.TabIndex = 30;
            // 
            // txEstado
            // 
            this.txEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txEstado.Location = new System.Drawing.Point(245, 202);
            this.txEstado.Margin = new System.Windows.Forms.Padding(2);
            this.txEstado.Name = "txEstado";
            this.txEstado.ReadOnly = true;
            this.txEstado.Size = new System.Drawing.Size(192, 25);
            this.txEstado.TabIndex = 32;
            // 
            // txTitulo
            // 
            this.txTitulo.BackColor = System.Drawing.Color.White;
            this.txTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txTitulo.Location = new System.Drawing.Point(245, 130);
            this.txTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.txTitulo.Name = "txTitulo";
            this.txTitulo.ReadOnly = true;
            this.txTitulo.Size = new System.Drawing.Size(192, 25);
            this.txTitulo.TabIndex = 33;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(148, 202);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 21);
            this.label5.TabIndex = 34;
            this.label5.Text = "Estado: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(211, 33);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(306, 32);
            this.label6.TabIndex = 60;
            this.label6.Text = "Consultar Libro por Código";
            // 
            // pbPortadaLibro
            // 
            this.pbPortadaLibro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPortadaLibro.Location = new System.Drawing.Point(12, 89);
            this.pbPortadaLibro.Name = "pbPortadaLibro";
            this.pbPortadaLibro.Size = new System.Drawing.Size(131, 134);
            this.pbPortadaLibro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPortadaLibro.TabIndex = 61;
            this.pbPortadaLibro.TabStop = false;
            this.pbPortadaLibro.Click += new System.EventHandler(this.pbPortadaLibro_Click);
            // 
            // ConsultaLibro_code_
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(600, 331);
            this.Controls.Add(this.pbPortadaLibro);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txTitulo);
            this.Controls.Add(this.txEstado);
            this.Controls.Add(this.txAutor);
            this.Controls.Add(this.lbMensaje);
            this.Controls.Add(this.btRegresar);
            this.Controls.Add(this.btBorrar);
            this.Controls.Add(this.btConsul);
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.ForeColor = System.Drawing.SystemColors.InfoText;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ConsultaLibro_code_";
            this.Text = "Consultar Libro por Código";
            this.Load += new System.EventHandler(this.ConsultaLibro_code__Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPortadaLibro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbMensaje;
        private System.Windows.Forms.Button btRegresar;
        private System.Windows.Forms.Button btBorrar;
        private System.Windows.Forms.Button btConsul;
        private System.Windows.Forms.TextBox txCodigo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txAutor;
        private System.Windows.Forms.TextBox txEstado;
        private System.Windows.Forms.TextBox txTitulo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pbPortadaLibro;
    }
}