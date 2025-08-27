namespace DataBase_Project
{
    partial class SignIN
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
            label3 = new Label();
            label4 = new Label();
            EmailBox = new TextBox();
            PasswordBox = new TextBox();
            button1 = new Button();
            button4 = new Button();
            label1 = new Label();
            label2 = new Label();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(34, 196);
            label3.Name = "label3";
            label3.Padding = new Padding(10);
            label3.Size = new Size(148, 70);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkGreen;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Snow;
            label4.Location = new Point(34, 327);
            label4.Name = "label4";
            label4.Padding = new Padding(10);
            label4.Size = new Size(192, 65);
            label4.TabIndex = 3;
            label4.Text = "Password:";
            // 
            // EmailBox
            // 
            EmailBox.BackColor = Color.DarkOliveGreen;
            EmailBox.ForeColor = Color.Snow;
            EmailBox.Location = new Point(514, 188);
            EmailBox.Multiline = true;
            EmailBox.Name = "EmailBox";
            EmailBox.Size = new Size(200, 78);
            EmailBox.TabIndex = 4;
            EmailBox.TextChanged += textBox1_TextChanged;
            // 
            // PasswordBox
            // 
            PasswordBox.BackColor = Color.DarkOliveGreen;
            PasswordBox.ForeColor = Color.Snow;
            PasswordBox.Location = new Point(514, 327);
            PasswordBox.Multiline = true;
            PasswordBox.Name = "PasswordBox";
            PasswordBox.Size = new Size(200, 65);
            PasswordBox.TabIndex = 5;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = Color.DarkGreen;
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(1131, 498);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 6;
            button1.Text = "SIGNIN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkGreen;
            button4.ForeColor = Color.Snow;
            button4.Location = new Point(848, 498);
            button4.Name = "button4";
            button4.Size = new Size(150, 46);
            button4.TabIndex = 19;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(271, 39);
            label1.Name = "label1";
            label1.Size = new Size(863, 79);
            label1.TabIndex = 58;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(34, 446);
            label2.Name = "label2";
            label2.Padding = new Padding(10);
            label2.Size = new Size(207, 65);
            label2.TabIndex = 59;
            label2.Text = "Role_Name";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Faculty", "Student", "Sponsor", "Admin" });
            comboBox1.Location = new Point(514, 453);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 40);
            comboBox1.TabIndex = 60;
            // 
            // SignIN
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(1455, 640);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(button1);
            Controls.Add(PasswordBox);
            Controls.Add(EmailBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "SignIN";
            Text = "SignIN";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private TextBox EmailBox;
        private TextBox PasswordBox;
        private Button button1;
        private Button button4;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
    }
}