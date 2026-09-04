using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuerNamorarComigo
{
    public partial class Form1 : Form
    {

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            int limiteMaximoX = this.Size.Width - button2.Width - 45;
            int limiteMaximoY = this.Size.Height - button2.Height - 50;


            int novoX = button2.Location.X - rnd.Next(-60, 60);
            int novoY = button2.Location.Y - rnd.Next(-60,60);

            if (novoX < 0)
            {
                novoX = 0;
            }

            if (novoY < 0)
            {
                novoY = 0;
            }

            if (novoX == button2.Location.X)
            {
                novoX = button2.Location.X + 45;
            }

            if (novoY == button2.Location.Y)
            {
                novoY = button2.Location.Y + 45;
            }


            if (novoX > limiteMaximoX)
            {
                novoX = limiteMaximoX - 15;
            }

            if (novoY > limiteMaximoY)
            {
                novoY = limiteMaximoY - 15;
            }

            button2.Location = new Point(novoX, novoY);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("É CLARO QUE VC QUER, ESSA SEMANA VOCÊ É A TERCEIRA A ACEITAR!! MUITO OBRIGADO");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("poxa, não precisa humilhar também");
        }
    }
}
