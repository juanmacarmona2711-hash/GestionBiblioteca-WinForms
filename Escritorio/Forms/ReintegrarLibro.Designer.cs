namespace Escritorio.Forms
{
    partial class ReintegrarLibro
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
            this.btReintegrar = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btRegresar = new System.Windows.Forms.Button();
            this.lbMensaje = new System.Windows.Forms.Label();
            this.txCodigoLibro = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btReintegrar
            // 
            this.btReintegrar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btReintegrar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReintegrar.Location = new System.Drawing.Point(592, 107);
            this.btReintegrar.Name = "btReintegrar";
            this.btReintegrar.Size = new System.Drawing.Size(101, 39);
            this.btReintegrar.TabIndex = 0;
            this.btReintegrar.Text = "Reintegrar";
            this.btReintegrar.UseVisualStyleBackColor = false;
            this.btReintegrar.Click += new System.EventHandler(this.btReintegrar_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(592, 162);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 39);
            this.button2.TabIndex = 1;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btRegresar
            // 
            this.btRegresar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btRegresar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegresar.Location = new System.Drawing.Point(592, 217);
            this.btRegresar.Name = "btRegresar";
            this.btRegresar.Size = new System.Drawing.Size(101, 39);
            this.btRegresar.TabIndex = 2;
            this.btRegresar.Text = "Regresar";
            this.btRegresar.UseVisualStyleBackColor = false;
            this.btRegresar.Click += new System.EventHandler(this.btRegresar_Click);
            // 
            // lbMensaje
            // 
            this.lbMensaje.AutoSize = true;
            this.lbMensaje.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMensaje.Location = new System.Drawing.Point(172, 180);
            this.lbMensaje.Name = "lbMensaje";
            this.lbMensaje.Size = new System.Drawing.Size(0, 21);
            this.lbMensaje.TabIndex = 3;
            // 
            // txCodigoLibro
            // 
            this.txCodigoLibro.Location = new System.Drawing.Point(351, 127);
            this.txCodigoLibro.Name = "txCodigoLibro";
            this.txCodigoLibro.Size = new System.Drawing.Size(100, 20);
            this.txCodigoLibro.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(149, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 21);
            this.label1.TabIndex = 5;
            this.label1.Text = "Digite el codigo del libro:";
            // 
            // ReintegrarLibro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txCodigoLibro);
            this.Controls.Add(this.lbMensaje);
            this.Controls.Add(this.btRegresar);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btReintegrar);
            this.Name = "ReintegrarLibro";
            this.Text = "ReintegrarLibro";
            this.Load += new System.EventHandler(this.ReintegrarLibro_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btReintegrar;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btRegresar;
        private System.Windows.Forms.Label lbMensaje;
        private System.Windows.Forms.TextBox txCodigoLibro;
        private System.Windows.Forms.Label label1;
    }
}