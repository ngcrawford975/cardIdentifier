using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cardIdentifier
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            cardName.Text = "8 of diamonds";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            cardName.Text = "2 of clubs";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            cardName.Text = "King of spades";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            cardName.Text = "Ace of spades";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            cardName.Text = "Black joker";
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
