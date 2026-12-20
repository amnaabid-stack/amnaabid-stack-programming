using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GaneOOP
{
    public partial class Form1 : Form
    {
        List<PictureBox> fireList = new List<PictureBox>();
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                myPlayer.Left -= 10;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                myPlayer.Left += 10;
            }

            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image img = Properties.Resources.projectile;
                PictureBox fire = new PictureBox();

                fire.Height = 20;
                fire.Width = 10;
                fire.Image = img;
                fire.SizeMode = PictureBoxSizeMode.StretchImage;
                fire.BackColor = Color.Transparent;
                fire.Left = myPlayer.Left + (myPlayer.Width / 2) - 5;
                fire.Top = myPlayer.Top;

                fireList.Add(fire);
                this.Controls.Add(fire);
            }

            foreach (PictureBox fire in fireList.ToList())
            {
                fire.Top -= 20;

                if (fire.Bottom < 0)
                {
                    fireList.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
        }
    }
}
