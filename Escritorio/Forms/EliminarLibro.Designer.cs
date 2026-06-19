namespace Escritorio.Forms
{
    partial class EliminarLibro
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
            this.btEliminar = new System.Windows.Forms.Button();
            this.btRegresar = new System.Windows.Forms.Button();
            this.btBuscar = new System.Windows.Forms.Button();
            this.txAutor = new System.Windows.Forms.TextBox();
            this.txTitulo = new System.Windows.Forms.TextBox();
            this.txCodigo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Tipo = new System.Windows.Forms.Label();
            this.LBNumeroR = new System.Windows.Forms.Label();
            this.txEstado = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pbImagen = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMensaje
            // 
            this.lbMensaje.AutoSize = true;
            this.lbMensaje.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMensaje.Location = new System.Drawing.Point(98, 260);
            this.lbMensaje.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbMensaje.Name = "lbMensaje";
            this.lbMensaje.Size = new System.Drawing.Size(0, 21);
            this.lbMensaje.TabIndex = 57;
            // 
            // btEliminar
            // 
            this.btEliminar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btEliminar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEliminar.Location = new System.Drawing.Point(285, 157);
            this.btEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.btEliminar.Name = "btEliminar";
            this.btEliminar.Size = new System.Drawing.Size(92, 32);
            this.btEliminar.TabIndex = 56;
            this.btEliminar.Text = "Eliminar";
            this.btEliminar.UseVisualStyleBackColor = false;
            this.btEliminar.Click += new System.EventHandler(this.btEliminar_Click);
            // 
            // btRegresar
            // 
            this.btRegresar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btRegresar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegresar.Location = new System.Drawing.Point(285, 204);
            this.btRegresar.Margin = new System.Windows.Forms.Padding(2);
            this.btRegresar.Name = "btRegresar";
            this.btRegresar.Size = new System.Drawing.Size(92, 32);
            this.btRegresar.TabIndex = 55;
            this.btRegresar.Text = "Regresar";
            this.btRegresar.UseVisualStyleBackColor = false;
            this.btRegresar.Click += new System.EventHandler(this.btRegresar_Click);
            // 
            // btBuscar
            // 
            this.btBuscar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btBuscar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBuscar.Location = new System.Drawing.Point(285, 111);
            this.btBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(92, 32);
            this.btBuscar.TabIndex = 54;
            this.btBuscar.Text = "Buscar";
            this.btBuscar.UseVisualStyleBackColor = false;
            this.btBuscar.Click += new System.EventHandler(this.btBuscar_Click);
            // 
            // txAutor
            // 
            this.txAutor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txAutor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txAutor.Location = new System.Drawing.Point(101, 183);
            this.txAutor.Margin = new System.Windows.Forms.Padding(2);
            this.txAutor.Name = "txAutor";
            this.txAutor.ReadOnly = true;
            this.txAutor.Size = new System.Drawing.Size(163, 25);
            this.txAutor.TabIndex = 51;
            // 
            // txTitulo
            // 
            this.txTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txTitulo.Location = new System.Drawing.Point(101, 148);
            this.txTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.txTitulo.Name = "txTitulo";
            this.txTitulo.ReadOnly = true;
            this.txTitulo.Size = new System.Drawing.Size(163, 25);
            this.txTitulo.TabIndex = 50;
            // 
            // txCodigo
            // 
            this.txCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txCodigo.Location = new System.Drawing.Point(101, 111);
            this.txCodigo.Margin = new System.Windows.Forms.Padding(2);
            this.txCodigo.Name = "txCodigo";
            this.txCodigo.Size = new System.Drawing.Size(163, 25);
            this.txCodigo.TabIndex = 49;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 182);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 21);
            this.label4.TabIndex = 48;
            this.label4.Text = "Autor:";
            // 
            // Tipo
            // 
            this.Tipo.AutoSize = true;
            this.Tipo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tipo.Location = new System.Drawing.Point(31, 152);
            this.Tipo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Tipo.Name = "Tipo";
            this.Tipo.Size = new System.Drawing.Size(56, 21);
            this.Tipo.TabIndex = 47;
            this.Tipo.Text = "Título:";
            // 
            // LBNumeroR
            // 
            this.LBNumeroR.AutoSize = true;
            this.LBNumeroR.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBNumeroR.Location = new System.Drawing.Point(19, 111);
            this.LBNumeroR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LBNumeroR.Name = "LBNumeroR";
            this.LBNumeroR.Size = new System.Drawing.Size(68, 21);
            this.LBNumeroR.TabIndex = 46;
            this.LBNumeroR.Text = "Código:";
            // 
            // txEstado
            // 
            this.txEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txEstado.Location = new System.Drawing.Point(101, 218);
            this.txEstado.Margin = new System.Windows.Forms.Padding(2);
            this.txEstado.Name = "txEstado";
            this.txEstado.ReadOnly = true;
            this.txEstado.Size = new System.Drawing.Size(163, 25);
            this.txEstado.TabIndex = 59;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 218);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 21);
            this.label2.TabIndex = 58;
            this.label2.Text = "Estado:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(131, 60);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(167, 32);
            this.label3.TabIndex = 61;
            this.label3.Text = "Eliminar Libro";
            // 
            // pbImagen
            // 
            this.pbImagen.Location = new System.Drawing.Point(403, 111);
            this.pbImagen.Name = "pbImagen";
            this.pbImagen.Size = new System.Drawing.Size(134, 143);
            this.pbImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImagen.TabIndex = 62;
            this.pbImagen.TabStop = false;
            // 
            // EliminarLibro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(642, 554);
            this.Controls.Add(this.pbImagen);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txEstado);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbMensaje);
            this.Controls.Add(this.btEliminar);
            this.Controls.Add(this.btRegresar);
            this.Controls.Add(this.btBuscar);
            this.Controls.Add(this.txAutor);
            this.Controls.Add(this.txTitulo);
            this.Controls.Add(this.txCodigo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Tipo);
            this.Controls.Add(this.LBNumeroR);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "EliminarLibro";
            this.Text = "EliminarLibro";
            this.Load += new System.EventHandler(this.EliminarLibro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbMensaje;
        private System.Windows.Forms.Button btEliminar;
        private System.Windows.Forms.Button btRegresar;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.TextBox txAutor;
        private System.Windows.Forms.TextBox txTitulo;
        private System.Windows.Forms.TextBox txCodigo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label Tipo;
        private System.Windows.Forms.Label LBNumeroR;
        private System.Windows.Forms.TextBox txEstado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pbImagen;
    }
}