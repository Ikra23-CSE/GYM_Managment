namespace Gym_Management
{
    partial class regform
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.signinregbtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.exit = new System.Windows.Forms.Label();
            this.signupregbtn = new System.Windows.Forms.Button();
            this.showpass = new System.Windows.Forms.CheckBox();
            this.passreg = new System.Windows.Forms.TextBox();
            this.usernametextreg = new System.Windows.Forms.TextBox();
            this.Pass = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.Label();
            this.reg = new System.Windows.Forms.Label();
            this.confpass = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.signinregbtn);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(472, 546);
            this.panel1.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(141, 451);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 26);
            this.label1.TabIndex = 8;
            this.label1.Text = "Already Have an Account?";
            // 
            // signinregbtn
            // 
            this.signinregbtn.BackColor = System.Drawing.Color.DarkRed;
            this.signinregbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signinregbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.signinregbtn.Location = new System.Drawing.Point(32, 480);
            this.signinregbtn.Name = "signinregbtn";
            this.signinregbtn.Size = new System.Drawing.Size(418, 41);
            this.signinregbtn.TabIndex = 8;
            this.signinregbtn.Text = "SIGN IN";
            this.signinregbtn.UseVisualStyleBackColor = false;
            this.signinregbtn.Click += new System.EventHandler(this.signinregbtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Gym_Management.Properties.Resources.Gemini_Generated_Image_vtuvznvtuvznvtuv_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(32, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(410, 378);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // exit
            // 
            this.exit.AutoSize = true;
            this.exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.Location = new System.Drawing.Point(976, 9);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(21, 20);
            this.exit.TabIndex = 17;
            this.exit.Text = "X";
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // signupregbtn
            // 
            this.signupregbtn.BackColor = System.Drawing.Color.DarkRed;
            this.signupregbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signupregbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.signupregbtn.Location = new System.Drawing.Point(517, 434);
            this.signupregbtn.Name = "signupregbtn";
            this.signupregbtn.Size = new System.Drawing.Size(145, 54);
            this.signupregbtn.TabIndex = 16;
            this.signupregbtn.Text = "SIGN UP";
            this.signupregbtn.UseVisualStyleBackColor = false;
            this.signupregbtn.Click += new System.EventHandler(this.signupregbtn_Click);
            // 
            // showpass
            // 
            this.showpass.AutoSize = true;
            this.showpass.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showpass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(18)))), ((int)(((byte)(31)))));
            this.showpass.Location = new System.Drawing.Point(517, 388);
            this.showpass.Name = "showpass";
            this.showpass.Size = new System.Drawing.Size(174, 25);
            this.showpass.TabIndex = 15;
            this.showpass.Text = "Show Password";
            this.showpass.UseVisualStyleBackColor = true;
            this.showpass.CheckedChanged += new System.EventHandler(this.showpass_CheckedChanged);
            // 
            // passreg
            // 
            this.passreg.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passreg.Location = new System.Drawing.Point(517, 257);
            this.passreg.Multiline = true;
            this.passreg.Name = "passreg";
            this.passreg.PasswordChar = '*';
            this.passreg.Size = new System.Drawing.Size(446, 38);
            this.passreg.TabIndex = 14;
            this.passreg.TextChanged += new System.EventHandler(this.passreg_TextChanged);
            // 
            // usernametextreg
            // 
            this.usernametextreg.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernametextreg.Location = new System.Drawing.Point(517, 178);
            this.usernametextreg.Multiline = true;
            this.usernametextreg.Name = "usernametextreg";
            this.usernametextreg.Size = new System.Drawing.Size(446, 38);
            this.usernametextreg.TabIndex = 13;
            // 
            // Pass
            // 
            this.Pass.AutoSize = true;
            this.Pass.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(18)))), ((int)(((byte)(31)))));
            this.Pass.Location = new System.Drawing.Point(513, 234);
            this.Pass.Name = "Pass";
            this.Pass.Size = new System.Drawing.Size(128, 21);
            this.Pass.TabIndex = 12;
            this.Pass.Text = "PASSWORD:-";
            // 
            // username
            // 
            this.username.AutoSize = true;
            this.username.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(18)))), ((int)(((byte)(31)))));
            this.username.Location = new System.Drawing.Point(513, 154);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(127, 21);
            this.username.TabIndex = 11;
            this.username.Text = "USERNAME:-";
            // 
            // reg
            // 
            this.reg.AutoSize = true;
            this.reg.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.reg.Location = new System.Drawing.Point(617, 61);
            this.reg.Name = "reg";
            this.reg.Size = new System.Drawing.Size(255, 75);
            this.reg.TabIndex = 10;
            this.reg.Text = "REGISTER";
            // 
            // confpass
            // 
            this.confpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confpass.Location = new System.Drawing.Point(517, 344);
            this.confpass.Multiline = true;
            this.confpass.Name = "confpass";
            this.confpass.PasswordChar = '*';
            this.confpass.Size = new System.Drawing.Size(446, 38);
            this.confpass.TabIndex = 19;
            this.confpass.TextChanged += new System.EventHandler(this.confpass_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(18)))), ((int)(((byte)(31)))));
            this.label2.Location = new System.Drawing.Point(513, 321);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "CONFIRM PASSWORD:-";
            // 
            // regform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1002, 546);
            this.ControlBox = false;
            this.Controls.Add(this.confpass);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.signupregbtn);
            this.Controls.Add(this.showpass);
            this.Controls.Add(this.passreg);
            this.Controls.Add(this.usernametextreg);
            this.Controls.Add(this.Pass);
            this.Controls.Add(this.username);
            this.Controls.Add(this.reg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "regform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button signinregbtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label exit;
        private System.Windows.Forms.Button signupregbtn;
        private System.Windows.Forms.CheckBox showpass;
        private System.Windows.Forms.TextBox passreg;
        private System.Windows.Forms.TextBox usernametextreg;
        private System.Windows.Forms.Label Pass;
        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label reg;
        private System.Windows.Forms.TextBox confpass;
        private System.Windows.Forms.Label label2;
    }
}