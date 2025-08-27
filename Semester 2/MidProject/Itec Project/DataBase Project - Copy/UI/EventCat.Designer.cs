namespace DataBase_Project
{
    partial class EventCat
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
            label13 = new Label();
            label5 = new Label();
            comboBox2 = new ComboBox();
            label18 = new Label();
            label10 = new Label();
            Delete = new Button();
            dataGridView1 = new DataGridView();
            NewId = new TextBox();
            label19 = new Label();
            label11 = new Label();
            panel3 = new Panel();
            Add = new Button();
            colorDialog1 = new ColorDialog();
            label9 = new Label();
            comboBox1 = new ComboBox();
            Oldid = new TextBox();
            label20 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            Check = new Button();
            label12 = new Label();
            Back = new Button();
            label2 = new Label();
            Update = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ButtonFace;
            label13.Location = new Point(228, 574);
            label13.Name = "label13";
            label13.Padding = new Padding(40, 10, 40, 10);
            label13.Size = new Size(235, 65);
            label13.TabIndex = 11;
            label13.Text = "Sponsers";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(29, 574);
            label5.Name = "label5";
            label5.Padding = new Padding(40, 10, 40, 10);
            label5.Size = new Size(181, 65);
            label5.TabIndex = 9;
            label5.Text = "Users";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Competition", "Seminar", "Exhibition", "Non-Tech" });
            comboBox2.Location = new Point(300, 90);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(242, 40);
            comboBox2.TabIndex = 61;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkGreen;
            label18.ForeColor = Color.Snow;
            label18.Location = new Point(1, 86);
            label18.Name = "label18";
            label18.Padding = new Padding(5);
            label18.Size = new Size(248, 42);
            label18.TabIndex = 58;
            label18.Text = "New_Payment_Status";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkGreen;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(29, 492);
            label10.Name = "label10";
            label10.Padding = new Padding(40, 10, 40, 10);
            label10.Size = new Size(398, 65);
            label10.TabIndex = 8;
            label10.Text = "Venue Management";
            // 
            // Delete
            // 
            Delete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Delete.BackColor = Color.DarkGreen;
            Delete.ForeColor = Color.Snow;
            Delete.Location = new Point(880, 722);
            Delete.Name = "Delete";
            Delete.Size = new Size(150, 46);
            Delete.TabIndex = 75;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1104, 182);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(717, 454);
            dataGridView1.TabIndex = 65;
            // 
            // NewId
            // 
            NewId.BackColor = Color.DarkOliveGreen;
            NewId.ForeColor = Color.Snow;
            NewId.Location = new Point(302, 22);
            NewId.Name = "NewId";
            NewId.Size = new Size(200, 39);
            NewId.TabIndex = 22;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkGreen;
            label19.ForeColor = Color.Snow;
            label19.Location = new Point(17, 15);
            label19.Name = "label19";
            label19.Padding = new Padding(5);
            label19.Size = new Size(260, 42);
            label19.TabIndex = 19;
            label19.Text = "NewEventCategory_ID";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.DarkGreen;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ButtonFace;
            label11.Location = new Point(26, 652);
            label11.Name = "label11";
            label11.Padding = new Padding(40, 10, 40, 10);
            label11.Size = new Size(166, 65);
            label11.TabIndex = 10;
            label11.Text = "Role";
            // 
            // panel3
            // 
            panel3.AutoSize = true;
            panel3.Controls.Add(comboBox2);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(NewId);
            panel3.Controls.Add(label19);
            panel3.Location = new Point(509, 387);
            panel3.Name = "panel3";
            panel3.Size = new Size(545, 175);
            panel3.TabIndex = 72;
            panel3.Visible = false;
            // 
            // Add
            // 
            Add.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Add.BackColor = Color.DarkGreen;
            Add.ForeColor = Color.Snow;
            Add.Location = new Point(675, 722);
            Add.Name = "Add";
            Add.Size = new Size(150, 46);
            Add.TabIndex = 76;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkGreen;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(26, 41);
            label9.Name = "label9";
            label9.Padding = new Padding(40, 10, 40, 10);
            label9.Size = new Size(470, 65);
            label9.TabIndex = 7;
            label9.Text = "Participant Management";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Competition", "Seminar", "Exhibition", "Non-Tech" });
            comboBox1.Location = new Point(809, 240);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 40);
            comboBox1.TabIndex = 80;
            // 
            // Oldid
            // 
            Oldid.BackColor = Color.DarkOliveGreen;
            Oldid.ForeColor = Color.Snow;
            Oldid.Location = new Point(809, 154);
            Oldid.Name = "Oldid";
            Oldid.Size = new Size(200, 39);
            Oldid.TabIndex = 79;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkGreen;
            label20.ForeColor = Color.Snow;
            label20.Location = new Point(509, 151);
            label20.Name = "label20";
            label20.Padding = new Padding(5);
            label20.Size = new Size(199, 42);
            label20.TabIndex = 78;
            label20.Text = "EventCategoryId";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkGreen;
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(509, 240);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(147, 42);
            label1.TabIndex = 77;
            label1.Text = "EventName";
            // 
            // panel2
            // 
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(17, 110);
            panel2.Name = "panel2";
            panel2.Size = new Size(486, 713);
            panel2.TabIndex = 63;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkGreen;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(30, 265);
            label8.Name = "label8";
            label8.Padding = new Padding(40, 10, 40, 10);
            label8.Size = new Size(389, 65);
            label8.TabIndex = 6;
            label8.Text = "Event Management";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkGreen;
            label7.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(29, 196);
            label7.Name = "label7";
            label7.Padding = new Padding(40, 10, 40, 10);
            label7.Size = new Size(414, 60);
            label7.TabIndex = 5;
            label7.Text = "Comittee Management";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkGreen;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(30, 120);
            label4.Name = "label4";
            label4.Padding = new Padding(40, 10, 40, 10);
            label4.Size = new Size(413, 65);
            label4.TabIndex = 2;
            label4.Text = "Edition Management";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkGreen;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(29, 342);
            label6.Name = "label6";
            label6.Padding = new Padding(40, 10, 40, 10);
            label6.Size = new Size(410, 65);
            label6.TabIndex = 4;
            label6.Text = "Report Management";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(26, 416);
            label3.Name = "label3";
            label3.Padding = new Padding(40, 10, 40, 10);
            label3.Size = new Size(437, 65);
            label3.TabIndex = 1;
            label3.Text = "Finanace Management";
            // 
            // Check
            // 
            Check.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Check.BackColor = Color.DarkGreen;
            Check.ForeColor = Color.Snow;
            Check.Location = new Point(1284, 722);
            Check.Name = "Check";
            Check.Size = new Size(150, 46);
            Check.TabIndex = 73;
            Check.Text = "Check";
            Check.UseVisualStyleBackColor = false;
            Check.Click += Check_Click;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top;
            label12.AutoSize = true;
            label12.BackColor = Color.Black;
            label12.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(439, 9);
            label12.Name = "label12";
            label12.Size = new Size(863, 79);
            label12.TabIndex = 66;
            label12.Text = "ITEC MANAGEMENT SYSTEM";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // Back
            // 
            Back.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Back.BackColor = Color.DarkGreen;
            Back.ForeColor = Color.Snow;
            Back.Location = new Point(1476, 722);
            Back.Name = "Back";
            Back.Size = new Size(150, 46);
            Back.TabIndex = 64;
            Back.Text = "BACK";
            Back.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(17, 24);
            label2.Name = "label2";
            label2.Padding = new Padding(40, 0, 40, 0);
            label2.Size = new Size(244, 64);
            label2.TabIndex = 62;
            label2.Text = "ADMIN \r\nDASHBOARD";
            // 
            // Update
            // 
            Update.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Update.BackColor = Color.DarkGreen;
            Update.ForeColor = Color.Snow;
            Update.Location = new Point(1083, 722);
            Update.Name = "Update";
            Update.Size = new Size(150, 46);
            Update.TabIndex = 74;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // EventCat
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(1685, 1021);
            Controls.Add(Delete);
            Controls.Add(dataGridView1);
            Controls.Add(panel3);
            Controls.Add(Add);
            Controls.Add(comboBox1);
            Controls.Add(Oldid);
            Controls.Add(label20);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(Check);
            Controls.Add(label12);
            Controls.Add(Back);
            Controls.Add(label2);
            Controls.Add(Update);
            Name = "EventCat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EventCat";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label13;
        private Label label5;
        private ComboBox comboBox2;
        private Label label18;
        private Label label10;
        private Button Delete;
        private DataGridView dataGridView1;
        private TextBox NewId;
        private Label label19;
        private Label label11;
        private Panel panel3;
        private Button Add;
        private ColorDialog colorDialog1;
        private Label label9;
        private ComboBox comboBox1;
        private TextBox Oldid;
        private Label label20;
        private Label label1;
        private Panel panel2;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label label3;
        private Button Check;
        private Label label12;
        private Button Back;
        private Label label2;
        private Button Update;
    }
}