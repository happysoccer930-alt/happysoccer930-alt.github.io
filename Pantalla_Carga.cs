using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Presentacio
{
   
    public partial class Pantalla_Carga : Form
    {
        private Bitmap[] frames;
        private int frameActual = 0;

        public Pantalla_Carga()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string carpeta = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "frames");

            frames = new Bitmap[49];

            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = new Bitmap(
                    Path.Combine(carpeta, $"xd_{i + 1:D4}.png"));
            }

            picAnimacion.SizeMode = PictureBoxSizeMode.StretchImage;
            picAnimacion.Image = frames[0];

            timer1.Interval = 250;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (frameActual < frames.Length - 1)
            {
                frameActual++;
                picAnimacion.Image = frames[frameActual];
                return;
            }

            timer1.Stop();

            Login login = new Login();
            login.FormClosed += (s, args) => Close();
            login.Show();
            Hide();
        }
    }
}
