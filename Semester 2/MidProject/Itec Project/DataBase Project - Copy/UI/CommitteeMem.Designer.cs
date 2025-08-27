namespace DataBase_Project
{
    partial class CommitteeMem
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
            Delete = new Button();
            panel3 = new Panel();
            comboBox2 = new ComboBox();
            label21 = new Label();
            NewName = new TextBox();
            NewComId = new TextBox();
            NewId = new TextBox();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            OldName = new TextBox();
            OldComID = new TextBox();
            OldId = new TextBox();
            Update = new Button();
            Check = new Button();
            Add = new Button();
            label12 = new Label();
            Back = new Button();
            label13 = new Label();
            label11 = new Label();
            label5 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            label3 = new Label();
            panel2 = new Panel();
            label22 = new Label();
            label2 = new Label();
            label1 = new Label();
            colorDialog1 = new ColorDialog();
            panel1 = new Panel();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label20 = new Label();
            OldcomboBox1 = new ComboBox();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Delete
            // 
            Delete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Delete.BackColor = Color.DarkGreen;
            Delete.ForeColor = Color.Snow;
            Delete.Location = new Point(880, 820);
            Delete.Name = "Delete";
            Delete.Size = new Size(150, 46);
            Delete.TabIndex = 39;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // panel3
            // 
            panel3.AutoSize = true;
            panel3.Controls.Add(comboBox2);
            panel3.Controls.Add(label21);
            panel3.Controls.Add(NewName);
            panel3.Controls.Add(NewComId);
            panel3.Controls.Add(NewId);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label19);
            panel3.Location = new Point(487, 448);
            panel3.Name = "panel3";
            panel3.Size = new Size(472, 262);
            panel3.TabIndex = 36;
            panel3.Visible = false;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Faculty Advisor", "Student Lead", "Volunteer" });
            comboBox2.Location = new Point(226, 218);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(242, 40);
            comboBox2.TabIndex = 47;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.DarkGreen;
            label21.ForeColor = Color.Snow;
            label21.Location = new Point(17, 218);
            label21.Name = "label21";
            label21.Padding = new Padding(5, 5, 5, 5);
            label21.Size = new Size(161, 42);
            label21.TabIndex = 46;
            label21.Text = "New_Role_ID";
            // 
            // NewName
            // 
            NewName.BackColor = Color.DarkOliveGreen;
            NewName.ForeColor = Color.Snow;
            NewName.Location = new Point(255, 160);
            NewName.Name = "NewName";
            NewName.Size = new Size(200, 39);
            NewName.TabIndex = 24;
            // 
            // NewComId
            // 
            NewComId.BackColor = Color.DarkOliveGreen;
            NewComId.ForeColor = Color.Snow;
            NewComId.Location = new Point(255, 83);
            NewComId.Name = "NewComId";
            NewComId.Size = new Size(200, 39);
            NewComId.TabIndex = 23;
            // 
            // NewId
            // 
            NewId.BackColor = Color.DarkOliveGreen;
            NewId.ForeColor = Color.Snow;
            NewId.Location = new Point(255, 18);
            NewId.Name = "NewId";
            NewId.Size = new Size(200, 39);
            NewId.TabIndex = 22;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.DarkGreen;
            label17.ForeColor = Color.Snow;
            label17.Location = new Point(17, 157);
            label17.Name = "label17";
            label17.Padding = new Padding(5, 5, 5, 5);
            label17.Size = new Size(136, 42);
            label17.TabIndex = 21;
            label17.Text = "NewName";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkGreen;
            label18.ForeColor = Color.Snow;
            label18.Location = new Point(17, 83);
            label18.Name = "label18";
            label18.Padding = new Padding(5, 5, 5, 5);
            label18.Size = new Size(224, 42);
            label18.TabIndex = 20;
            label18.Text = "NewCommittee_ID";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkGreen;
            label19.ForeColor = Color.Snow;
            label19.Location = new Point(17, 15);
            label19.Name = "label19";
            label19.Padding = new Padding(5, 5, 5, 5);
            label19.Size = new Size(148, 42);
            label19.TabIndex = 19;
            label19.Text = "Member_ID";
            // 
            // OldName
            // 
            OldName.BackColor = Color.DarkOliveGreen;
            OldName.ForeColor = Color.Snow;
            OldName.Location = new Point(725, 289);
            OldName.Name = "OldName";
            OldName.Size = new Size(200, 39);
            OldName.TabIndex = 35;
            // 
            // OldComID
            // 
            OldComID.BackColor = Color.DarkOliveGreen;
            OldComID.ForeColor = Color.Snow;
            OldComID.Location = new Point(725, 212);
            OldComID.Name = "OldComID";
            OldComID.Size = new Size(200, 39);
            OldComID.TabIndex = 34;
            // 
            // OldId
            // 
            OldId.BackColor = Color.DarkOliveGreen;
            OldId.ForeColor = Color.Snow;
            OldId.Location = new Point(725, 147);
            OldId.Name = "OldId";
            OldId.Size = new Size(200, 39);
            OldId.TabIndex = 33;
            // 
            // Update
            // 
            Update.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Update.BackColor = Color.DarkGreen;
            Update.ForeColor = Color.Snow;
            Update.Location = new Point(1069, 820);
            Update.Name = "Update";
            Update.Size = new Size(150, 46);
            Update.TabIndex = 38;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Check
            // 
            Check.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Check.BackColor = Color.DarkGreen;
            Check.ForeColor = Color.Snow;
            Check.Location = new Point(1268, 820);
            Check.Name = "Check";
            Check.Size = new Size(150, 46);
            Check.TabIndex = 37;
            Check.Text = "Check";
            Check.UseVisualStyleBackColor = false;
            Check.Click += Check_Click;
            // 
            // Add
            // 
            Add.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Add.BackColor = Color.DarkGreen;
            Add.ForeColor = Color.Snow;
            Add.Location = new Point(680, 820);
            Add.Name = "Add";
            Add.Size = new Size(150, 46);
            Add.TabIndex = 40;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top;
            label12.AutoSize = true;
            label12.BackColor = Color.Black;
            label12.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(516, 0);
            label12.Name = "label12";
            label12.Size = new Size(863, 79);
            label12.TabIndex = 29;
            label12.Text = "ITEC MANAGEMENT SYSTEM";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // Back
            // 
            Back.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Back.BackColor = Color.DarkGreen;
            Back.ForeColor = Color.Snow;
            Back.Location = new Point(1468, 820);
            Back.Name = "Back";
            Back.Size = new Size(150, 46);
            Back.TabIndex = 27;
            Back.Text = "BACK";
            Back.UseVisualStyleBackColor = false;
            Back.Click += Back_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ButtonFace;
            label13.Location = new Point(202, 543);
            label13.Name = "label13";
            label13.Padding = new Padding(40, 10, 40, 10);
            label13.Size = new Size(235, 65);
            label13.TabIndex = 11;
            label13.Text = "Sponsers";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.DarkGreen;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ButtonFace;
            label11.Location = new Point(0, 621);
            label11.Name = "label11";
            label11.Padding = new Padding(40, 10, 40, 10);
            label11.Size = new Size(166, 65);
            label11.TabIndex = 10;
            label11.Text = "Role";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(3, 543);
            label5.Name = "label5";
            label5.Padding = new Padding(40, 10, 40, 10);
            label5.Size = new Size(181, 65);
            label5.TabIndex = 9;
            label5.Text = "Users";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkGreen;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(3, 461);
            label10.Name = "label10";
            label10.Padding = new Padding(40, 10, 40, 10);
            label10.Size = new Size(398, 65);
            label10.TabIndex = 8;
            label10.Text = "Venue Management";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkGreen;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(3, 15);
            label9.Name = "label9";
            label9.Padding = new Padding(40, 10, 40, 10);
            label9.Size = new Size(470, 65);
            label9.TabIndex = 7;
            label9.Text = "Participant Management";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkGreen;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(4, 234);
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
            label7.Location = new Point(3, 165);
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
            label4.Location = new Point(4, 90);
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
            label6.Location = new Point(3, 311);
            label6.Name = "label6";
            label6.Padding = new Padding(40, 10, 40, 10);
            label6.Size = new Size(410, 65);
            label6.TabIndex = 4;
            label6.Text = "Report Management";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(961, 125);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(718, 454);
            dataGridView1.TabIndex = 28;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(0, 385);
            label3.Name = "label3";
            label3.Padding = new Padding(40, 10, 40, 10);
            label3.Size = new Size(437, 65);
            label3.TabIndex = 1;
            label3.Text = "Finanace Management";
            // 
            // panel2
            // 
            panel2.Controls.Add(label22);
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
            panel2.Location = new Point(-5, 82);
            panel2.Name = "panel2";
            panel2.Size = new Size(486, 772);
            panel2.TabIndex = 26;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.DarkGreen;
            label22.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = SystemColors.ButtonFace;
            label22.Location = new Point(4, 707);
            label22.Name = "label22";
            label22.Padding = new Padding(40, 10, 40, 10);
            label22.Size = new Size(415, 65);
            label22.TabIndex = 12;
            label22.Text = "Committee Members";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(-5, 18);
            label2.Name = "label2";
            label2.Padding = new Padding(40, 0, 40, 0);
            label2.Size = new Size(244, 64);
            label2.TabIndex = 24;
            label2.Text = "ADMIN \r\nDASHBOARD";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(686, 65);
            label1.TabIndex = 0;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-338, -157);
            panel1.Name = "panel1";
            panel1.Size = new Size(1442, 76);
            panel1.TabIndex = 25;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkGreen;
            label14.ForeColor = Color.Snow;
            label14.Location = new Point(504, 143);
            label14.Name = "label14";
            label14.Padding = new Padding(5, 5, 5, 5);
            label14.Size = new Size(148, 42);
            label14.TabIndex = 41;
            label14.Text = "Member_ID";
            label14.Click += label14_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.DarkGreen;
            label15.ForeColor = Color.Snow;
            label15.Location = new Point(504, 364);
            label15.Name = "label15";
            label15.Padding = new Padding(5, 5, 5, 5);
            label15.Size = new Size(123, 42);
            label15.TabIndex = 42;
            label15.Text = "Role_ID__";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.DarkGreen;
            label16.ForeColor = Color.Snow;
            label16.Location = new Point(504, 285);
            label16.Name = "label16";
            label16.Padding = new Padding(5, 5, 5, 5);
            label16.Size = new Size(108, 42);
            label16.TabIndex = 43;
            label16.Text = "Name__";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkGreen;
            label20.ForeColor = Color.Snow;
            label20.Location = new Point(504, 212);
            label20.Name = "label20";
            label20.Padding = new Padding(5, 5, 5, 5);
            label20.Size = new Size(176, 42);
            label20.TabIndex = 44;
            label20.Text = "Committee_ID";
            // 
            // OldcomboBox1
            // 
            OldcomboBox1.FormattingEnabled = true;
            OldcomboBox1.Items.AddRange(new object[] { "Faculty Advisor", "Student Lead", "Volunteer" });
            OldcomboBox1.Location = new Point(712, 364);
            OldcomboBox1.Name = "OldcomboBox1";
            OldcomboBox1.Size = new Size(242, 40);
            OldcomboBox1.TabIndex = 45;
            // 
            // CommitteeMem
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(1680, 879);
            Controls.Add(OldcomboBox1);
            Controls.Add(label20);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(Delete);
            Controls.Add(panel3);
            Controls.Add(OldName);
            Controls.Add(OldComID);
            Controls.Add(OldId);
            Controls.Add(Update);
            Controls.Add(Check);
            Controls.Add(Add);
            Controls.Add(label12);
            Controls.Add(Back);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel1);
            ForeColor = Color.Snow;
            Name = "CommitteeMem";
            Text = "CommitteeMem";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Delete;
        private Panel panel3;
        private TextBox NewName;
        private TextBox NewComId;
        private TextBox NewId;
        private Label label17;
        private Label label18;
        private Label label19;
        private TextBox OldName;
        private TextBox OldComID;
        private TextBox OldId;
        private Button Update;
        private Button Check;
        private Button Add;
        private Label label12;
        private Button Back;
        private Label label13;
        private Label label11;
        private Label label5;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label6;
        private DataGridView dataGridView1;
        private Label label3;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private ColorDialog colorDialog1;
        private Panel panel1;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label20;
        private ComboBox comboBox2;
        private Label label21;
        private ComboBox OldcomboBox1;
        private Label label22;
    }
}