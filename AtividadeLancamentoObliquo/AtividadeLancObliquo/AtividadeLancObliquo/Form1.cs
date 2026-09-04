using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadeLancObliquo
{
    public partial class Form1 : Form
    {
        double x = 0;
        double y = 0;
        double velX = 0;
        double velY = 0;

        double novoX = 0;
        double novoY = 0;

        double tempo = 0;

        public Form1()
        {
            InitializeComponent();
            x = pictureBox2.Location.X;
            y = pictureBox2.Location.Y;
            novoX = x;
            novoY = y;
        }

        private void button1_Click(object sender, EventArgs e)
        {
             velX = 0;
             velY = 0;
            try
            {
                velX = Convert.ToDouble(textBox1.Text);
                velY = Convert.ToDouble(textBox2.Text);
                tempo = 0;
                timer1.Start();
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Numero Invalido");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tempo += 0.03;

            double escala = 20;

            novoX = x + (velX * tempo * escala);

            novoY = y - (velY * tempo * escala)  + ((9.81 * escala / 2) * (tempo*tempo));

            pictureBox2.Location = new Point((int)novoX,(int)novoY);


            int limiteMaximoX = this.Size.Width - pictureBox2.Width - 45;
            int limiteMaximoY = this.Size.Height - pictureBox2.Height - 50;

            if((pictureBox2.Location.X > limiteMaximoX) || (pictureBox2.Location.Y > limiteMaximoY))
            {
                timer1.Stop();
                pictureBox2.Location = new Point((int)x, (int)y);
            }
        }
    }
}
