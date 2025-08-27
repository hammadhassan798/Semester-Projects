namespace DataBase_Project
{
    partial class Role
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            OldID = new TextBox();
            OldName = new TextBox();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            dataGridView1 = new DataGridView();
            UpdatePanel = new Panel();
            NewName = new TextBox();
            NewID = new TextBox();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            label1 = new Label();
            label2 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            UpdatePanel.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Location = new Point(12, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.DarkGreen;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(577, 120);
            label12.Name = "label12";
            label12.Padding = new Padding(10);
            label12.Size = new Size(276, 52);
            label12.TabIndex = 22;
            label12.Text = "ADMIN DASHBOARD";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(513, 211);
            label13.Name = "label13";
            label13.Padding = new Padding(40, 0, 40, 0);
            label13.Size = new Size(194, 37);
            label13.TabIndex = 23;
            label13.Text = "Role_ID";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkGreen;
            label14.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(513, 292);
            label14.Name = "label14";
            label14.Padding = new Padding(40, 0, 40, 0);
            label14.Size = new Size(241, 37);
            label14.TabIndex = 24;
            label14.Text = "Role_Name";
            // 
            // OldID
            // 
            OldID.BackColor = Color.DarkOliveGreen;
            OldID.ForeColor = Color.Snow;
            OldID.Location = new Point(878, 209);
            OldID.Name = "OldID";
            OldID.Size = new Size(200, 39);
            OldID.TabIndex = 25;
            // 
            // OldName
            // 
            OldName.BackColor = Color.DarkOliveGreen;
            OldName.ForeColor = Color.Snow;
            OldName.Location = new Point(878, 293);
            OldName.Name = "OldName";
            OldName.Size = new Size(200, 39);
            OldName.TabIndex = 26;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.DarkGreen;
            label15.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(517, 656);
            label15.Name = "label15";
            label15.Padding = new Padding(40, 0, 40, 0);
            label15.Size = new Size(150, 37);
            label15.TabIndex = 27;
            label15.Text = "Add";
            label15.Click += label15_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.DarkGreen;
            label16.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(707, 656);
            label16.Name = "label16";
            label16.Padding = new Padding(40, 0, 40, 0);
            label16.Size = new Size(181, 37);
            label16.TabIndex = 28;
            label16.Text = "Delete";
            label16.Click += label16_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.DarkGreen;
            label17.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(942, 662);
            label17.Name = "label17";
            label17.Padding = new Padding(40, 0, 40, 0);
            label17.Size = new Size(192, 37);
            label17.TabIndex = 29;
            label17.Text = "Update";
            label17.Click += label17_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkGreen;
            label18.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = SystemColors.ButtonFace;
            label18.Location = new Point(1454, 664);
            label18.Name = "label18";
            label18.Padding = new Padding(40, 0, 40, 0);
            label18.Size = new Size(185, 45);
            label18.TabIndex = 30;
            label18.Text = "BACK";
            label18.Click += label18_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1113, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(480, 300);
            dataGridView1.TabIndex = 31;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // UpdatePanel
            // 
            UpdatePanel.AutoSize = true;
            UpdatePanel.Controls.Add(NewName);
            UpdatePanel.Controls.Add(NewID);
            UpdatePanel.Controls.Add(label19);
            UpdatePanel.Controls.Add(label20);
            UpdatePanel.Location = new Point(513, 381);
            UpdatePanel.Name = "UpdatePanel";
            UpdatePanel.Size = new Size(604, 200);
            UpdatePanel.TabIndex = 32;
            UpdatePanel.Visible = false;
            // 
            // NewName
            // 
            NewName.BackColor = Color.DarkOliveGreen;
            NewName.ForeColor = Color.Snow;
            NewName.Location = new Point(365, 101);
            NewName.Name = "NewName";
            NewName.Size = new Size(200, 39);
            NewName.TabIndex = 30;
            // 
            // NewID
            // 
            NewID.BackColor = Color.DarkOliveGreen;
            NewID.ForeColor = Color.Snow;
            NewID.Location = new Point(365, 22);
            NewID.Name = "NewID";
            NewID.Size = new Size(200, 39);
            NewID.TabIndex = 29;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkGreen;
            label19.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(4, 103);
            label19.Name = "label19";
            label19.Padding = new Padding(40, 0, 40, 0);
            label19.Size = new Size(310, 37);
            label19.TabIndex = 28;
            label19.Text = "New_Role_Name";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkGreen;
            label20.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(4, 22);
            label20.Name = "label20";
            label20.Padding = new Padding(40, 0, 40, 0);
            label20.Size = new Size(263, 37);
            label20.TabIndex = 27;
            label20.Text = "New_Role_ID";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.DarkGreen;
            label21.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = SystemColors.ButtonFace;
            label21.Location = new Point(1221, 662);
            label21.Name = "label21";
            label21.Padding = new Padding(40, 0, 40, 0);
            label21.Size = new Size(189, 45);
            label21.TabIndex = 33;
            label21.Text = "Check";
            label21.Click += label21_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(355, 9);
            label1.Name = "label1";
            label1.Size = new Size(863, 79);
            label1.TabIndex = 57;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(12, 14);
            label2.Name = "label2";
            label2.Padding = new Padding(5);
            label2.Size = new Size(174, 74);
            label2.TabIndex = 72;
            label2.Text = "ADMIN \r\nDASHBOARD";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkGreen;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Snow;
            label10.Location = new Point(8, 587);
            label10.Name = "label10";
            label10.Padding = new Padding(10);
            label10.Size = new Size(338, 65);
            label10.TabIndex = 71;
            label10.Text = "Venue Management";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkGreen;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Snow;
            label9.Location = new Point(11, 136);
            label9.Name = "label9";
            label9.Padding = new Padding(10);
            label9.Size = new Size(410, 65);
            label9.TabIndex = 70;
            label9.Text = "Participant Management";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkGreen;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Snow;
            label8.Location = new Point(11, 350);
            label8.Name = "label8";
            label8.Padding = new Padding(10);
            label8.Size = new Size(329, 65);
            label8.TabIndex = 69;
            label8.Text = "Event Management";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkGreen;
            label7.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Snow;
            label7.Location = new Point(11, 285);
            label7.Name = "label7";
            label7.Padding = new Padding(10);
            label7.Size = new Size(354, 60);
            label7.TabIndex = 68;
            label7.Text = "Comittee Management";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkGreen;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Snow;
            label4.Location = new Point(12, 206);
            label4.Name = "label4";
            label4.Padding = new Padding(10);
            label4.Size = new Size(353, 65);
            label4.TabIndex = 66;
            label4.Text = "Edition Management";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkGreen;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Snow;
            label6.Location = new Point(8, 425);
            label6.Name = "label6";
            label6.Padding = new Padding(10);
            label6.Size = new Size(350, 65);
            label6.TabIndex = 67;
            label6.Text = "Report Management";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(8, 506);
            label3.Name = "label3";
            label3.Padding = new Padding(10);
            label3.Size = new Size(377, 65);
            label3.TabIndex = 65;
            label3.Text = "Finanace Management";
            // 
            // Role
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(1658, 801);
            Controls.Add(label2);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label21);
            Controls.Add(UpdatePanel);
            Controls.Add(dataGridView1);
            Controls.Add(label18);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(OldName);
            Controls.Add(OldID);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(flowLayoutPanel1);
            ForeColor = Color.Snow;
            Name = "Role";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Role";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            UpdatePanel.ResumeLayout(false);
            UpdatePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox OldID;
        private TextBox OldName;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private DataGridView dataGridView1;
        private Panel UpdatePanel;
        private TextBox NewName;
        private TextBox NewID;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label1;
        private Label label2;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label label3;
    }
}