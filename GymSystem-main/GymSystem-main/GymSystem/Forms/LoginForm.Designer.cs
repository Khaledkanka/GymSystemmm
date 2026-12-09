namespace GymSystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Email_txt = new TextBox();
            Password_txt = new TextBox();
            Login_btn = new Button();
            Back_btn = new Button();
            label1 = new Label();
            Password_lbl = new Label();
            brandPanel = new Panel();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            brandTagline = new Label();
            brandTitle = new Label();
            accentBar = new Panel();
            headingLbl = new Label();
            subLbl = new Label();
            brandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Email_txt
            // 
            Email_txt.BackColor = Color.White;
            Email_txt.BorderStyle = BorderStyle.FixedSingle;
            Email_txt.Font = new Font("Segoe UI", 11F);
            Email_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Email_txt.Location = new Point(352, 165);
            Email_txt.Margin = new Padding(3, 2, 3, 2);
            Email_txt.Name = "Email_txt";
            Email_txt.Size = new Size(333, 27);
            Email_txt.TabIndex = 0;
            // 
            // Password_txt
            // 
            Password_txt.BackColor = Color.White;
            Password_txt.BorderStyle = BorderStyle.FixedSingle;
            Password_txt.Font = new Font("Segoe UI", 11F);
            Password_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Password_txt.Location = new Point(352, 232);
            Password_txt.Margin = new Padding(3, 2, 3, 2);
            Password_txt.Name = "Password_txt";
            Password_txt.Size = new Size(333, 27);
            Password_txt.TabIndex = 1;
            Password_txt.UseSystemPasswordChar = true;
            // 
            // Login_btn
            // 
            Login_btn.BackColor = Color.FromArgb(255, 183, 3);
            Login_btn.Cursor = Cursors.Hand;
            Login_btn.FlatAppearance.BorderSize = 0;
            Login_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 160, 0);
            Login_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 199, 56);
            Login_btn.FlatStyle = FlatStyle.Flat;
            Login_btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            Login_btn.ForeColor = Color.FromArgb(14, 27, 51);
            Login_btn.Location = new Point(467, 304);
            Login_btn.Margin = new Padding(3, 2, 3, 2);
            Login_btn.Name = "Login_btn";
            Login_btn.Size = new Size(217, 38);
            Login_btn.TabIndex = 3;
            Login_btn.Text = "Login";
            Login_btn.UseVisualStyleBackColor = false;
            Login_btn.Click += Login_btn_Click;
            // 
            // Back_btn
            // 
            Back_btn.BackColor = Color.White;
            Back_btn.Cursor = Cursors.Hand;
            Back_btn.FlatAppearance.BorderColor = Color.FromArgb(14, 27, 51);
            Back_btn.FlatAppearance.BorderSize = 2;
            Back_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 236, 244);
            Back_btn.FlatStyle = FlatStyle.Flat;
            Back_btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            Back_btn.ForeColor = Color.FromArgb(14, 27, 51);
            Back_btn.Location = new Point(352, 304);
            Back_btn.Margin = new Padding(3, 2, 3, 2);
            Back_btn.Name = "Back_btn";
            Back_btn.Size = new Size(105, 38);
            Back_btn.TabIndex = 4;
            Back_btn.Text = "Back";
            Back_btn.UseVisualStyleBackColor = false;
            Back_btn.Click += Back_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(14, 27, 51);
            label1.Location = new Point(352, 142);
            label1.Name = "label1";
            label1.Size = new Size(50, 19);
            label1.TabIndex = 5;
            label1.Text = "E-Mail";
            // 
            // Password_lbl
            // 
            Password_lbl.AutoSize = true;
            Password_lbl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            Password_lbl.ForeColor = Color.FromArgb(14, 27, 51);
            Password_lbl.Location = new Point(352, 210);
            Password_lbl.Name = "Password_lbl";
            Password_lbl.Size = new Size(68, 19);
            Password_lbl.TabIndex = 6;
            Password_lbl.Text = "Password";
            // 
            // brandPanel
            // 
            brandPanel.BackColor = Color.FromArgb(14, 27, 51);
            brandPanel.Controls.Add(iconPictureBox2);
            brandPanel.Controls.Add(brandTagline);
            brandPanel.Controls.Add(brandTitle);
            brandPanel.Controls.Add(accentBar);
            brandPanel.Dock = DockStyle.Left;
            brandPanel.Location = new Point(0, 0);
            brandPanel.Margin = new Padding(3, 2, 3, 2);
            brandPanel.Name = "brandPanel";
            brandPanel.Size = new Size(280, 420);
            brandPanel.TabIndex = 7;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = Color.FromArgb(14, 27, 51);
            iconPictureBox2.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.Dumbbell;
            iconPictureBox2.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 92;
            iconPictureBox2.Location = new Point(12, 12);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(120, 92);
            iconPictureBox2.TabIndex = 5;
            iconPictureBox2.TabStop = false;
            // 
            // brandTagline
            // 
            brandTagline.AutoSize = true;
            brandTagline.BackColor = Color.Transparent;
            brandTagline.Font = new Font("Segoe UI", 11F);
            brandTagline.ForeColor = Color.FromArgb(160, 174, 200);
            brandTagline.Location = new Point(35, 214);
            brandTagline.Name = "brandTagline";
            brandTagline.Size = new Size(147, 20);
            brandTagline.TabIndex = 2;
            brandTagline.Text = "Train. Track. Improve.";
            // 
            // brandTitle
            // 
            brandTitle.AutoSize = true;
            brandTitle.BackColor = Color.Transparent;
            brandTitle.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold);
            brandTitle.ForeColor = Color.White;
            brandTitle.Location = new Point(30, 172);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(217, 47);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Gym System";
            // 
            // accentBar
            // 
            accentBar.BackColor = Color.FromArgb(255, 183, 3);
            accentBar.Location = new Point(35, 158);
            accentBar.Margin = new Padding(3, 2, 3, 2);
            accentBar.Name = "accentBar";
            accentBar.Size = new Size(49, 4);
            accentBar.TabIndex = 0;
            // 
            // headingLbl
            // 
            headingLbl.AutoSize = true;
            headingLbl.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            headingLbl.ForeColor = Color.FromArgb(14, 27, 51);
            headingLbl.Location = new Point(350, 60);
            headingLbl.Name = "headingLbl";
            headingLbl.Size = new Size(194, 37);
            headingLbl.TabIndex = 8;
            headingLbl.Text = "Welcome back";
            // 
            // subLbl
            // 
            subLbl.AutoSize = true;
            subLbl.Font = new Font("Segoe UI", 10.5F);
            subLbl.ForeColor = Color.FromArgb(107, 119, 140);
            subLbl.Location = new Point(352, 94);
            subLbl.Name = "subLbl";
            subLbl.Size = new Size(124, 19);
            subLbl.TabIndex = 9;
            subLbl.Text = "Log in to continue.";
            // 
            // LoginForm
            // 
            AcceptButton = Login_btn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 244, 248);
            CancelButton = Back_btn;
            ClientSize = new Size(752, 420);
            Controls.Add(subLbl);
            Controls.Add(headingLbl);
            Controls.Add(brandPanel);
            Controls.Add(Password_lbl);
            Controls.Add(label1);
            Controls.Add(Back_btn);
            Controls.Add(Login_btn);
            Controls.Add(Password_txt);
            Controls.Add(Email_txt);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            brandPanel.ResumeLayout(false);
            brandPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Email_txt;
        private TextBox Password_txt;
        private Button Login_btn;
        private Button Back_btn;
        private Label label1;
        private Label Password_lbl;
        private Panel brandPanel;
        private Panel accentBar;
        private Label brandTitle;
        private Label brandTagline;
        private Label headingLbl;
        private Label subLbl;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
    }
}
