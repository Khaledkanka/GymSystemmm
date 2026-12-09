namespace GymSystem.Forms
{
    partial class Welcome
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
            login_btn = new Button();
            signUp_btn = new Button();
            brandPanel = new Panel();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            brandTagline = new Label();
            brandTitle = new Label();
            accentBar = new Panel();
            headingLbl = new Label();
            subLbl = new Label();
            brandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.FromArgb(255, 183, 3);
            login_btn.Cursor = Cursors.Hand;
            login_btn.FlatAppearance.BorderSize = 0;
            login_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 160, 0);
            login_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 199, 56);
            login_btn.FlatStyle = FlatStyle.Flat;
            login_btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            login_btn.ForeColor = Color.FromArgb(14, 27, 51);
            login_btn.Location = new Point(352, 169);
            login_btn.Margin = new Padding(3, 2, 3, 2);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(280, 39);
            login_btn.TabIndex = 0;
            login_btn.Text = "Login";
            login_btn.UseVisualStyleBackColor = false;
            login_btn.Click += login_btn_Click;
            // 
            // signUp_btn
            // 
            signUp_btn.BackColor = Color.White;
            signUp_btn.Cursor = Cursors.Hand;
            signUp_btn.FlatAppearance.BorderColor = Color.FromArgb(14, 27, 51);
            signUp_btn.FlatAppearance.BorderSize = 2;
            signUp_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 236, 244);
            signUp_btn.FlatStyle = FlatStyle.Flat;
            signUp_btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            signUp_btn.ForeColor = Color.FromArgb(14, 27, 51);
            signUp_btn.Location = new Point(352, 220);
            signUp_btn.Margin = new Padding(3, 2, 3, 2);
            signUp_btn.Name = "signUp_btn";
            signUp_btn.Size = new Size(280, 39);
            signUp_btn.TabIndex = 1;
            signUp_btn.Text = "Sign Up";
            signUp_btn.UseVisualStyleBackColor = false;
            signUp_btn.Click += signUp_btn_Click;
            // 
            // brandPanel
            // 
            brandPanel.BackColor = Color.FromArgb(14, 27, 51);
            brandPanel.Controls.Add(iconPictureBox1);
            brandPanel.Controls.Add(brandTagline);
            brandPanel.Controls.Add(brandTitle);
            brandPanel.Controls.Add(accentBar);
            brandPanel.Dock = DockStyle.Left;
            brandPanel.Location = new Point(0, 0);
            brandPanel.Margin = new Padding(3, 2, 3, 2);
            brandPanel.Name = "brandPanel";
            brandPanel.Size = new Size(298, 338);
            brandPanel.TabIndex = 2;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.FromArgb(14, 27, 51);
            iconPictureBox1.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Dumbbell;
            iconPictureBox1.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 92;
            iconPictureBox1.Location = new Point(3, 0);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(120, 92);
            iconPictureBox1.TabIndex = 5;
            iconPictureBox1.TabStop = false;
            // 
            // brandTagline
            // 
            brandTagline.AutoSize = true;
            brandTagline.BackColor = Color.Transparent;
            brandTagline.Font = new Font("Segoe UI", 11F);
            brandTagline.ForeColor = Color.FromArgb(160, 174, 200);
            brandTagline.Location = new Point(35, 169);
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
            brandTitle.Location = new Point(30, 128);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(217, 47);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Gym System";
            // 
            // accentBar
            // 
            accentBar.BackColor = Color.FromArgb(255, 183, 3);
            accentBar.Location = new Point(35, 112);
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
            headingLbl.Location = new Point(350, 82);
            headingLbl.Name = "headingLbl";
            headingLbl.Size = new Size(130, 37);
            headingLbl.TabIndex = 3;
            headingLbl.Text = "Welcome";
            // 
            // subLbl
            // 
            subLbl.AutoSize = true;
            subLbl.Font = new Font("Segoe UI", 10.5F);
            subLbl.ForeColor = Color.FromArgb(107, 119, 140);
            subLbl.Location = new Point(352, 116);
            subLbl.Name = "subLbl";
            subLbl.Size = new Size(200, 19);
            subLbl.TabIndex = 4;
            subLbl.Text = "Log in or create a new account.";
            // 
            // Welcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 244, 248);
            ClientSize = new Size(700, 338);
            Controls.Add(subLbl);
            Controls.Add(headingLbl);
            Controls.Add(brandPanel);
            Controls.Add(signUp_btn);
            Controls.Add(login_btn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Welcome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gym System";
            brandPanel.ResumeLayout(false);
            brandPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button login_btn;
        private Button signUp_btn;
        private Panel brandPanel;
        private Panel accentBar;
        private Label brandTitle;
        private Label brandTagline;
        private Label headingLbl;
        private Label subLbl;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
    }
}
