namespace Escritorio
{
    partial class MDI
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaPorCodigoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaPorNombreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualizaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ingresarNuevoLibroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarLibroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarDatosDeLibroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novedadesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.prestarUnLibroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reintegrarUnLibroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesiónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaToolStripMenuItem,
            this.actualizaciónToolStripMenuItem,
            this.novedadesToolStripMenuItem,
            this.cerrarSesiónToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(812, 25);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // consultaToolStripMenuItem
            // 
            this.consultaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaPorCodigoToolStripMenuItem,
            this.consultaPorNombreToolStripMenuItem});
            this.consultaToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            this.consultaToolStripMenuItem.Size = new System.Drawing.Size(104, 21);
            this.consultaToolStripMenuItem.Text = "Consulta Libros";
            // 
            // consultaPorCodigoToolStripMenuItem
            // 
            this.consultaPorCodigoToolStripMenuItem.Name = "consultaPorCodigoToolStripMenuItem";
            this.consultaPorCodigoToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.consultaPorCodigoToolStripMenuItem.Text = "Consulta por codigo";
            this.consultaPorCodigoToolStripMenuItem.Click += new System.EventHandler(this.consultaPorCodigoToolStripMenuItem_Click);
            // 
            // consultaPorNombreToolStripMenuItem
            // 
            this.consultaPorNombreToolStripMenuItem.Name = "consultaPorNombreToolStripMenuItem";
            this.consultaPorNombreToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.consultaPorNombreToolStripMenuItem.Text = "Consulta por Nombre";
            this.consultaPorNombreToolStripMenuItem.Click += new System.EventHandler(this.consultaPorNombreToolStripMenuItem_Click);
            // 
            // actualizaciónToolStripMenuItem
            // 
            this.actualizaciónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ingresarNuevoLibroToolStripMenuItem,
            this.eliminarLibroToolStripMenuItem,
            this.cambiarDatosDeLibroToolStripMenuItem});
            this.actualizaciónToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.actualizaciónToolStripMenuItem.Name = "actualizaciónToolStripMenuItem";
            this.actualizaciónToolStripMenuItem.Size = new System.Drawing.Size(92, 21);
            this.actualizaciónToolStripMenuItem.Text = "Actualización";
            // 
            // ingresarNuevoLibroToolStripMenuItem
            // 
            this.ingresarNuevoLibroToolStripMenuItem.Name = "ingresarNuevoLibroToolStripMenuItem";
            this.ingresarNuevoLibroToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.ingresarNuevoLibroToolStripMenuItem.Text = "Ingresar Nuevo Libro";
            this.ingresarNuevoLibroToolStripMenuItem.Click += new System.EventHandler(this.ingresarNuevoLibroToolStripMenuItem_Click);
            // 
            // eliminarLibroToolStripMenuItem
            // 
            this.eliminarLibroToolStripMenuItem.Name = "eliminarLibroToolStripMenuItem";
            this.eliminarLibroToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.eliminarLibroToolStripMenuItem.Text = "Eliminar Libro";
            this.eliminarLibroToolStripMenuItem.Click += new System.EventHandler(this.eliminarLibroToolStripMenuItem_Click);
            // 
            // cambiarDatosDeLibroToolStripMenuItem
            // 
            this.cambiarDatosDeLibroToolStripMenuItem.Name = "cambiarDatosDeLibroToolStripMenuItem";
            this.cambiarDatosDeLibroToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.cambiarDatosDeLibroToolStripMenuItem.Text = "Cambiar Datos De Libro";
            this.cambiarDatosDeLibroToolStripMenuItem.Click += new System.EventHandler(this.cambiarDatosDeLibroToolStripMenuItem_Click);
            // 
            // novedadesToolStripMenuItem
            // 
            this.novedadesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.prestarUnLibroToolStripMenuItem,
            this.reintegrarUnLibroToolStripMenuItem});
            this.novedadesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.novedadesToolStripMenuItem.Name = "novedadesToolStripMenuItem";
            this.novedadesToolStripMenuItem.Size = new System.Drawing.Size(80, 21);
            this.novedadesToolStripMenuItem.Text = "Novedades";
            // 
            // prestarUnLibroToolStripMenuItem
            // 
            this.prestarUnLibroToolStripMenuItem.Name = "prestarUnLibroToolStripMenuItem";
            this.prestarUnLibroToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.prestarUnLibroToolStripMenuItem.Text = "Prestar un Libro";
            this.prestarUnLibroToolStripMenuItem.Click += new System.EventHandler(this.prestarUnLibroToolStripMenuItem_Click);
            // 
            // reintegrarUnLibroToolStripMenuItem
            // 
            this.reintegrarUnLibroToolStripMenuItem.Name = "reintegrarUnLibroToolStripMenuItem";
            this.reintegrarUnLibroToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.reintegrarUnLibroToolStripMenuItem.Text = "Reintegrar un Libro";
            this.reintegrarUnLibroToolStripMenuItem.Click += new System.EventHandler(this.reintegrarUnLibroToolStripMenuItem_Click);
            // 
            // cerrarSesiónToolStripMenuItem
            // 
            this.cerrarSesiónToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cerrarSesiónToolStripMenuItem.Name = "cerrarSesiónToolStripMenuItem";
            this.cerrarSesiónToolStripMenuItem.Size = new System.Drawing.Size(90, 21);
            this.cerrarSesiónToolStripMenuItem.Text = "Cerrar sesión";
            this.cerrarSesiónToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesiónToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(43, 21);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click_1);
            // 
            // MDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(812, 447);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MDI";
            this.Text = "MDI";
            this.Load += new System.EventHandler(this.MDI_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaPorCodigoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaPorNombreToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualizaciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ingresarNuevoLibroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarLibroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarDatosDeLibroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novedadesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem prestarUnLibroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reintegrarUnLibroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesiónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
    }
}