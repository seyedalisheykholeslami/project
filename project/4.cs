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
using System.IO;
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
        string[] TEMP = new string[16];
        string[] TEMP2 = new string[16];
        public bool one, two, three, four,Continue;
        public welcome handler;
        int temp, temp2, temp3, temp4;
        int[] redp = { 1, 2, 3, 4 };
        int[] bluep = { 1, 2, 3, 4 };
        int[] greenp = { 1, 2, 3, 4 };
        int[] yellowp = { 1, 2, 3, 4 };
        OvalShape Shape,point;
        bool red = true, blue = true, green = true, yellow = true;
        bool r, b, g, y;
        int t , tasred,tasblue,tasgreen,tasyellow,moveicon
            ,icon=1,icon2=1,icon3=1;
        int nred, nblue, ngreen, nyellow;
        Random rnd = new Random();
       
        //                                                                          tas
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
            for (int i = 0; i <16; i++)
            {
                string temp = left[i].ToString();
                File.AppendAllText("X", temp+"\r\n");
            }
            for (int i = 0; i < 16; i++)
            {
                string temp = top[i].ToString();
                File.AppendAllText("Y", temp + "\r\n");
            }
        }
        private void bord_Load(object sender, EventArgs e)
        {
            if (Continue==true)
            {
                
           
            TEMP = File.ReadAllLines("X");
            TEMP2 = File.ReadAllLines("Y");
            for (int i = 0; i < 16; i++)
            {
                left[i] = int.Parse(TEMP[i]);
            }
            for (int i = 0; i < 16; i++)
            {   
                top[i] = int.Parse(TEMP2[i]);
            }
            red_1.Location = new Point(left[0],top[0]);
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
        }
        }
        private void tas_red_Click(object sender, EventArgs e)
        {
            t = 1;
            
            redt.Enabled = true;
        }
        private void tas_blue_Click(object sender, EventArgs e)
        {
            if (two==true||three==true||four==true)
            {
                t = 1;
                bluet.Enabled = true;
            }
        }

        private void tas_green_Click(object sender, EventArgs e)
        {
            if (three == true || four == true)
            {
                t = 1;

                greent.Enabled = true;
            }
        }

        private void tas_yellow_Click(object sender, EventArgs e)
        {
            if (four == true)
            {
                t = 1;
                yellowt.Enabled = true;
            }
        }
        //                                                             tas & move
        private void red_click(object sender, MouseEventArgs e)
        {
            if (one==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasred == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(43, 294);
                    tasred = 0;
                    moveicon = 0;

                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && r == true)
                {

                    movet.Enabled = true;
                }
            }
            else
            {
                OvalShape shape = sender as OvalShape;
                if (tasred == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(43, 294);
                    tasred = 0;
                    moveicon = 0;

                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && r == true)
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
                if (tasblue == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(438, 41);
                    tasblue = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && b == true)
                {

                    movet.Enabled = true;
                }
            }
            else if (four == true || three==true)
            {
                OvalShape shape = sender as OvalShape;
                if (tasblue == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(438, 41);
                    tasblue = 0;
                    moveicon = 0;
                }
               
                Shape = shape;
                if (e.Button == MouseButtons.Left && b == true)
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
                if (tasgreen == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(702, 420);
                    tasgreen = 0;
                    moveicon = 0;
                }
                

                Shape = shape;
                if (e.Button == MouseButtons.Left && g == true)
                {

                    movet.Enabled = true;
                }
            }
            else
            if (four==true)
            {
              OvalShape shape = sender as OvalShape;
              if (tasgreen == 6 && e.Button == MouseButtons.Right)
              {
                  shape.Location = new Point(702,420);
                  tasgreen = 0;
                  moveicon = 0;
              }
             
  
              Shape = shape;
              if (e.Button == MouseButtons.Left && g == true)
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
                if (tasyellow == 6 && e.Button == MouseButtons.Right)
                {
                    shape.Location = new Point(307, 672);
                    tasyellow = 0;
                    moveicon = 0;
                }
                
                Shape = shape;
                if (e.Button == MouseButtons.Left && y == true)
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
                    b = true;
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    if (tasblue != 6 && blue == true)
                    {
                        tas_green.ImageLocation = tasblue + ".jpg";
                        tas_green.Visible = true;
                        tas_blue.Visible = false;
                        t = 1;
                        greent.Enabled = true;
                    }
                    else
                    {
                        if (tasblue == 6)
                        {

                            if (icon == 1)
                            {
                                blue_1.Location = new Point(438, 41);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_1;
                            }
                            else if (icon == 2)
                            {
                                blue_2.Location = new Point(438, 41);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_2;
                            }
                            else if (icon == 3)
                            {
                                blue_3.Location = new Point(438, 41);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_3;
                            }
                            else if (icon == 4)
                            {
                                blue_4.Location = new Point(438, 41);
                                tasblue = 0;
                                moveicon = 0;
                                icon++;
                                Shape = blue_4;
                                
                            }
                            
                            t = 1;
                            bluet.Enabled = true;
                        }
                       
                        if (blue_1.Enabled == true)
                        {
                            Shape = blue_1;
                        }
                        else if (blue_2.Enabled == true)
                        {
                            Shape = blue_2;
                        }
                        else if (blue_3.Enabled == true)
                        {
                            Shape = blue_3;
                        }
                        else if (blue_4.Enabled == true)
                        {
                            Shape = blue_4;
                        }
                        if (b == true)
                        {
                            movet.Enabled = true;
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
                    b = true;
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    if (tasblue != 6 && blue == true)
                    {
                        tas_green.ImageLocation = tasblue + ".jpg";
                        tas_green.Visible = true;
                        tas_blue.Visible = false;
                        t = 1;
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
                    b = true;
                    tas_blue.ImageLocation = tasblue + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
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
                g = true;
                tasgreen = rnd.Next(1, 7);
                moveicon = tasgreen;
                tas_green.ImageLocation = tasgreen + ".jpg";
                bluet.Enabled = false;
                await Task.Delay(500);
                if (tasgreen != 6 && green == true)
                {
                    tas_yellow.ImageLocation = tasgreen + ".jpg";
                    tas_yellow.Visible = true;
                    tas_green.Visible = false;
                    t = 1;
                    yellowt.Enabled = true;
                }
                else
                {
                    if (tasgreen == 6)
                    {
                        if (icon2 == 1)
                        {
                            green_1.Location = new Point(702, 420);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_1;
                        }
                        else if (icon2 == 2)
                        {
                            green_2.Location = new Point(702, 420);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_2;
                        }
                        else if (icon2 == 3)
                        {
                            green_3.Location = new Point(702, 420);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_3;
                        }
                        else if (icon2 == 4)
                        {
                            green_4.Location = new Point(702, 420);
                            tasgreen = 0;
                            moveicon = 0;
                            icon2++;
                            Shape = green_4;
                        }
                        
                        t = 1;
                        greent.Enabled = true;
                    }
                    
                    if (green_1.Enabled == true)
                    {
                        Shape = green_1;
                    }
                    else if (green_2.Enabled == true)
                    {
                        Shape = green_2;
                    }
                    else if (green_3.Enabled == true)
                    {
                        Shape = green_3;
                    }
                    else if (green_4.Enabled == true)
                    {
                        Shape = green_4;
                    }
                    if (g == true)
                    {
                        movet.Enabled = true;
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
                    g = true;
                    tasgreen = rnd.Next(1, 7);
                    moveicon = tasgreen;
                    tas_green.ImageLocation = tasgreen + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
                    if (tasgreen != 6 && green == true)
                    {
                        tas_yellow.ImageLocation = tasgreen + ".jpg";
                        tas_yellow.Visible = true;
                        tas_green.Visible = false;
                        t = 1;
                        yellowt.Enabled = true;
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
                    g = true;
                    tasgreen = rnd.Next(1, 7);
                    moveicon = tasgreen;
                    tas_green.ImageLocation = tasgreen + ".jpg";
                    bluet.Enabled = false;
                    await Task.Delay(500);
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
                        if (tasyellow == 6)
                        {

                            if (icon3 == 1)
                            {
                                yellow_1.Location = new Point(307, 672);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_1;
                            }
                            else if (icon3 == 2)
                            {
                                yellow_2.Location = new Point(307, 672);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_2;
                            }
                            else if (icon3 == 3)
                            {
                                yellow_3.Location = new Point(307, 672);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_3;
                            }
                            else if (icon3 == 4)
                            {
                                yellow_4.Location = new Point(307, 672);
                                tasyellow = 0;
                                moveicon = 0;
                                icon3++;
                                Shape = yellow_4;
                            }
                           
                            t = 1;
                            yellowt.Enabled = true;
                        }
                        
                        if (yellow_1.Enabled == true)
                        {
                            Shape = yellow_1;
                        }
                        else if (yellow_2.Enabled == true)
                        {
                            Shape = yellow_2;
                        }
                        else if (yellow_3.Enabled == true)
                        {
                            Shape = yellow_3;
                        }
                        else if (yellow_4.Enabled == true)
                        {
                            Shape = yellow_4;
                        }
                        if (y == true)
                        {
                            movet.Enabled = true;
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
                    if (point==Shape)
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
                        if ( temp3 > -1)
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
                        if ( temp2 > -1)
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
                        if ( temp4 > -1)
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
                    Shape.Left +=66;
                }
                moveicon--;
            }
            else
            {
                if (Shape.BackColor==red_1.BackColor)
                {
                    if (one==true)
                    {
                        if (tasred != 6 && tasred != 0  && r == true)
                        {
                            tas_red.Visible = false;
                            tas_blue.Visible = true;
                            t = 1;
                            bluet.Enabled = true;
                        }
                    }
                    else
                    {
                        if (tasred != 6 && tasred != 0 && r == true)
                        {
                            tas_red.Visible = false;
                            tas_blue.Visible = true;
                        }
                    }
                }  
                if (Shape.BackColor == blue_1.BackColor )
                {                                                                                             ////////////////////////////////////////////////////////////////////
                    if (one==true)
                    {
                        if (tasblue != 6 && tasblue != 0 && b == true)
                        {
                            tas_blue.Visible = false;
                            tas_green.Visible = true;
                            t = 1;
                            greent.Enabled = true;
                        }
                    }
                    else if (two==true)
                    {
                        if (tasblue != 6 && tasblue != 0 && b == true)
                        {
                            tas_blue.Visible = false;
                            tas_green.Visible = true;
                            t = 1;
                            greent.Enabled = true;

                        }
                    }
                    else if (three==true && four==true)
                    {
                        if (tasblue != 6 && tasblue != 0 && b == true)
                        {
                            tas_blue.Visible = false;
                            tas_green.Visible = true;
                        }
                    }
                }
                else if (Shape.BackColor == green_1.BackColor )
                {
                    if (one==true||two==true)
                    {
                         if (tasgreen != 6 && tasgreen != 0 && g == true)
                      {
                        tas_green.Visible = false;
                      
                        tas_yellow.Visible = true;
                        t = 1;
                        yellowt.Enabled = true;
                      }
                    }
                    else  if (three==true)
                    {
                        if (tasgreen != 6 && tasgreen != 0 && g == true)
                        {
                            tas_green.Visible = false;
                            tas_yellow.Visible = true;
                            t = 1;
                            yellowt.Enabled = true;
                        }
                    }
                    else if (four==true)
                    {
                        if (tasgreen != 6 && tasgreen != 0 && g == true)
                        {
                            tas_green.Visible = false;
                            tas_yellow.Visible = true;
                        }
                    }
                    
                }
                else if (Shape.BackColor == yellow_1.BackColor)
                {
                    if (one==true||two==true||three==true)
                    {
                        if (tasyellow != 6 && tasyellow != 0 && y == true)
                        {
                            tas_yellow.Visible = false;
                            tas_red.Visible = true;

                        }
                    }
                    else if (four==true)
                    {
                        if (tasyellow != 6 && tasyellow != 0 && y == true)
                        {
                            tas_yellow.Visible = false;
                            tas_red.Visible = true;
                        }
                    }
             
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
                temp3 = Array.IndexOf(bluep, moveicon-1);
            }
            if (shape1.BorderColor.Name == "Green" && shape1.Bounds.IntersectsWith(point_green.Bounds))
            {
                shape1.Tag = "left";
                point = shape1;
                temp2 = Array.IndexOf(greenp, moveicon-1);
            }
            if (shape1.BackColor.Name == "Yellow" && shape1.Bounds.IntersectsWith(point_yellow.Bounds))
            {
                shape1.Tag = "top";
                point = shape1;
                temp = Array.IndexOf(yellowp, moveicon-1);
            }
        }

        private void bord_FormClosing(object sender, FormClosingEventArgs e)
        {
            save();
            Application.Exit();
        }

        private void bord_Click(object sender, EventArgs e)
        {
           
        }

       

       
    }
}
