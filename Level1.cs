using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Zmeika.logic;
using static Zmeika.logic.filling;
namespace Zmeika
{
    public partial class Level1 : Form
    {
        public readonly GridRenderer gridRenderer = new GridRenderer();

        public Level1()
        {
            InitializeComponent();
        }

        private void Level1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = gridRenderer.CreateGrid(pictureBox1.Width, pictureBox1.Height, 20);
        }
    }

}
