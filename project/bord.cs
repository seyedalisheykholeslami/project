using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Media;
using Microsoft.VisualBasic.PowerPacks;
namespace project
{
    public partial class bord : Form
    {
        public bord()
        {
            InitializeComponent();
        }
       
        int [] left = new int[16];
        int [] top = new int[16];
        bool[] check = new bool[12];
        bool[]tasvisible = new bool[4];
        bool[] timercheck = new bool[3];
        string[] file = new string[83];
        string[] Y = new string[16];
        string[] B = new string[12];
        string[] P =new string[16];
        string[] T = new string[4];
        string[] T2 = new string[3];
        object[] tag = new object[16];

        public bool one, two, three, four,Continue;
        public welcome handler;
        int indexr, indexb, indexg, indexy;
        int[] redp = { 1, 2, 3, 4 };
        int[] bluep = { 1, 2, 3, 4 };
        int[] greenp = { 1, 2, 3, 4 };
        int[] yellowp = { 1, 2, 3, 4 };
        OvalShape Shape,point;
        bool red = true, blue = true, green = true, yellow = true;
        bool r, b, g, y;
        int t , tasred,tasblue,tasgreen,tasyellow
                ,moveicon,icon=1,icon2=1,icon3=1;
        SoundPlayer tas = new SoundPlayer("tas.wav");
        SoundPlayer mohre = new SoundPlayer("moh.wav");
        Random rnd = new Random();
        private void check_point()
        {
            int point = 1;
            if (yellow_1.Enabled==false && yellow_1.Enabled == false 
             && yellow_1.Enabled == false && yellow_1.Enabled == false)
            {
                MessageBox.Show("بازیکن زرد "+point+"شد");
                point++;
            }
            if (green_1.Enabled == false && green_2.Enabled == false
             && green_4.Enabled == false && green_3.Enabled == false)
            {
                MessageBox.Show("بازیکن سبز " + point + "شد");
                point++;
            }
            if (blue_1.Enabled == false && blue_2.Enabled == false
             && blue_4.Enabled == false && blue_3.Enabled == false)
            {
                MessageBox.Show("بازیکن ابی " + point + "شد");
                point++;
            }
            if (yellow_1.Enabled == false && yellow_1.Enabled == false
             && yellow_1.Enabled == false && yellow_1.Enabled == false)
            {
                MessageBox.Show("بازیکن قرمز " + point + "شد");
                point++;
            }

        }
        private void red_point()
        {
            if (one == true)
            {
                if ( tasred != 0 && r == true)
                {
                   
                    tas_red.Visible = false;
                    tas_blue.Visible = true;
                    t = 1;
                    bluet.Enabled = true;
                    
                }
                else if (tasred==6)
                {
                    tas_red.Visible = true;
                }
            }
            else
            {
                if ( tasred != 0 && r == true)
                {
                    tas_red.Visible = false;
                    tas_blue.Visible = true;
                }
            }
        }
        private void blue_point()
        {
            if (one == true)
            {
                if ( tasblue != 0 && b == true)
                {
                    
                    tas_blue.Visible = false;
                    tas_green.Visible = true;
                    t = 1;
                    greent.Enabled = true;
                    
                }
                else if (tasblue== 6)
                {
                    tas.Play();
                    t = 1;
                    bluet.Enabled = true;
                }
            }
            else if (two == true)
            {
                if ( tasblue != 0 && b == true)
                {
                    
                    tas_blue.Visible = false;
                    tas_green.Visible = true;
                    t = 1;
                    greent.Enabled = true;
                    
                }
            }
            else if (three == true && four == true)
            {
                if ( tasblue != 0 && b == true)
                {
                    tas_blue.Visible = false;
                    tas_green.Visible = true;
                }
            }
        }
        private void green_point()
        {
            if (one == true || two == true)
            {
                if ( tasgreen != 0 && g == true)
                {         
                    tas_green.Visible = false;
                    tas_yellow.Visible = true;
                    t = 1;
                    yellowt.Enabled = true;                   
                }
                else if (tasgreen == 6)
                {
                    tas.Play();
                    t = 1;
                    greent.Enabled = true;
                   
                }
            }
            else if (three == true)
            {
                if ( tasgreen != 0 && g == true)
                {
                    tas.Play();
                    tas_green.Visible = false;
                    tas_yellow.Visible = true;
                    t = 1;
                    yellowt.Enabled = true;
                    
                }
            }
            else if (four == true)
            {
                if ( tasgreen != 0 && g == true)
                {
                    tas_green.Visible = false;
                    tas_yellow.Visible = true;
                }
            }
        }
        private void yellow_point()
        {
            if (one == true || two == true || three == true)
            {
                if ( tasyellow != 0 && y == true)
                {
                    tas_yellow.Visible = false;
                    tas_red.Visible = true;

                }
                else if (tasyellow == 6)
                {
                    t = 1;
                    yellowt.Enabled = true;
                    tas.Play();
                }
            }
            else if (four == true)
            {
                if ( tasyellow != 0 && y == true)
                {
                    tas_yellow.Visible = false;
                    tas_red.Visible = true;
                }
            }
        }
        private void burn(OvalShape n)
        {
            if (red_1.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != red_1.BackColor)
                {
                    red_1.Location = new Point(44,43);
                    red_1.Tag = "";
                }
            }
             if (red_2.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != red_1.BackColor)
                {
                    red_2.Location = new Point(110,43);
                    red_2.Tag = "";
                }
            }
             if (red_3.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != red_1.BackColor)
                {
                    red_3.Location = new Point(44,105);
                    red_3.Tag = "";
                }
            }
             if (red_4.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != red_1.BackColor)
                {
                    red_4.Location = new Point(110,105);
                    red_4.Tag = "";
                }
            }
             if (red_1.Tag == "" && red_2.Tag == "" && red_3.Tag == "" && red_4.Tag == "")
             {
                 red = true;
             }
             if (blue_1.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != blue_1.BackColor)
                {
                    blue_1.Location = new Point(635,41);
                    blue_1.Tag = "";
                }
            }
             if (blue_2.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != blue_1.BackColor)
                {
                    blue_2.Location = new Point(700, 42);
                    blue_2.Tag = "";
                }
            }
             if (blue_3.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != blue_1.BackColor)
                {
                    blue_3.Location = new Point(635, 105);
                    blue_3.Tag = "";
                }
            }
             if (blue_4.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != blue_1.BackColor)
                {
                    blue_4.Location = new Point(700, 105);
                    blue_4.Tag = "";
                }
            }
             if (blue_1.Tag == "" && blue_2.Tag == "" && blue_3.Tag == "" && blue_4.Tag == "")
             {
                 blue = true;
             }
             if (green_1.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != green_1.BackColor)
                {
                    green_1.Location = new Point(635, 609);
                    green_1.Tag = "";
                }
            }
             if (green_2.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != green_1.BackColor)
                {
                    green_2.Location = new Point(700, 609);
                    green_2.Tag = "";
                }
            }
             if (green_3.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != green_1.BackColor)
                {
                    green_3.Location = new Point(635, 672);
                    green_3.Tag = "";
                }
            }
             if (green_4.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != green_1.BackColor)
                {
                    green_4.Location = new Point(700, 672);
                    green_4.Tag = "";
                }
            }
             if (green_1.Tag == "" && green_2.Tag == "" && green_3.Tag == "" && green_4.Tag == "")
             {
                 green = true;
             }
             if (yellow_1.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != yellow_1.BackColor)
                {
                    yellow_1.Location = new Point(43, 609);
                    yellow_1.Tag = "";
                }
            }
             if (yellow_2.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != yellow_1.BackColor)
                {
                    yellow_2.Location = new Point(109, 609);
                    yellow_2.Tag = "";
                }
            }
            if (yellow_3.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != yellow_1.BackColor)
                {
                    yellow_3.Location = new Point(43, 672);
                    yellow_3.Tag = "";
                }
            }
             if (yellow_4.Bounds.IntersectsWith(n.Bounds))
            {
                if (n.BackColor != yellow_1.BackColor)
                {
                    yellow_4.Location = new Point(109, 672);
                    yellow_4.Tag = "";
                }
            }
             if (yellow_1.Tag == "" && yellow_2.Tag == "" && yellow_3.Tag == "" && yellow_4.Tag == "")
             {
                 yellow = true;
             }
         
        }
        private void save()
        { //                                                                  مهره ها
            left[0] = red_1.Left; top[0] = red_1.Top;
            left[1] = red_2.Left; top[1] = red_2.Top;
            left[2] = red_3.Left; top[2] = red_3.Top;
            left[3] = red_4.Left; top[3] = red_4.Top;
            left[4] = blue_1.Left; top[4] = blue_1.Top;
            left[5] = blue_2.Left; top[5] = blue_2.Top;
            left[6] = blue_3.Left; top[6] = blue_3.Top;
            left[7] = blue_4.Left; top[7] = blue_4.Top;
            left[8] = green_1.Left; top[8] = green_1.Top;
            left[9] = green_2.Left; top[9] = green_2.Top;
            left[10] = green_3.Left; top[10] = green_3.Top;
            left[11] = green_4.Left; top[11] = green_4.Top;
            left[12] = yellow_1.Left; top[12] = yellow_1.Top;
            left[13] = yellow_2.Left; top[13] = yellow_2.Top;
            left[14] = yellow_3.Left; top[14] = yellow_3.Top;
            left[15] = yellow_4.Left; top[15] = yellow_4.Top;
            for (int i = 0; i <left.Length; i++)
            {
                string temp = left[i].ToString();
                File.AppendAllText("FILE", temp+"\r\n");
            }
            for (int i = 0; i < top.Length; i++)
            {
                string temp = top[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            //                                                                          بولین ها
            check[0] = one; check[1] = two; check[2] = three;
            check[3] = four; check[4] = red; check[5] = blue;
            check[6] = green; check[7] = yellow; check[8] = r;
            check[9] = b; check[10] = g; check[11] = y;
            for (int i = 0; i < check.Length; i++)
            {
                string temp = check[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
                
            }
            //                                                                           ارایه ها
            for (int i = 0; i < 4; i++)
            {
                string temp = redp[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            for (int i = 0; i < 4; i++)
            {
                string temp = bluep[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            for (int i = 0; i < 4; i++)
            {
                string temp = greenp[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            for (int i = 0; i < 4; i++)
            {
                string temp = yellowp[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            //                                                                                  ویزیبل تاس ها
            tasvisible[0] = tas_red.Visible; tasvisible[1] = tas_blue.Visible;
            tasvisible[2] = tas_green.Visible; tasvisible[3] = tas_yellow.Visible;
            for (int i = 0; i < 4; i++)
            {
                string temp = tasvisible[i].ToString();
                File.AppendAllText("FILE", temp + "\r\n");
            }
            if (one==true)
            {
                if (tas_blue.Visible==true)
                {
                    timercheck[0] = true;
                }
                else if (tas_green.Visible==true)
                {
                    timercheck[1] = true;
                }
                else if (tas_yellow.Visible==true)
                {
                    timercheck[2] = true;
                }
            }
            else if (two==true)
            {
                  
                   if (tas_green.Visible==true)
                   {
                       timercheck[1] = true;
                   }
                   else if (tas_yellow.Visible == true)
                   {
                       timercheck[2] = true;
                   }
            }
            else if (three==true)
            {
                
                   if (tas_yellow.Visible == true)
                   {
                       timercheck[2] = true;
                   }
            }
            
            for (int i = 0; i < timercheck.Length; i++)
            {
                 string temp = timercheck[i].ToString();
                 File.AppendAllText("FILE", temp + "\r\n");
            }
            
            tag[0] = red_1.Tag;
            tag[1] = red_2.Tag;
            tag[2] = red_3.Tag;
            tag[3] = red_4.Tag;
            tag[4] = blue_1.Tag;
            tag[5] = blue_2.Tag;
            tag[6] = blue_3.Tag;
            tag[7] = blue_4.Tag;
            tag[8] = green_1.Tag;
            tag[9] = green_2.Tag;
            tag[10] = green_3.Tag;
            tag[11] = green_4.Tag;
            tag[12] = yellow_1.Tag;
            tag[13] = yellow_2.Tag;
            tag[14] = yellow_3.Tag;
            tag[15] = yellow_4.Tag;
            for (int i = 0; i < tag.Length; i++)
            {
                File.AppendAllText("FILE", tag[i] + "\r\n");
            }
        }
        private void bord_Load(object sender, EventArgs e)
        {
            mohre.Load();
            tas.Load();
            if (Continue == true)
            {
                file = File.ReadAllLines("FILE");
                for (int i = 0; i < 16; i++)
                {
                    left[i] = int.Parse(file[i]);
                }
                for (int i = 16,j=0; i < 32; i++,j++)
                {
                    top[j] = int.Parse(file[i]);
                }
                red_1.Location = new Point(left[0], top[0]);
                red_2.Location = new Point(left[1], top[1]);
                red_3.Location = new Point(left[2], top[2]);
                red_4.Location = new Point(left[3], top[3]);
                blue_1.Location = new Point(left[4], top[4]);
                blue_2.Location = new Point(left[5], top[5]);
                blue_3.Location = new Point(left[6], top[6]);
                blue_4.Location = new Point(left[7], top[7]);
                green_1.Location = new Point(left[8], top[8]);
                green_2.Location = new Point(left[9], top[9]);
                green_3.Location = new Point(left[10], top[10]);
                green_4.Location = new Point(left[11], top[11]);
                yellow_1.Location = new Point(left[12], top[12]);
                yellow_2.Location = new Point(left[13], top[13]);
                yellow_3.Location = new Point(left[14], top[14]);
                yellow_4.Location = new Point(left[15], top[15]);
                File.WriteAllText("X", "");
                File.WriteAllText("Y", "");
                //                                                      بولین ها
                for (int i = 32, j = 0; i <44; i++, j++)
                {
                    check[j] = bool.Parse(file[i]);
                }
                one = check[0]; two = check[1]; three = check[2]; four = check[3];
                red = check[4]; blue = check[5]; green = check[6]; yellow = check[7];
                r = check[8]; b = check[9]; g = check[10]; y = check[11];
                //                                                            ارایه ها
                for (int i = 44,j=0; i < 48; i++,j=0)
                {
                    redp[j] = int.Parse(file[i]);
                }
                for (int i =  48,j=0; i < 52; i++,j++)
                {
                    bluep[j] = int.Parse(file[i]);
                }
                for (int i = 52, j = 0; i < 56; i++, j++)
                {
                    greenp[j] = int.Parse(file[i]);
                }
                for (int i = 56, j = 0; i < 60; i++, j++)
                {
                    yellowp[j] = int.Parse(file[i]);
                }
                //                                                            ویزیبل تاس ها
                for (int i = 60,j=0; i < 64; i++,j++)
                {
                    tasvisible[j] = bool.Parse(file[i]);
                }
                tas_red.Visible = tasvisible[0]; tas_blue.Visible = tasvisible[1];
                tas_green.Visible = tasvisible[2]; tas_yellow.Visible = tasvisible[3];
                for (int i = 64,j=0; i < 67; i++,j++)
                {
                    timercheck[j] = bool.Parse(file[i]);
                }

                 bluet.Enabled = timercheck[0];
                greent.Enabled = timercheck[1];
                yellowt.Enabled = timercheck[2];

                red_1.Tag = file[67]; red_2.Tag = file[68]; red_3.Tag = file[69]; red_4.Tag = file[70];
                blue_1.Tag = file[71]; blue_2.Tag = file[72]; blue_3.Tag = file[73]; blue_4.Tag = file[74];
                green_1.Tag = file[75]; green_2.Tag = file[76]; green_3.Tag = file[77]; green_4.Tag = file[78];
                yellow_1.Tag = file[79]; yellow_2.Tag = file[80]; yellow_3.Tag = file[81]; yellow_4.Tag = file[82];
            }
            File.Delete("FILE");
        }
        private void tas_red_Click(object sender, EventArgs e)
        {
            
            t = 1;
            
            redt.Enabled = true;
            tas.Play();
            
        }
        private void tas_blue_Click(object sender, EventArgs e)
        {
            if (two==true||three==true||four==true)
            {
                t = 1;
                bluet.Enabled = true;
                tas.Play();
               
            }
        }
        private void tas_green_Click(object sender, EventArgs e)
        {
            if (three == true || four == true)
            {
                t = 1;
                greent.Enabled = true;
                tas.Play();
                
            }
        }
        private void tas_yellow_Click(object sender, EventArgs e)
        {
            if (four == true)
            {
                t = 1;
                yellowt.Enabled = true;
                tas.Play();
                
            }
        }
        //                                                             tas & move
        private void red_click(object sender, MouseEventArgs e)
        {
            if (one==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasred == 6 && e.Button == MouseButtons.Right && shape.Tag==null)
                {
                    shape.Location = new Point(43, 294);
                    tasred = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && r == true && shape.Tag != null)
                {
                    movet.Enabled = true;
                }
            }
            else
            {
                OvalShape shape = sender as OvalShape;
                if (tasred == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
                {
                    shape.Location = new Point(43, 294);
                    tasred = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && r == true && shape.Tag != null)
                {

                    movet.Enabled = true;
                }
            }
        }

        private void blue_click(object sender, MouseEventArgs e)
        {
            if (two==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasblue == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
                {
                    shape.Location = new Point(438, 41);
                    tasblue = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && b == true && shape.Tag != null)
                {

                    movet.Enabled = true;
                }
            }
            else if (four == true || three==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasblue == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
                {
                    shape.Location = new Point(438, 41);
                    tasblue = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && b == true && shape.Tag != null)
                {

                    movet.Enabled = true;
                }
            }
           
        }

        private void green_click(object sender, MouseEventArgs e)
        {
            if (three==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasgreen == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
                {
                    shape.Location = new Point(702, 420);
                    tasgreen = 0;
                    moveicon = 0;
                }
                

                Shape = shape;
                if (e.Button == MouseButtons.Left && g == true && shape.Tag != null)
                {

                    movet.Enabled = true;
                }
            }
            else
            if (four==true)
            {
              OvalShape shape = sender as OvalShape;
              if (tasgreen == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
              {
                  shape.Location = new Point(702,420);
                  tasgreen = 0;
                  moveicon = 0;
              }
             
  
              Shape = shape;
              if (e.Button == MouseButtons.Left && g == true && shape.Tag != null)
              {
                  
                  movet.Enabled = true;
              }
            }
        }

        private void yellow_click(object sender, MouseEventArgs e)
        {
            if (four == true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasyellow == 6 && e.Button == MouseButtons.Right && shape.Tag == null)
                {
                    shape.Location = new Point(307, 672);
                    tasyellow = 0;
                    moveicon = 0;
                }
                
                Shape = shape;
                if (e.Button == MouseButtons.Left && y == true && shape.Tag != null)
                {
                    movet.Enabled = true;
                }
            }
        }
        private async void timer1_Tick(object sender, EventArgs e)
        {
            if (one == true)
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_red.ImageLocation = t + ".jpg";
                    t++;

                }
                else
                {
                    tasred = rnd.Next(1, 7);
                    moveicon = tasred;
                    r = true;
                    tas_red.ImageLocation = tasred + ".jpg";
                    redt.Enabled = false;
                    await Task.Delay(500);
                    if (tasred != 6 && red == true)
                    {
                        tas_blue.ImageLocation = tasred + ".jpg";
                        tas_red.Visible = false;
                        tas_blue.Visible = true;
                        t = 1;
                        bluet.Enabled = true;
                        tas.Play();
                    }
                    else
                    {
                        red = false;
                    }
                }
            }
            else
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_red.ImageLocation = t + ".jpg";
                    t++;

                }
                else
                {
                    tasred = rnd.Next(1, 7);
                    moveicon = tasred;
                    r = true;
                    tas_red.ImageLocation = tasred + ".jpg";
                    redt.Enabled = false;
                    await Task.Delay(500);
                    if (tasred != 6 && red == true)
                    {
                        tas_blue.ImageLocation = tasred + ".jpg";
                        tas_blue.Visible = true;
                        tas_red.Visible = false;

                    }
                    else
                    {
                        red = false;
                    }
                }
            }
        }
        private async void bluet_Tick(object sender, EventArgs e)
        {
            if (one==true)
            {
                if (t != 7)
                {
                    tas_blue.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {

                    tasblue = rnd.Next(1, 7);
                    moveicon = tasblue;
                    
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    b = true;
                    if (tasblue != 6 && blue == true)
                    {
                        tas_green.ImageLocation = tasblue + ".jpg";
                        tas_green.Visible = true;
                        tas_blue.Visible = false;
                        t = 1;
                        tas.Play();
                        greent.Enabled = true;
                       
                    }
                    else
                    {
                        if (tasblue == 6 && icon <= 4)
                        {

                            if (icon == 1)
                            {
                                blue_1.Location = new Point(438, 41);
                                burn(blue_1);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_1;
                            }
                            else if (icon == 2)
                            {
                                blue_2.Location = new Point(438, 41);
                                burn(blue_2);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_2;
                            }
                            else if (icon == 3)
                            {
                                blue_3.Location = new Point(438, 41);
                                burn(blue_3);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_3;
                            }
                            else if (icon == 4)
                            {
                                blue_4.Location = new Point(438, 41);
                                burn(blue_4);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_4;


                            }

                            t = 1;
                            bluet.Enabled = true;
                            tas.Play();
                        }
                        else
                        {
                            if (blue_1.Enabled == true && blue_1.Tag != null)
                            {
                                Shape = blue_1;
                            }
                            else if (blue_2.Enabled == true && blue_2.Tag != null)
                            {
                                Shape = blue_2;
                            }
                            else if (blue_3.Enabled == true && blue_3.Tag != null)
                            {
                                Shape = blue_3;
                            }
                            else if (blue_4.Enabled == true && blue_4.Tag != null)
                            {
                                Shape = blue_4;
                            }
                            if (b == true && Shape.Tag != null)
                            {
                                movet.Enabled = true;
                            }
                        }
                        blue = false;
                    }
                }
            }
            else
            if (two==true)
            {
                if (t != 7)
                {
                    tas_blue.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {

                    tasblue = rnd.Next(1, 7);
                    moveicon = tasblue;
                    
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    b = true;
                    if (tasblue != 6 && blue == true)
                    {
                        tas_green.ImageLocation = tasblue + ".jpg";
                        tas_green.Visible = true;
                        tas_blue.Visible = false;
                        t = 1;
                        tas.Play();
                        greent.Enabled = true;
                        
                    }
                    else
                    {
                        blue = false;
                    }
                }
            }
            if (four==true || three==true)
            {


                if (t != 7)
                {
                    tas_blue.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {

                    tasblue = rnd.Next(1, 7);
                    moveicon = tasblue;
                    
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    b = true;
                    if (tasblue != 6 && blue == true)
                    {
                        tas_green.ImageLocation = tasblue + ".jpg";
                        tas_green.Visible = true;
                        tas_blue.Visible = false;
                    }
                    else
                    {
                        blue = false;
                    }
                }
            }
        }

        private async void greent_Tick(object sender, EventArgs e)
        {
            if (two==true||one==true)
            {
                
                 Application.DoEvents();
            if (t != 7)
            {
                tas_green.ImageLocation = t + ".jpg";
                t++;
            }
            else
            {
                greent.Enabled = false;
                
                tasgreen = rnd.Next(1, 7);
                moveicon = tasgreen;
                tas_green.ImageLocation = tasgreen + ".jpg";
                await Task.Delay(500);
                g = true;
                if (tasgreen != 6 && green == true)
                {
                    tas_yellow.ImageLocation = tasgreen + ".jpg";
                    tas_yellow.Visible = true;
                    tas_green.Visible = false;
                    t = 1;
                    yellowt.Enabled = true;
                    tas.Play();
                }
                else
                {
                    if (tasgreen == 6 && icon2 <= 4)
                    {
                        if (icon2 == 1)
                        {
                            green_1.Location = new Point(702, 420);
                            burn(green_1);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_1;
                        }
                        else if (icon2 == 2)
                        {
                            green_2.Location = new Point(702, 420);
                            burn(green_2);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_2;
                        }
                        else if (icon2 == 3)
                        {
                            green_3.Location = new Point(702, 420);
                            burn(green_3);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_3;
                        }
                        else if (icon2 == 4)
                        {
                            green_4.Location = new Point(702, 420);
                            burn(green_4);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_4;
                        }
                        t = 1;
                        greent.Enabled = true;
                        tas.Play();
                    }
                    else
                    {

                        if (green_1.Enabled == true && green_1.Tag != null)
                        {
                            Shape = green_1;
                        }
                        else if (green_2.Enabled == true && green_2.Tag != null)
                        {
                            Shape = green_2;
                        }
                        else if (green_3.Enabled == true && green_3.Tag != null)
                        {
                            Shape = green_3;
                        }
                        else if (green_4.Enabled == true && green_4.Tag != null)
                        {
                            Shape = green_4;
                        }
                        if (g == true && Shape.Tag != null)
                        {
                            movet.Enabled = true;
                        }
                    }
                    green = false;
                }
            }
            }
            if (three==true)
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_green.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {
                    greent.Enabled = false;
                    
                    tasgreen = rnd.Next(1, 7);
                    moveicon = tasgreen;
                    tas_green.ImageLocation = tasgreen + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    g = true;
                    if (tasgreen != 6 && green == true)
                    {
                        tas_yellow.ImageLocation = tasgreen + ".jpg";
                        tas_yellow.Visible = true;
                        tas_green.Visible = false;
                        t = 1;
                        yellowt.Enabled = true;
                        tas.Play();
                    }
                    else
                    {

                        green = false;
                    }
                }
            }
            else
            if (four == true)
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_green.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {
                    greent.Enabled = false;
                    
                    tasgreen = rnd.Next(1, 7);
                    moveicon = tasgreen;
                    tas_green.ImageLocation = tasgreen + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    g = true;
                    if (tasgreen != 6 && green == true)
                    {
                        tas_yellow.ImageLocation = tasgreen + ".jpg";
                        tas_yellow.Visible = true;
                        tas_green.Visible = false;
                    }
                    else
                        green = false;
                }
            }
        }

         private async void yellowt_Tick(object sender, EventArgs e)
        {
            if (three==true||two==true||one==true)
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_yellow.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {

                    tasyellow = rnd.Next(1, 7);
                    moveicon = tasyellow;               
                    tas_yellow.ImageLocation = tasyellow + ".jpg";
                    yellowt.Enabled = false;
                    await Task.Delay(500);
                    y = true;
                    if (tasyellow != 6 && yellow == true)
                    {
                        tas_red.ImageLocation = tasyellow + ".jpg";
                        tas_red.Visible = true;
                        tas_yellow.Visible = false;

                    }
                    else
                    {
                        if (tasyellow == 6 && icon3 <= 4)
                        {

                            if (icon3 == 1)
                            {
                                yellow_1.Location = new Point(307, 672);
                                burn(yellow_1);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_1;
                            }
                            else if (icon3 == 2)
                            {
                                yellow_2.Location = new Point(307, 672);
                                burn(yellow_2);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_2;
                            }
                            else if (icon3 == 3)
                            {
                                yellow_3.Location = new Point(307, 672);
                                burn(yellow_3);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_3;
                            }
                            else if (icon3 == 4)
                            {
                                yellow_4.Location = new Point(307, 672);
                                burn(yellow_4);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_4;
                            }
                            t = 1;
                            yellowt.Enabled = true;
                            tas.Play();
                        }
                        else
                        {
                            if (yellow_1.Enabled == true && yellow_1.Tag != null)
                            {
                                Shape = yellow_1;
                            }
                            else if (yellow_2.Enabled == true && yellow_1.Tag != null)
                            {
                                Shape = yellow_2;
                            }
                            else if (yellow_3.Enabled == true && yellow_1.Tag != null)
                            {
                                Shape = yellow_3;
                            }
                            else if (yellow_4.Enabled == true && yellow_1.Tag != null)
                            {
                                Shape = yellow_4;
                            }
                            if (y == true && Shape.Tag != null)
                            {
                                movet.Enabled = true;
                            }
                        }
                        yellow = false;
                    }
                }
            }
            if (four==true)
            {
                Application.DoEvents();
                if (t != 7)
                {
                    tas_yellow.ImageLocation = t + ".jpg";
                    t++;
                }
                else
                {

                    tasyellow = rnd.Next(1, 7);
                    moveicon = tasyellow;
                    
                    tas_yellow.ImageLocation = tasyellow + ".jpg";
                    yellowt.Enabled = false;
                    await Task.Delay(500);
                    y = true;
                    if (tasyellow != 6 && yellow == true)
                    {
                        tas_red.ImageLocation = tasyellow + ".jpg";
                        tas_red.Visible = true;
                        tas_yellow.Visible = false;

                    }
                    else
                        yellow = false;
                }
            }
           
        }

        
        //                                                                        moveicon
      
        
     
        private void movet_Tick(object sender, EventArgs e)
        {
            if (moveicon != 0)
            {
               
                if (Shape.Tag == "top")
                {
                    if (point == Shape)
                    {
                        if (indexy > -1)
                        {
                            mohre.Play();
                            point.Top -= 63;
                            yellowp[indexy] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
                            yellow_point();
                            movet.Enabled = false;
                            r = false;
                            b = false;
                            g = false;
                            y = false;
                        }

                    }
                    else                  
                        Shape.Top -= 63;
                    
                }
                else if (Shape.Tag == "down")
                {
                    if (point == Shape)
                    {
                        if (indexb > -1)
                        {
                            mohre.Play();
                            Shape.Top += 63;
                            bluep[indexb] = 0;
                            Shape.Enabled = false;
                        }
                        else
                        {
                            blue_point();
                            movet.Enabled = false;
                            r = false;
                            b = false;
                            g = false;
                            y = false;
                        }
                    }
                    else          
                        Shape.Top += 63;
                    
                }
                else if (Shape.Tag == "left")
                {
                    if (point == Shape)
                    {
                        if (indexg > -1)
                        {
                            mohre.Play();
                            Shape.Left -= 66;
                            greenp[indexg] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
                            green_point();
                            movet.Enabled = false;
                            r = false;
                            b = false;
                            g = false;
                            y = false;
                        }
                    }
                    else                                          
                        Shape.Left -= 66;
                   
                }
                else if (Shape.Tag == "right")
                {
                    if (point == Shape)
                    {
                        if (indexr > -1)
                        {
                            mohre.Play();
                            Shape.Left += 66;
                            redp[indexr] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
                            red_point();
                            movet.Enabled = false;
                            r = false;
                            b = false;
                            g = false;
                            y = false;
                        }
                    }
                    else                    
                        Shape.Left += 66;
                    
                }
              mohre.Play();
                moveicon--;
               
            }
            else
            {
                burn(Shape);
                check_point();
                if (Shape.BackColor==red_1.BackColor && tasred!=6)
                {                   
                    red_point();
                    if(one ==true)
                    tas.Play();
                }
                else if (Shape.BackColor == blue_1.BackColor && tasblue != 6)
                {                 
                   blue_point();
                   if(two==true || one==true)
                   tas.Play();
                }
                else if (tasblue==6)
                {
                    t = 1;
                    bluet.Enabled = true;
                   
                } 
                else if (Shape.BackColor == green_1.BackColor && tasgreen != 6)
                {                   
                    green_point();
                    if (three == true || two == true || one == true)
                    tas.Play();
                }
                else if (tasgreen==6)
                {
                    t = 1;
                    greent.Enabled = true;
                  
                }
                else if (Shape.BackColor == yellow_1.BackColor && tasyellow != 6)
                {
                    yellow_point();
                }
                else if (tasyellow==6)
                {
                    t = 1;
                    yellowt.Enabled = true;
                   
                }
                movet.Enabled = false;
                
                r = false;
                b = false;
                g = false;
                y = false;
            }
                           
        }
        //                                                    جهت حرکت
        private void icon_Move(object sender, EventArgs e)
        {            
            OvalShape shape1 = sender as OvalShape;
            if (shape1.Bounds.IntersectsWith(up1.Bounds) || shape1.Bounds.IntersectsWith(up2.Bounds) || shape1.Bounds.IntersectsWith(up3.Bounds))
            {
                if (shape1.Bounds.IntersectsWith(up1.Bounds) && shape1.BackColor == yellow_1.BackColor) 
                {
                    burn(shape1);
                }
                shape1.Tag = "top";
            }
            if (shape1.Bounds.IntersectsWith(down1.Bounds) || shape1.Bounds.IntersectsWith(down2.Bounds) || shape1.Bounds.IntersectsWith(down3.Bounds))
            {
                if (shape1.Bounds.IntersectsWith(up1.Bounds) && shape1.BackColor == blue_1.BackColor)
                {
                    burn(shape1);
                }
                shape1.Tag = "down";
            }
            if (shape1.Bounds.IntersectsWith(left1.Bounds) || shape1.Bounds.IntersectsWith(left2.Bounds) || shape1.Bounds.IntersectsWith(left3.Bounds))
            {
                if (shape1.Bounds.IntersectsWith(up1.Bounds) && shape1.BackColor == green_1.BackColor)
                {
                    burn(shape1);
                }
                shape1.Tag = "left";
            }
            if (shape1.Bounds.IntersectsWith(right1.Bounds) || shape1.Bounds.IntersectsWith(right2.Bounds) || shape1.Bounds.IntersectsWith(right3.Bounds))
            {
                if (shape1.Bounds.IntersectsWith(right1.Bounds) && shape1.BackColor == red_1.BackColor)
                {
                    burn(shape1);
                }
                shape1.Tag = "right";
            }
            if (shape1.BackColor == red_1.BackColor && shape1.Bounds.IntersectsWith(point_red.Bounds))
            {
                shape1.Tag = "right";
                point = shape1;
                indexr = Array.IndexOf(redp, moveicon);
            }
            if (shape1.BorderColor == blue_1.BackColor && shape1.Bounds.IntersectsWith(point_blue.Bounds))
            {
                shape1.Tag = "down";
                point = shape1;
                indexb = Array.IndexOf(bluep, moveicon-1);
            }
            if (shape1.BorderColor == green_1.BackColor && shape1.Bounds.IntersectsWith(point_green.Bounds))
            {
                shape1.Tag = "left";
                point = shape1;
                indexg = Array.IndexOf(greenp, moveicon-1);
            }
            if (shape1.BackColor == yellow_1.BackColor && shape1.Bounds.IntersectsWith(point_yellow.Bounds))
            {
                shape1.Tag = "top";
                point = shape1;
                indexy = Array.IndexOf(yellowp, moveicon-1);
            }
        }
        private void bord_FormClosing(object sender, FormClosingEventArgs e)
        {
          
            DialogResult ch = MessageBox.Show("do you want to save game?", "save", MessageBoxButtons.YesNoCancel);
            if ( ch == DialogResult.Yes)
            {
               
               save();
            }
            else if (ch == DialogResult.Cancel)
            {
               
                e.Cancel = true;
            }
            }

        private void bord_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
            
        }
    }
}
