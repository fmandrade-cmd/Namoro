using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Namoro
{
    public partial class Form1 : Form
    {
        private Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();

            btnNao.MouseEnter += btnNao_MouseEnter;
            //pictureBox1.Visible = false;
        }

        private void btnSim_Click(object sender, EventArgs e)
        {
            MessageBox.Show("EU TE AMO!!!");
        }

  
        private void btnNao_MouseEnter(object sender, EventArgs e)
        {
            //Definimos os valores maximos das dimensoes das telas
            int maxHeight = this.ClientSize.Height;
            int maxWidth = this.ClientSize.Width;

            //Definimos novos valores aleatorios para as coordenedas X e Y auxiliares
            int novoX = rnd.Next(0, maxHeight);
            int novoY = rnd.Next(0, maxWidth);

            //Coordenadas do label
            int labelX = label1.Location.X;
            int labelY = label1.Location.Y;

            //coordenadas da imagem
            int pictureX = pictureBox1.Location.X;
            int pictureY = pictureBox1.Location.Y;

            //Coord do btnSIM
            int btnSIMX = btnSim.Location.X;
            int btnSIMY = btnSim.Location.Y;

            //Mudar a posicao do btnNao
            btnNao.Location = new Point(novoX, novoY);

            /*
             * O btnNAO desaparece depois de algumas interacoes, pq?
             */
        }
    }
}
