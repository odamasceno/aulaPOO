using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aula_Pratica
{
    public partial class Form1 : Form
    {

        int velX = 5;
        int velY = 5;
        public Form1()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int W = this.Size.Width - 10;
            int H = this.Size.Height - 45;
            int imageW = pct.Size.Width;
            int imageH = pct.Size.Height;


            int x = pct.Location.X;
            int y = pct.Location.Y;

            x += velX;
            y += velY;

            if ((x > (W - imageW)) || (x < 0))
            {
                velX = -velX;
            }
            else
            {
                pct.Location = new Point(x, y);
            }
           
            
            if ((y > (H - imageH)) || (y < 0))
            {
                velY = -velY;
            }
            else
            {
                pct.Location = new Point(x, y);
            }


        }
    }
}
