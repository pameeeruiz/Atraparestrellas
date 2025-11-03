using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atraparestrellas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int velocidad = 10;
            switch (e.KeyCode)
            {
                case Keys.Left:
                    if (pictureBoxjugador.Left - velocidad >= 0)
                    {
                        pictureBoxjugador.Left -= velocidad;
                    }
                    else
                    {
                        pictureBoxjugador.Left = 0;
                    }
                    break;
                case Keys.Right:
                    int maxLeft = panelJuego.ClientSize.Width - pictureBoxjugador.Width;
                    if (pictureBoxjugador.Left + velocidad <= maxLeft)
                    {
                        pictureBoxjugador.Left += velocidad;
                    }
                    else
                    {
                        pictureBoxjugador.Left = maxLeft;
                    }
                    break;
                case Keys.Up:
                    if (pictureBoxjugador.Top - velocidad >= 0)
                    {
                        pictureBoxjugador.Top -= velocidad;
                    }
                    else
                    {
                        pictureBoxjugador.Top = 0;
                    }
                    break;
                case Keys.Down:
                    int maxTop = panelJuego.ClientSize.Height - pictureBoxjugador.Height;
                    if (pictureBoxjugador.Top + velocidad <= maxTop)
                    {
                        pictureBoxjugador.Top += velocidad;
                    }
                    else
                    {
                        pictureBoxjugador.Top = maxTop;
                    }
                    break;


            }
        }

        Random rand = new Random();
        int puntos = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureBoxjugador.Bounds.IntersectsWith(pictureBoxEstrella.Bounds))
            {
                puntos++;
                lblPuntos.Text = "Puntos: " + puntos.ToString();
                int x = rand.Next(0, panelJuego.ClientSize.Width - pictureBoxEstrella.Width);
                int y = rand.Next(0, panelJuego.ClientSize.Height - pictureBoxEstrella.Height);
                pictureBoxEstrella.Location = new Point(x, y);
            }

        }
    }
}
