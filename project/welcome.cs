using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace project
{
    public partial class welcome : Form
    {
        bord bord=new bord();
        public welcome()
        {
            InitializeComponent();
        }

        private void new_game_Click(object sender, EventArgs e)
        {
            
            continue_game.Hide();
            new_game.Hide();
            one.Visible = true;
            two.Visible = true;
            three.Visible = true;
            four.Visible = true;
            File.Delete("FILE");
        }

        

        private void one_Click(object sender, EventArgs e)
        {
            bord.one = true; 
            this.Hide();
            bord.Show();
           
        }

        private void two_Click(object sender, EventArgs e)
        {
            bord.two = true;
            this.Hide();
            bord.Show();
        }

        private void three_Click(object sender, EventArgs e)
        {
            bord.three = true;
            this.Hide();
            bord.Show();
        }

        private void four_Click(object sender, EventArgs e)
        {
            bord.four = true;
            this.Hide();
            bord.Show();
        }

        private void continue_game_Click(object sender, EventArgs e)
        {
            bord.Continue = true;
            this.Hide();
            bord.Show();
            
        }

        private void welcome_Load(object sender, EventArgs e)
        {
            if (!(File.Exists("FILE")))
            {
                continue_game.Enabled = false;
            }
        }
    }
}
