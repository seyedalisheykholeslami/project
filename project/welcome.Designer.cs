namespace project
{
    partial class welcome
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(welcome));
            this.continue_game = new Glass.GlassButton();
            this.new_game = new Glass.GlassButton();
            this.one = new Glass.GlassButton();
            this.two = new Glass.GlassButton();
            this.four = new Glass.GlassButton();
            this.three = new Glass.GlassButton();
            this.SuspendLayout();
            // 
            // continue_game
            // 
            this.continue_game.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.continue_game.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.continue_game.ForeColor = System.Drawing.Color.Transparent;
            this.continue_game.GlowColor = System.Drawing.Color.Red;
            this.continue_game.Location = new System.Drawing.Point(12, 12);
            this.continue_game.Name = "continue_game";
            this.continue_game.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.continue_game.ShineColor = System.Drawing.Color.DarkGray;
            this.continue_game.Size = new System.Drawing.Size(110, 51);
            this.continue_game.TabIndex = 0;
            this.continue_game.Text = "ادامه بازی";
            this.continue_game.Click += new System.EventHandler(this.continue_game_Click);
            // 
            // new_game
            // 
            this.new_game.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.new_game.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.new_game.ForeColor = System.Drawing.Color.Transparent;
            this.new_game.GlowColor = System.Drawing.Color.Red;
            this.new_game.Location = new System.Drawing.Point(12, 75);
            this.new_game.Name = "new_game";
            this.new_game.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.new_game.ShineColor = System.Drawing.Color.DarkGray;
            this.new_game.Size = new System.Drawing.Size(110, 51);
            this.new_game.TabIndex = 1;
            this.new_game.Text = "بازی جدید";
            this.new_game.Click += new System.EventHandler(this.new_game_Click);
            // 
            // one
            // 
            this.one.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.one.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.one.ForeColor = System.Drawing.Color.Transparent;
            this.one.GlowColor = System.Drawing.Color.Red;
            this.one.Location = new System.Drawing.Point(12, 12);
            this.one.Name = "one";
            this.one.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.one.ShineColor = System.Drawing.Color.DarkGray;
            this.one.Size = new System.Drawing.Size(110, 38);
            this.one.TabIndex = 5;
            this.one.Text = "تک نفره";
            this.one.Visible = false;
            this.one.Click += new System.EventHandler(this.one_Click);
            // 
            // two
            // 
            this.two.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.two.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.two.ForeColor = System.Drawing.Color.Transparent;
            this.two.GlowColor = System.Drawing.Color.Red;
            this.two.Location = new System.Drawing.Point(12, 57);
            this.two.Name = "two";
            this.two.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.two.ShineColor = System.Drawing.Color.DarkGray;
            this.two.Size = new System.Drawing.Size(110, 38);
            this.two.TabIndex = 6;
            this.two.Text = "دو نفره";
            this.two.Visible = false;
            this.two.Click += new System.EventHandler(this.two_Click);
            // 
            // four
            // 
            this.four.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.four.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.four.ForeColor = System.Drawing.Color.Transparent;
            this.four.GlowColor = System.Drawing.Color.Red;
            this.four.Location = new System.Drawing.Point(12, 145);
            this.four.Name = "four";
            this.four.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.four.ShineColor = System.Drawing.Color.DarkGray;
            this.four.Size = new System.Drawing.Size(110, 38);
            this.four.TabIndex = 7;
            this.four.Text = "چهار نفره";
            this.four.Visible = false;
            this.four.Click += new System.EventHandler(this.four_Click);
            // 
            // three
            // 
            this.three.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.three.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.three.ForeColor = System.Drawing.Color.Transparent;
            this.three.GlowColor = System.Drawing.Color.Red;
            this.three.Location = new System.Drawing.Point(12, 101);
            this.three.Name = "three";
            this.three.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.three.ShineColor = System.Drawing.Color.DarkGray;
            this.three.Size = new System.Drawing.Size(110, 38);
            this.three.TabIndex = 8;
            this.three.Text = "سه نفره";
            this.three.Visible = false;
            this.three.Click += new System.EventHandler(this.three_Click);
            // 
            // welcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(448, 254);
            this.Controls.Add(this.three);
            this.Controls.Add(this.four);
            this.Controls.Add(this.two);
            this.Controls.Add(this.one);
            this.Controls.Add(this.new_game);
            this.Controls.Add(this.continue_game);
            this.Name = "welcome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "welcome";
            this.Load += new System.EventHandler(this.welcome_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Glass.GlassButton continue_game;
        private Glass.GlassButton new_game;
        private Glass.GlassButton one;
        private Glass.GlassButton two;
        private Glass.GlassButton four;
        private Glass.GlassButton three;
    }
}