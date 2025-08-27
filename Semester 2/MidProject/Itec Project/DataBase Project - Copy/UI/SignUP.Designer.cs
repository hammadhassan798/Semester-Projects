namespace DataBase_Project
{
    partial class SignUP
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
            panel1 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            comboBox1 = new ComboBox();
            UserID = new TextBox();
            label7 = new Label();
            button4 = new Button();
            RegisterBox = new Button();
            EmailBox = new TextBox();
            PasswordBox = new TextBox();
            NameBox = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            colorDialog1 = new ColorDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkOliveGreen;
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = SystemColors.ButtonHighlight;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1036, 78);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(121, 7);
            label2.Name = "label2";
            label2.Size = new Size(754, 71);
            label2.TabIndex = 1;
            label2.Text = "ITEC MANAGEMENT SYSTEM";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Olive;
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(UserID);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(RegisterBox);
            panel2.Controls.Add(EmailBox);
            panel2.Controls.Add(PasswordBox);
            panel2.Controls.Add(NameBox);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(-7, 84);
            panel2.Name = "panel2";
            panel2.Size = new Size(1031, 571);
            panel2.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Faculty", "Student", "Sponsor" });
            comboBox1.Location = new Point(214, 288);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 40);
            comboBox1.TabIndex = 22;
            // 
            // UserID
            // 
            UserID.BackColor = Color.DarkOliveGreen;
            UserID.ForeColor = SystemColors.Window;
            UserID.Location = new Point(214, 101);
            UserID.Name = "UserID";
            UserID.Size = new Size(200, 39);
            UserID.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkGreen;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Snow;
            label7.Location = new Point(14, 93);
            label7.Name = "label7";
            label7.Padding = new Padding(5);
            label7.Size = new Size(132, 47);
            label7.TabIndex = 20;
            label7.Text = "User_ID:";
            // 
            // button4
            // 
            button4.BackColor = Color.DarkGreen;
            button4.ForeColor = Color.Snow;
            button4.Location = new Point(19, 502);
            button4.Name = "button4";
            button4.Size = new Size(150, 46);
            button4.TabIndex = 19;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // RegisterBox
            // 
            RegisterBox.BackColor = Color.DarkGreen;
            RegisterBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegisterBox.ForeColor = Color.Snow;
            RegisterBox.Location = new Point(848, 493);
            RegisterBox.Name = "RegisterBox";
            RegisterBox.Size = new Size(150, 64);
            RegisterBox.TabIndex = 9;
            RegisterBox.Text = "Register";
            RegisterBox.UseVisualStyleBackColor = false;
            RegisterBox.Click += RegisterBox_Click;
            // 
            // EmailBox
            // 
            EmailBox.BackColor = Color.DarkOliveGreen;
            EmailBox.ForeColor = SystemColors.Window;
            EmailBox.Location = new Point(214, 220);
            EmailBox.Name = "EmailBox";
            EmailBox.Size = new Size(200, 39);
            EmailBox.TabIndex = 7;
            // 
            // PasswordBox
            // 
            PasswordBox.BackColor = Color.DarkOliveGreen;
            PasswordBox.ForeColor = SystemColors.Window;
            PasswordBox.Location = new Point(214, 157);
            PasswordBox.Name = "PasswordBox";
            PasswordBox.Size = new Size(200, 39);
            PasswordBox.TabIndex = 6;
            // 
            // NameBox
            // 
            NameBox.BackColor = Color.DarkOliveGreen;
            NameBox.ForeColor = SystemColors.Window;
            NameBox.Location = new Point(214, 41);
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(200, 39);
            NameBox.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Snow;
            label5.Location = new Point(19, 281);
            label5.Name = "label5";
            label5.Padding = new Padding(5);
            label5.Size = new Size(107, 47);
            label5.TabIndex = 4;
            label5.Text = "ROLE: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkGreen;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Snow;
            label4.Location = new Point(19, 220);
            label4.Name = "label4";
            label4.Padding = new Padding(5);
            label4.Size = new Size(104, 47);
            label4.TabIndex = 3;
            label4.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(14, 157);
            label3.Name = "label3";
            label3.Padding = new Padding(5);
            label3.Size = new Size(183, 47);
            label3.TabIndex = 2;
            label3.Text = "PASSWORD:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkGreen;
            label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(19, 33);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(114, 47);
            label1.TabIndex = 0;
            label1.Text = "NAME:";
            // 
            // SignUP
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 667);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "SignUP";
            Text = "SignUP";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private TextBox EmailBox;
        private TextBox PasswordBox;
        private TextBox NameBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label1;
        private Button RegisterBox;
        private Button button4;
        private Label label7;
        private ColorDialog colorDialog1;
        private TextBox UserID;
        private ComboBox comboBox1;
    }
    namespace DataBase_Project
    {
        partial class SignUP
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
                panel1 = new Panel();
                label2 = new Label();
                panel2 = new Panel();
                RoleBox = new TextBox();
                panel3 = new Panel();
                label9 = new Label();
                label8 = new Label();
                UserID = new TextBox();
                label7 = new Label();
                button4 = new Button();
                label6 = new Label();
                RegisterBox = new Button();
                EmailBox = new TextBox();
                PasswordBox = new TextBox();
                NameBox = new TextBox();
                label5 = new Label();
                label4 = new Label();
                label3 = new Label();
                label1 = new Label();
                colorDialog1 = new ColorDialog();
                panel1.SuspendLayout();
                panel2.SuspendLayout();
                panel3.SuspendLayout();
                SuspendLayout();
                // 
                // panel1
                // 
                panel1.BackColor = SystemColors.ControlDark;
                panel1.Controls.Add(label2);
                panel1.Dock = DockStyle.Top;
                panel1.Location = new Point(0, 0);
                panel1.Name = "panel1";
                panel1.Size = new Size(1036, 78);
                panel1.TabIndex = 0;
                // 
                // label2
                // 
                label2.AutoSize = true;
                label2.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label2.Location = new Point(3, 10);
                label2.Name = "label2";
                label2.Size = new Size(754, 71);
                label2.TabIndex = 1;
                label2.Text = "ITEC MANAGEMENT SYSTEM";
                // 
                // panel2
                // 
                panel2.Controls.Add(RoleBox);
                panel2.Controls.Add(panel3);
                panel2.Controls.Add(label8);
                panel2.Controls.Add(UserID);
                panel2.Controls.Add(label7);
                panel2.Controls.Add(button4);
                panel2.Controls.Add(label6);
                panel2.Controls.Add(RegisterBox);
                panel2.Controls.Add(EmailBox);
                panel2.Controls.Add(PasswordBox);
                panel2.Controls.Add(NameBox);
                panel2.Controls.Add(label5);
                panel2.Controls.Add(label4);
                panel2.Controls.Add(label3);
                panel2.Controls.Add(label1);
                panel2.Location = new Point(-7, 84);
                panel2.Name = "panel2";
                panel2.Size = new Size(1031, 571);
                panel2.TabIndex = 1;
                // 
                // RoleBox
                // 
                RoleBox.Location = new Point(214, 253);
                RoleBox.Name = "RoleBox";
                RoleBox.Size = new Size(200, 39);
                RoleBox.TabIndex = 24;
                RoleBox.TextChanged += RoleBox_TextChanged;
                // 
                // panel3
                // 
                panel3.Controls.Add(label9);
                panel3.Location = new Point(631, 87);
                panel3.Name = "panel3";
                panel3.Size = new Size(400, 260);
                panel3.TabIndex = 23;
                // 
                // label9
                // 
                label9.AutoSize = true;
                label9.BackColor = Color.LawnGreen;
                label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label9.Location = new Point(94, 25);
                label9.Name = "label9";
                label9.Padding = new Padding(40, 0, 40, 0);
                label9.Size = new Size(262, 180);
                label9.TabIndex = 1;
                label9.Text = "1.Student\r\n2.Admin\r\n3.Faculty\r\n4.Sponsers";
                // 
                // label8
                // 
                label8.AutoSize = true;
                label8.BackColor = Color.LawnGreen;
                label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label8.Location = new Point(769, 14);
                label8.Name = "label8";
                label8.Padding = new Padding(40, 0, 40, 0);
                label8.Size = new Size(218, 45);
                label8.TabIndex = 22;
                label8.Text = "RoleIDS";
                // 
                // UserID
                // 
                UserID.Location = new Point(214, 112);
                UserID.Name = "UserID";
                UserID.Size = new Size(200, 39);
                UserID.TabIndex = 21;
                UserID.TextChanged += UserID_TextChanged;
                // 
                // label7
                // 
                label7.AutoSize = true;
                label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label7.Location = new Point(12, 112);
                label7.Name = "label7";
                label7.Size = new Size(122, 37);
                label7.TabIndex = 20;
                label7.Text = "User_ID:";
                // 
                // button4
                // 
                button4.BackColor = SystemColors.MenuHighlight;
                button4.Location = new Point(7, 415);
                button4.Name = "button4";
                button4.Size = new Size(150, 46);
                button4.TabIndex = 19;
                button4.Text = "Back";
                button4.UseVisualStyleBackColor = false;
                button4.Click += button4_Click;
                // 
                // label6
                // 
                label6.AutoSize = true;
                label6.BackColor = SystemColors.AppWorkspace;
                label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label6.Location = new Point(3, 0);
                label6.Name = "label6";
                label6.Size = new Size(129, 45);
                label6.TabIndex = 10;
                label6.Text = "SignUP";
                // 
                // RegisterBox
                // 
                RegisterBox.BackColor = Color.LawnGreen;
                RegisterBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
                RegisterBox.Location = new Point(769, 397);
                RegisterBox.Name = "RegisterBox";
                RegisterBox.Size = new Size(150, 64);
                RegisterBox.TabIndex = 9;
                RegisterBox.Text = "Register";
                RegisterBox.UseVisualStyleBackColor = false;
                RegisterBox.Click += button1_Click;
                // 
                // EmailBox
                // 
                EmailBox.Location = new Point(214, 202);
                EmailBox.Name = "EmailBox";
                EmailBox.Size = new Size(200, 39);
                EmailBox.TabIndex = 7;
                EmailBox.TextChanged += EmailBox_TextChanged;
                // 
                // PasswordBox
                // 
                PasswordBox.Location = new Point(214, 157);
                PasswordBox.Name = "PasswordBox";
                PasswordBox.Size = new Size(200, 39);
                PasswordBox.TabIndex = 6;
                PasswordBox.TextChanged += PasswordBox_TextChanged;
                // 
                // NameBox
                // 
                NameBox.Location = new Point(214, 60);
                NameBox.Name = "NameBox";
                NameBox.Size = new Size(200, 39);
                NameBox.TabIndex = 5;
                NameBox.TextChanged += NameBox_TextChanged;
                // 
                // label5
                // 
                label5.AutoSize = true;
                label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label5.Location = new Point(12, 247);
                label5.Name = "label5";
                label5.Size = new Size(97, 37);
                label5.TabIndex = 4;
                label5.Text = "ROLE: ";
                label5.Click += label5_Click;
                // 
                // label4
                // 
                label4.AutoSize = true;
                label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label4.Location = new Point(15, 204);
                label4.Name = "label4";
                label4.Size = new Size(94, 37);
                label4.TabIndex = 3;
                label4.Text = "Email:";
                label4.Click += label4_Click;
                // 
                // label3
                // 
                label3.AutoSize = true;
                label3.FlatStyle = FlatStyle.System;
                label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label3.Location = new Point(15, 157);
                label3.Name = "label3";
                label3.Size = new Size(173, 37);
                label3.TabIndex = 2;
                label3.Text = "PASSWORD:";
                label3.Click += label3_Click;
                // 
                // label1
                // 
                label1.AutoSize = true;
                label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
                label1.Location = new Point(19, 62);
                label1.Name = "label1";
                label1.Size = new Size(104, 37);
                label1.TabIndex = 0;
                label1.Text = "NAME:";
                label1.Click += label1_Click;
                // 
                // SignUP
                // 
                AutoScaleDimensions = new SizeF(13F, 32F);
                AutoScaleMode = AutoScaleMode.Font;
                ClientSize = new Size(1036, 667);
                Controls.Add(panel2);
                Controls.Add(panel1);
                Name = "SignUP";
                Text = "SignUP";
                panel1.ResumeLayout(false);
                panel1.PerformLayout();
                panel2.ResumeLayout(false);
                panel2.PerformLayout();
                panel3.ResumeLayout(false);
                panel3.PerformLayout();
                ResumeLayout(false);
            }

            #endregion

            private Panel panel1;
            private Label label2;
            private Panel panel2;
            private TextBox EmailBox;
            private TextBox PasswordBox;
            private TextBox NameBox;
            private Label label5;
            private Label label4;
            private Label label3;
            private Label label1;
            private Button RegisterBox;
            private Label label6;
            private Button button4;
            private Label label7;
            private ColorDialog colorDialog1;
            private TextBox UserID;
            private Panel panel3;
            private Label label9;
            private Label label8;
            private TextBox RoleBox;
        }
    }
    namespace DataBase_Project
    {
        public partial class SignUP : Form
        {
            public SignUP()
            {
                InitializeComponent();
            }

            private void RoleBox_TextChanged(object sender, EventArgs e)
            {
                // Handle RoleBox text changed event
            }

            private void UserID_TextChanged(object sender, EventArgs e)
            {
                // Handle UserID text changed event
            }

            private void EmailBox_TextChanged(object sender, EventArgs e)
            {
                // Handle EmailBox text changed event
            }

            private void PasswordBox_TextChanged(object sender, EventArgs e)
            {
                // Handle PasswordBox text changed event
            }

            private void NameBox_TextChanged(object sender, EventArgs e)
            {
                // Handle NameBox text changed event
            }

            private void label5_Click(object sender, EventArgs e)
            {
                // Handle label5 click event
            }

            private void label4_Click(object sender, EventArgs e)
            {
                // Handle label4 click event
            }

            private void label3_Click(object sender, EventArgs e)
            {
                // Handle label3 click event
            }

            private void label1_Click(object sender, EventArgs e)
            {
                // Handle label1 click event
            }

            private void button4_Click(object sender, EventArgs e)
            {
                // Handle button4 click event
            }

            private void button1_Click(object sender, EventArgs e)
            {
                // Handle RegisterBox click event
            }
        }
    }
}