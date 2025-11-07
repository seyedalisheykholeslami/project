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
using Microsoft.VisualBasic.PowerPacks;

namespace project
{
    public partial class three_player : Form
    {
        public three_player()
        {
            InitializeComponent();
        }
        public welcome handler;
        int temp, temp2, temp3, temp4;
        int[] redp = { 1, 2, 3, 4 };
        int[] bluep = { 1, 2, 3, 4 };
        int[] greenp = { 1, 2, 3, 4 };
        int[] yellowp = { 1, 2, 3, 4 };
        OvalShape Shape, point;
        bool red = true, blue = true, green = true, yellow = true;
        bool r, b, g, y;
        int t, tasred, tasblue, tasgreen, tasyellow, moveicon,icon=1;
        Random rnd = new Random();

        //                                                                          tas
        private void tas_red_Click(object sender, EventArgs e)
        {
            t = 1;

            redt.Enabled = true;
        }
        private void tas_blue_Click(object sender, EventArgs e)
        {
            t = 1;

            bluet.Enabled = true;
        }

        private void tas_green_Click(object sender, EventArgs e)
        {
            t = 1;

            greent.Enabled = true;
        }

        private void tas_yellow_Click(object sender, EventArgs e)
        {
            
        }
        //                                                             tas & move
        private void red_click(object sender, MouseEventArgs e)
        {
            OvalShape shape = sender as OvalShape;
            if (tasred == 6 && e.Button == MouseButtons.Right)
            {
                shape.Location = new Point(43, 294);
                tasred = 0;
                moveicon = 0;

            }
            else if (tasred != 6 && tasred != 0 && e.Button == MouseButtons.Left && r == true)
            {
                tas_red.Visible = false;
                tas_blue.Visible = true;
            }
            Shape = shape;
            if (e.Button == MouseButtons.Left && r == true)
            {

                movet.Enabled = true;
            }
        }

        private void blue_click(object sender, MouseEventArgs e)
        {
            OvalShape shape = sender as OvalShape;
            if (tasblue == 6 && e.Button == MouseButtons.Right)
            {
                shape.Location = new Point(438, 41);
                tasblue = 0;
                moveicon = 0;
            }
            else if (tasblue != 6 && tasblue != 0 && e.Button == MouseButtons.Left && b == true)
            {
                tas_blue.Visible = false;
                tas_green.Visible = true;
            }
            Shape = shape;
            if (e.Button == MouseButtons.Left && b == true)
            {

                movet.Enabled = true;
            }
        }

        private void green_click(object sender, MouseEventArgs e)
        {
            OvalShape shape = sender as OvalShape;
            if (tasgreen == 6 && e.Button == MouseButtons.Right)
            {
                shape.Location = new Point(702, 420);
                tasgreen = 0;
                moveicon = 0;
            }
            else if (tasgreen != 6 && tasgreen != 0 && e.Button == MouseButtons.Left && g == true)
            {
                tas_green.Visible = false;
                tas_yellow.Visible = true;
                t = 1;
                yellowt.Enabled = true;
            }

            Shape = shape;
            if (e.Button == MouseButtons.Left && g == true)
            {

                movet.Enabled = true;
            }
        }

        
        private async void timer1_Tick(object sender, EventArgs e)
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
        private async void bluet_Tick(object sender, EventArgs e)
        {
           
        }

        private async void greent_Tick(object sender, EventArgs e)
        {
            
        }

        private async void yellowt_Tick(object sender, EventArgs e)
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
                y = true;
                tas_yellow.ImageLocation = tasyellow + ".jpg";
                yellowt.Enabled = false;
                await Task.Delay(500);
                if (tasyellow != 6 && yellow == true)
                {
                    tas_red.ImageLocation = tasyellow + ".jpg";
                    tas_red.Visible = true;
                    tas_yellow.Visible = false;

                }
                else
                {
                    if (tasyellow == 6 )
                    {
                        
                        if (icon==1)
                        {
                            yellow_1.Location = new Point(307, 672);
                            tasyellow = 0;
                            moveicon = 0;
                            icon++;
                            Shape = yellow_1;
                        }
                        else if (icon == 2)
                        {
                            yellow_2.Location = new Point(307, 672);
                            tasyellow = 0;
                            moveicon = 0;
                            icon++;
                            Shape = yellow_2;
                        }
                        else if (icon == 3)
                        {
                            yellow_3.Location = new Point(307, 672);
                            tasyellow = 0;
                            moveicon = 0;
                            icon++;
                            Shape = yellow_3;
                        }
                        else if (icon == 4)
                        {
                            yellow_4.Location = new Point(307, 672);
                            tasyellow = 0;
                            moveicon = 0;
                            icon++;
                            Shape = yellow_4;
                        }
                        t = 1;
                        yellowt.Enabled = true;
                    }
                    else if (tasyellow != 6 && tasyellow != 0  && y == true)
                    {
                        tas_yellow.Visible = false;
                        tas_red.Visible = true;
                    }
                   
                    if (y == true)
                    {
                        movet.Enabled = true;
                    }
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
                        if (temp > -1)
                        {
                            point.Top -= 63;
                            yellowp[temp] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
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
                        if (temp3 > -1)
                        {
                            Shape.Top += 63;
                            bluep[temp3] = 0;
                            Shape.Enabled = false;
                        }
                        else
                        {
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
                        if (temp2 > -1)
                        {
                            Shape.Left -= 66;
                            greenp[temp2] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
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
                        if (temp4 > -1)
                        {
                            Shape.Left += 66;
                            redp[temp4] = 0;
                            point.Enabled = false;
                        }
                        else
                        {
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
                moveicon--;
            }
            else
            {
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
                shape1.Tag = "top";
            if (shape1.Bounds.IntersectsWith(down1.Bounds) || shape1.Bounds.IntersectsWith(down2.Bounds) || shape1.Bounds.IntersectsWith(down3.Bounds))
                shape1.Tag = "down";
            if (shape1.Bounds.IntersectsWith(left1.Bounds) || shape1.Bounds.IntersectsWith(left2.Bounds) || shape1.Bounds.IntersectsWith(left3.Bounds))
                shape1.Tag = "left";
            if (shape1.Bounds.IntersectsWith(right1.Bounds) || shape1.Bounds.IntersectsWith(right2.Bounds) || shape1.Bounds.IntersectsWith(right3.Bounds))
                shape1.Tag = "right";

            if (shape1.BackColor.Name == "Brown" && shape1.Bounds.IntersectsWith(point_red.Bounds))
            {
                shape1.Tag = "right";
                point = shape1;
                temp4 = Array.IndexOf(redp, moveicon);
            }
            if (shape1.BorderColor.Name == "Navy" && shape1.Bounds.IntersectsWith(point_blue.Bounds))
            {
                shape1.Tag = "down";
                point = shape1;
                temp3 = Array.IndexOf(bluep, moveicon - 1);
            }
            if (shape1.BorderColor.Name == "Green" && shape1.Bounds.IntersectsWith(point_green.Bounds))
            {
                shape1.Tag = "left";
                point = shape1;
                temp2 = Array.IndexOf(greenp, moveicon - 1);
            }
            if (shape1.BackColor.Name == "Snow" && shape1.Bounds.IntersectsWith(point_yellow.Bounds))
            {
                shape1.Tag = "top";
                point = shape1;
                temp = Array.IndexOf(yellowp, moveicon - 1);
            }
        }

        private void three_player_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

       

    }
}
