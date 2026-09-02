using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aula_Pratica_CaraOuCoroa
{
    public partial class Form1 : Form
    {

        int frame = 0;
        string tipo = string.Empty;
        string escolhido = string.Empty;
        int tempo;
        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (frame % 2 == 0)
            {
                pct.Image = Image.FromFile(@"Imagens\MoedaCara.png");
                tipo = "Cara";
            }
            else
            {
                tipo = "Coroa";
                pct.Image = Image.FromFile(@"Imagens\MoedaCoroa.png");
            }

            if (frame <= tempo)
            {
                frame++;
            }
            else
            {
                timer1.Stop();
                frame = 0;
                if (tipo == escolhido)
                {
                    label1.Text = "VOCÊ VENCEU, AINDA TEM SUA CASA \n TENTAR DE NOVO?";
                }
                else
                {
                    label1.Text = "ACHO QUE VOCÊ PERDEU SUA CASA \n TENTAR DE NOVO?";
                }
                
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            tempo = rnd.Next(10, 30);
            timer1.Start();
            escolhido = comboBox1.Text;
        }
    }
}
