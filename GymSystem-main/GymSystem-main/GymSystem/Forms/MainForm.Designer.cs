namespace GymSystem.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            brandPanel = new Panel();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            brandTagline = new Label();
            brandTitle = new Label();
            accentBar = new Panel();
            subLbl = new Label();
            login_btn = new Button();
            button1 = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            Email_txt = new TextBox();
            textBox1 = new TextBox();
            button2 = new Button();
            notifyIcon1 = new NotifyIcon(components);
            iconToolStripButton1 = new FontAwesome.Sharp.IconToolStripButton();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox3 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox5 = new FontAwesome.Sharp.IconPictureBox();
            label1 = new Label();
            brandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox5).BeginInit();
            SuspendLayout();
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
            brandPanel.Size = new Size(228, 450);
            brandPanel.TabIndex = 1;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.FromArgb(14, 27, 51);
            iconPictureBox1.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Dumbbell;
            iconPictureBox1.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 112;
            iconPictureBox1.Location = new Point(3, 12);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(148, 112);
            iconPictureBox1.TabIndex = 6;
            iconPictureBox1.TabStop = false;
            // 
            // brandTagline
            // 
            brandTagline.AutoSize = true;
            brandTagline.BackColor = Color.Transparent;
            brandTagline.Font = new Font("Segoe UI", 10F);
            brandTagline.ForeColor = Color.FromArgb(160, 174, 200);
            brandTagline.Location = new Point(26, 214);
            brandTagline.Name = "brandTagline";
            brandTagline.Size = new Size(137, 19);
            brandTagline.TabIndex = 2;
            brandTagline.Text = "Train. Track. Improve.";
            // 
            // brandTitle
            // 
            brandTitle.AutoSize = true;
            brandTitle.BackColor = Color.Transparent;
            brandTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            brandTitle.ForeColor = Color.White;
            brandTitle.Location = new Point(12, 177);
            brandTitle.Name = "brandTitle";
            brandTitle.Size = new Size(169, 37);
            brandTitle.TabIndex = 1;
            brandTitle.Text = "Gym System";
            // 
            // accentBar
            // 
            accentBar.BackColor = Color.FromArgb(255, 183, 3);
            accentBar.Location = new Point(26, 171);
            accentBar.Margin = new Padding(3, 2, 3, 2);
            accentBar.Name = "accentBar";
            accentBar.Size = new Size(42, 4);
            accentBar.TabIndex = 0;
            // 
            // subLbl
            // 
            subLbl.AutoSize = true;
            subLbl.Font = new Font("Segoe UI", 10.5F);
            subLbl.ForeColor = Color.FromArgb(107, 119, 140);
            subLbl.Location = new Point(412, 411);
            subLbl.Name = "subLbl";
            subLbl.Size = new Size(212, 19);
            subLbl.TabIndex = 2;
            subLbl.Text = "Good to see you at the gym ^_^";
            subLbl.Click += subLbl_Click;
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
            login_btn.Location = new Point(429, 145);
            login_btn.Margin = new Padding(3, 2, 3, 2);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(150, 27);
            login_btn.TabIndex = 3;
            login_btn.Text = "Info";
            login_btn.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 183, 3);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 160, 0);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 199, 56);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(14, 27, 51);
            button1.Location = new Point(335, 343);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(333, 44);
            button1.TabIndex = 4;
            button1.Text = "Show All";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Email_txt
            // 
            Email_txt.BackColor = Color.White;
            Email_txt.BorderStyle = BorderStyle.FixedSingle;
            Email_txt.Font = new Font("Segoe UI", 11F);
            Email_txt.ForeColor = Color.FromArgb(14, 27, 51);
            Email_txt.Location = new Point(335, 114);
            Email_txt.Margin = new Padding(3, 2, 3, 2);
            Email_txt.Name = "Email_txt";
            Email_txt.PlaceholderText = "Enter member ID";
            Email_txt.Size = new Size(333, 27);
            Email_txt.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.FromArgb(14, 27, 51);
            textBox1.Location = new Point(335, 233);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter member ID";
            textBox1.Size = new Size(333, 27);
            textBox1.TabIndex = 7;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 183, 3);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 160, 0);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 199, 56);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(14, 27, 51);
            button2.Location = new Point(429, 264);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(150, 27);
            button2.TabIndex = 8;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // iconToolStripButton1
            // 
            iconToolStripButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            iconToolStripButton1.IconColor = Color.Black;
            iconToolStripButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButton1.Name = "iconToolStripButton1";
            iconToolStripButton1.Size = new Size(23, 23);
            iconToolStripButton1.Text = "iconToolStripButton1";
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = Color.FromArgb(241, 244, 248);
            iconPictureBox2.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            iconPictureBox2.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 53;
            iconPictureBox2.Location = new Point(698, 102);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(80, 53);
            iconPictureBox2.TabIndex = 5;
            iconPictureBox2.TabStop = false;
            // 
            // iconPictureBox3
            // 
            iconPictureBox3.BackColor = Color.FromArgb(241, 244, 248);
            iconPictureBox3.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox3.IconChar = FontAwesome.Sharp.IconChar.UserMinus;
            iconPictureBox3.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox3.IconSize = 53;
            iconPictureBox3.Location = new Point(698, 214);
            iconPictureBox3.Name = "iconPictureBox3";
            iconPictureBox3.Size = new Size(80, 53);
            iconPictureBox3.TabIndex = 9;
            iconPictureBox3.TabStop = false;
            // 
            // iconPictureBox5
            // 
            iconPictureBox5.BackColor = Color.FromArgb(241, 244, 248);
            iconPictureBox5.ForeColor = Color.FromArgb(255, 183, 3);
            iconPictureBox5.IconChar = FontAwesome.Sharp.IconChar.Users;
            iconPictureBox5.IconColor = Color.FromArgb(255, 183, 3);
            iconPictureBox5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox5.IconSize = 53;
            iconPictureBox5.Location = new Point(698, 334);
            iconPictureBox5.Name = "iconPictureBox5";
            iconPictureBox5.Size = new Size(80, 53);
            iconPictureBox5.TabIndex = 11;
            iconPictureBox5.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(241, 244, 248);
            label1.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(429, 24);
            label1.Name = "label1";
            label1.Size = new Size(195, 37);
            label1.TabIndex = 12;
            label1.Text = "Gym's DataSet";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 244, 248);
            ClientSize = new Size(875, 450);
            Controls.Add(label1);
            Controls.Add(iconPictureBox5);
            Controls.Add(iconPictureBox3);
            Controls.Add(iconPictureBox2);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(Email_txt);
            Controls.Add(button1);
            Controls.Add(login_btn);
            Controls.Add(subLbl);
            Controls.Add(brandPanel);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gym System";
            Load += MainForm_Load;
            brandPanel.ResumeLayout(false);
            brandPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel brandPanel;
        private Label subLbl;
        private Button login_btn;
        private Label Welcome_label;
        private Button button1;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox Email_txt;
        private TextBox textBox1;
        private Button button2;
        private NotifyIcon notifyIcon1;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButton1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox3;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox5;
        private Label brandTagline;
        private Label brandTitle;
        private Panel accentBar;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private Label label1;
    }
}
