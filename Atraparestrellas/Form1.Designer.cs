namespace Atraparestrellas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelJuego = new System.Windows.Forms.Panel();
            this.pictureBoxjugador = new System.Windows.Forms.PictureBox();
            this.pictureBoxEstrella = new System.Windows.Forms.PictureBox();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelJuego.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxjugador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstrella)).BeginInit();
            this.SuspendLayout();
            // 
            // panelJuego
            // 
            this.panelJuego.BackColor = System.Drawing.SystemColors.Info;
            this.panelJuego.Controls.Add(this.pictureBoxjugador);
            this.panelJuego.Controls.Add(this.pictureBoxEstrella);
            this.panelJuego.Location = new System.Drawing.Point(61, 112);
            this.panelJuego.Name = "panelJuego";
            this.panelJuego.Size = new System.Drawing.Size(695, 317);
            this.panelJuego.TabIndex = 0;
            // 
            // pictureBoxjugador
            // 
            this.pictureBoxjugador.Image = global::Atraparestrellas.Properties.Resources.jugador_removebg_preview;
            this.pictureBoxjugador.Location = new System.Drawing.Point(57, 47);
            this.pictureBoxjugador.Name = "pictureBoxjugador";
            this.pictureBoxjugador.Size = new System.Drawing.Size(94, 83);
            this.pictureBoxjugador.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxjugador.TabIndex = 1;
            this.pictureBoxjugador.TabStop = false;
            // 
            // pictureBoxEstrella
            // 
            this.pictureBoxEstrella.Image = global::Atraparestrellas.Properties.Resources.estrella_removebg_preview;
            this.pictureBoxEstrella.Location = new System.Drawing.Point(390, 204);
            this.pictureBoxEstrella.Name = "pictureBoxEstrella";
            this.pictureBoxEstrella.Size = new System.Drawing.Size(82, 65);
            this.pictureBoxEstrella.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxEstrella.TabIndex = 0;
            this.pictureBoxEstrella.TabStop = false;
            // 
            // lblPuntos
            // 
            this.lblPuntos.AutoSize = true;
            this.lblPuntos.Font = new System.Drawing.Font("STHupo", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPuntos.ForeColor = System.Drawing.Color.LightCoral;
            this.lblPuntos.Location = new System.Drawing.Point(304, 41);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(212, 45);
            this.lblPuntos.TabIndex = 1;
            this.lblPuntos.Text = "Puntos: 0";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 50;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPuntos);
            this.Controls.Add(this.panelJuego);
            this.Name = "Form1";
            this.Text = "Form1";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.panelJuego.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxjugador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstrella)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelJuego;
        private System.Windows.Forms.PictureBox pictureBoxjugador;
        private System.Windows.Forms.PictureBox pictureBoxEstrella;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.Timer timer1;
    }
}

