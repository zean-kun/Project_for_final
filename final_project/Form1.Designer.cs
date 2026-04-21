namespace final_project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label2 = new Label();
            checkBox1 = new CheckBox();
            txtPassword = new TextBox();
            label1 = new Label();
            txtUsername = new TextBox();
            btnLogin = new Button();
            panel1 = new Panel();
            label3 = new Label();
            btnSignUp = new Button();
            label5 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(349, 221);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 19;
            label4.Text = "Username :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(349, 278);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 17;
            label2.Text = "Password :";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(349, 327);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(108, 19);
            checkBox1.TabIndex = 16;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(349, 296);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(214, 25);
            txtPassword.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(349, 143);
            label1.Name = "label1";
            label1.Size = new Size(105, 37);
            label1.TabIndex = 12;
            label1.Text = "Sign In";
            label1.Click += label1_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(349, 239);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(214, 25);
            txtUsername.TabIndex = 13;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Bisque;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(349, 363);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(127, 34);
            btnLogin.TabIndex = 11;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.coffee_cup_logo_design_premium_coffee_shop_logo_cafe_mug_icon_coffee_illustration_icon_vector;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnSignUp);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(323, 497);
            panel1.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label3.Location = new Point(45, 407);
            label3.Name = "label3";
            label3.Size = new Size(251, 37);
            label3.TabIndex = 21;
            label3.Text = "Create an Account";
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.Bisque;
            btnSignUp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSignUp.Location = new Point(45, 447);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(238, 34);
            btnSignUp.TabIndex = 21;
            btnSignUp.Text = "SIGN UP";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(568, 9);
            label5.Name = "label5";
            label5.Size = new Size(17, 19);
            label5.TabIndex = 21;
            label5.Text = "X";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 493);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(checkBox1);
            Controls.Add(txtPassword);
            Controls.Add(label1);
            Controls.Add(txtUsername);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label2;
        private CheckBox checkBox1;
        private TextBox txtPassword;
        private Label label1;
        private TextBox txtUsername;
        private Button btnLogin;
        private Panel panel1;
        private Button btnSignUp;
        private Label label3;
        private Label label5;
    }
}
