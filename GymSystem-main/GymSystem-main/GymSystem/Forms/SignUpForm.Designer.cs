namespace GymSystem.Forms
{
    partial class SignUpForm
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
            FirstName_txt = new TextBox();
            LastName_txt = new TextBox();
            Email_txt = new TextBox();
            Password_txt = new TextBox();
            Phone_txt = new TextBox();
            DateOfBirth = new DateTimePicker();
            Street_txt = new TextBox();
            City_txt = new TextBox();
            CreateAccount_btn = new Button();
            Back_btn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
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
            // FirstName_txt
            // 
            FirstName_txt.BackColor = Color.White;
            FirstName_txt.BorderStyle = BorderStyle.FixedSingle;
            FirstName_txt.Font = new Font("Segoe UI", 11F);
            FirstName_txt.ForeColor = Color.FromArgb(14, 27, 51);
            FirstName_txt.Location = new Point(298, 104);
            FirstName_txt.Margin = new Padding(3, 2, 3, 2);
            FirstName_txt.Name = "FirstName_txt";
            FirstName_txt.Size = new Size(210, 27);
            FirstName_txt.TabIndex = 0;
            // 
            // LastName_txt
            // 
            LastName_txt.BackColor = Color.White;
            LastName_txt.BorderStyle = BorderStyle.FixedSingle;
            LastName_txt.Font = new Font("Segoe UI", 11F);
            LastName_txt.ForeColor = Color.FromArgb(14, 27, 51);
            LastName_txt.Location = new Point(534, 104);
            LastName_txt.Margin = new Padding(3, 2, 3, 2);
            LastName_txt.Name = "LastName_txt";
            LastName_txt.Size = new Size(210, 27);
            LastName_txt.TabIndex = 1;
            // 
            // Email_txt
            // 
            Email_txt.BackColor = Color.White;
            Email_txt.BorderStyle = BorderStyle.FixedSingle;
            Email_txt.Font = new Font("Segoe UI", 11F);
            Email_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Email_txt.Location = new Point(298, 169);
            Email_txt.Margin = new Padding(3, 2, 3, 2);
            Email_txt.Name = "Email_txt";
            Email_txt.Size = new Size(210, 27);
            Email_txt.TabIndex = 2;
            // 
            // Password_txt
            // 
            Password_txt.BackColor = Color.White;
            Password_txt.BorderStyle = BorderStyle.FixedSingle;
            Password_txt.Font = new Font("Segoe UI", 11F);
            Password_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Password_txt.Location = new Point(534, 169);
            Password_txt.Margin = new Padding(3, 2, 3, 2);
            Password_txt.Name = "Password_txt";
            Password_txt.Size = new Size(210, 27);
            Password_txt.TabIndex = 3;
            Password_txt.UseSystemPasswordChar = true;
            // 
            // Phone_txt
            // 
            Phone_txt.BackColor = Color.White;
            Phone_txt.BorderStyle = BorderStyle.FixedSingle;
            Phone_txt.Font = new Font("Segoe UI", 11F);
            Phone_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Phone_txt.Location = new Point(298, 233);
            Phone_txt.Margin = new Padding(3, 2, 3, 2);
            Phone_txt.Name = "Phone_txt";
            Phone_txt.Size = new Size(210, 27);
            Phone_txt.TabIndex = 4;
            // 
            // DateOfBirth
            // 
            DateOfBirth.CalendarMonthBackground = Color.White;
            DateOfBirth.CalendarTitleBackColor = Color.FromArgb(14, 27, 51);
            DateOfBirth.CalendarTitleForeColor = Color.White;
            DateOfBirth.Font = new Font("Segoe UI", 11F);
            DateOfBirth.Format = DateTimePickerFormat.Short;
            DateOfBirth.Location = new Point(534, 233);
            DateOfBirth.Margin = new Padding(3, 2, 3, 2);
            DateOfBirth.Name = "DateOfBirth";
            DateOfBirth.RightToLeft = RightToLeft.No;
            DateOfBirth.Size = new Size(210, 27);
            DateOfBirth.TabIndex = 5;
            // 
            // Street_txt
            // 
            Street_txt.BackColor = Color.White;
            Street_txt.BorderStyle = BorderStyle.FixedSingle;
            Street_txt.Font = new Font("Segoe UI", 11F);
            Street_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Street_txt.Location = new Point(298, 298);
            Street_txt.Margin = new Padding(3, 2, 3, 2);
            Street_txt.Name = "Street_txt";
            Street_txt.Size = new Size(210, 27);
            Street_txt.TabIndex = 6;
            // 
            // City_txt
            // 
            City_txt.BackColor = Color.White;
            City_txt.BorderStyle = BorderStyle.FixedSingle;
            City_txt.Font = new Font("Segoe UI", 11F);
            City_txt.ForeColor = Color.FromArgb(14, 27, 51);
            City_txt.Location = new Point(534, 298);
            City_txt.Margin = new Padding(3, 2, 3, 2);
            City_txt.Name = "City_txt";
            City_txt.Size = new Size(210, 27);
            City_txt.TabIndex = 7;
            // 
            // CreateAccount_btn
            // 
            CreateAccount_btn.BackColor = Color.FromArgb(255, 183, 3);
            CreateAccount_btn.Cursor = Cursors.Hand;
            CreateAccount_btn.FlatAppearance.BorderSize = 0;
            CreateAccount_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 160, 0);
            CreateAccount_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 199, 56);
            CreateAccount_btn.FlatStyle = FlatStyle.Flat;
            CreateAccount_btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            CreateAccount_btn.ForeColor = Color.FromArgb(14, 27, 51);
            CreateAccount_btn.Location = new Point(413, 352);
            CreateAccount_btn.Margin = new Padding(3, 2, 3, 2);
            CreateAccount_btn.Name = "CreateAccount_btn";
            CreateAccount_btn.Size = new Size(331, 38);
            CreateAccount_btn.TabIndex = 8;
            CreateAccount_btn.Text = "Sign Up";
            CreateAccount_btn.UseVisualStyleBackColor = false;
            CreateAccount_btn.Click += CreateAccount_btn_Click;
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
            Back_btn.Location = new Point(298, 352);
            Back_btn.Margin = new Padding(3, 2, 3, 2);
            Back_btn.Name = "Back_btn";
            Back_btn.Size = new Size(105, 38);
            Back_btn.TabIndex = 9;
            Back_btn.Text = "Back";
            Back_btn.UseVisualStyleBackColor = false;
            Back_btn.Click += Back_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(14, 27, 51);
            label1.Location = new Point(298, 82);
            label1.Name = "label1";
            label1.Size = new Size(77, 19);
            label1.TabIndex = 10;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(14, 27, 51);
            label2.Location = new Point(534, 82);
            label2.Name = "label2";
            label2.Size = new Size(75, 19);
            label2.TabIndex = 11;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(14, 27, 51);
            label3.Location = new Point(298, 147);
            label3.Name = "label3";
            label3.Size = new Size(50, 19);
            label3.TabIndex = 12;
            label3.Text = "E-Mail";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(14, 27, 51);
            label4.Location = new Point(534, 147);
            label4.Name = "label4";
            label4.Size = new Size(68, 19);
            label4.TabIndex = 13;
            label4.Text = "Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(14, 27, 51);
            label5.Location = new Point(298, 212);
            label5.Name = "label5";
            label5.Size = new Size(103, 19);
            label5.TabIndex = 14;
            label5.Text = "Phone Number";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(14, 27, 51);
            label6.Location = new Point(534, 212);
            label6.Name = "label6";
            label6.Size = new Size(89, 19);
            label6.TabIndex = 15;
            label6.Text = "Date of Birth";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(14, 27, 51);
            label7.Location = new Point(298, 276);
            label7.Name = "label7";
            label7.Size = new Size(46, 19);
            label7.TabIndex = 16;
            label7.Text = "Street";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(14, 27, 51);
            label8.Location = new Point(534, 276);
            label8.Name = "label8";
            label8.Size = new Size(34, 19);
            label8.TabIndex = 17;
            label8.Text = "City";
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
            brandPanel.Size = new Size(254, 420);
            brandPanel.TabIndex = 18;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.FromArgb(14, 27, 51);
            iconPictureBox1.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Dumbbell;
            iconPictureBox1.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 92;
            iconPictureBox1.Location = new Point(12, 18);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(120, 92);
            iconPictureBox1.TabIndex = 4;
            iconPictureBox1.TabStop = false;
            iconPictureBox1.Click += iconPictureBox1_Click;
            // 
            // brandTagline
            // 
            brandTagline.AutoSize = true;
            brandTagline.BackColor = Color.Transparent;
            brandTagline.Font = new Font("Segoe UI", 11F);
            brandTagline.ForeColor = Color.FromArgb(160, 174, 200);
            brandTagline.Location = new Point(30, 214);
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
            brandTitle.Location = new Point(24, 172);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(217, 47);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Gym System";
            // 
            // accentBar
            // 
            accentBar.BackColor = Color.FromArgb(255, 183, 3);
            accentBar.Location = new Point(30, 158);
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
            headingLbl.Location = new Point(296, 18);
            headingLbl.Name = "headingLbl";
            headingLbl.Size = new Size(264, 37);
            headingLbl.TabIndex = 19;
            headingLbl.Text = "Create your account";
            // 
            // subLbl
            // 
            subLbl.AutoSize = true;
            subLbl.Font = new Font("Segoe UI", 10.5F);
            subLbl.ForeColor = Color.FromArgb(107, 119, 140);
            subLbl.Location = new Point(298, 50);
            subLbl.Name = "subLbl";
            subLbl.Size = new Size(216, 19);
            subLbl.TabIndex = 20;
            subLbl.Text = "Fill in your details to join the gym.";
            // 
            // SignUpForm
            // 
            AcceptButton = CreateAccount_btn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 244, 248);
            CancelButton = Back_btn;
            ClientSize = new Size(788, 420);
            Controls.Add(subLbl);
            Controls.Add(headingLbl);
            Controls.Add(brandPanel);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Back_btn);
            Controls.Add(CreateAccount_btn);
            Controls.Add(City_txt);
            Controls.Add(Street_txt);
            Controls.Add(DateOfBirth);
            Controls.Add(Phone_txt);
            Controls.Add(Password_txt);
            Controls.Add(Email_txt);
            Controls.Add(LastName_txt);
            Controls.Add(FirstName_txt);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign Up";
            brandPanel.ResumeLayout(false);
            brandPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox FirstName_txt;
        private TextBox LastName_txt;
        private TextBox Email_txt;
        private TextBox Password_txt;
        private TextBox Phone_txt;
        private DateTimePicker DateOfBirth;
        private TextBox Street_txt;
        private TextBox City_txt;
        private Button CreateAccount_btn;
        private Button Back_btn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Panel brandPanel;
        private Panel accentBar;
        private Label brandTitle;
        private Label brandTagline;
        private Label headingLbl;
        private Label subLbl;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
    }
}
