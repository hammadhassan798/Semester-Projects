namespace DataBase_Project
{
    partial class Venue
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
            colorDialog1 = new ColorDialog();
            UpdateButton = new Button();
            DeleteButton = new Button();
            AddButton = new Button();
            label5 = new Label();
            button4 = new Button();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            OldID = new TextBox();
            OldName = new TextBox();
            OldCapacity = new TextBox();
            OldLocation = new TextBox();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            NewLocation = new TextBox();
            NewCapacity = new TextBox();
            NewName = new TextBox();
            NewID = new TextBox();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            CheckData = new Button();
            label1 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            label23 = new Label();
            label24 = new Label();
            label25 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // UpdateButton
            // 
            UpdateButton.BackColor = Color.DarkGreen;
            UpdateButton.ForeColor = Color.Snow;
            UpdateButton.Location = new Point(888, 749);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(150, 46);
            UpdateButton.TabIndex = 23;
            UpdateButton.Text = "Update";
            UpdateButton.UseVisualStyleBackColor = false;
            UpdateButton.Click += UpdateButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.DarkGreen;
            DeleteButton.ForeColor = Color.Snow;
            DeleteButton.Location = new Point(654, 749);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(150, 46);
            DeleteButton.TabIndex = 22;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddButton
            // 
            AddButton.BackColor = Color.DarkGreen;
            AddButton.ForeColor = Color.Snow;
            AddButton.Location = new Point(445, 749);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(150, 46);
            AddButton.TabIndex = 21;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Snow;
            label5.Location = new Point(517, 124);
            label5.Name = "label5";
            label5.Size = new Size(318, 45);
            label5.TabIndex = 20;
            label5.Text = "Venue Management";
            // 
            // button4
            // 
            button4.BackColor = Color.DarkGreen;
            button4.ForeColor = Color.Snow;
            button4.Location = new Point(1389, 749);
            button4.Name = "button4";
            button4.Size = new Size(150, 46);
            button4.TabIndex = 24;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.DarkGreen;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Snow;
            label11.Location = new Point(437, 200);
            label11.Name = "label11";
            label11.Padding = new Padding(40, 0, 40, 0);
            label11.Size = new Size(215, 37);
            label11.TabIndex = 25;
            label11.Text = "Venue_ID";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.DarkGreen;
            label12.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(437, 272);
            label12.Name = "label12";
            label12.Padding = new Padding(40, 0, 40, 0);
            label12.Size = new Size(262, 37);
            label12.TabIndex = 26;
            label12.Text = "Venue_Name";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Snow;
            label13.Location = new Point(437, 350);
            label13.Name = "label13";
            label13.Padding = new Padding(40, 0, 40, 0);
            label13.Size = new Size(208, 37);
            label13.TabIndex = 27;
            label13.Text = "Capacity";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkGreen;
            label14.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Snow;
            label14.Location = new Point(441, 436);
            label14.Name = "label14";
            label14.Padding = new Padding(40, 0, 40, 0);
            label14.Size = new Size(208, 37);
            label14.TabIndex = 28;
            label14.Text = "Location";
            // 
            // OldID
            // 
            OldID.BackColor = Color.DarkOliveGreen;
            OldID.ForeColor = Color.Snow;
            OldID.Location = new Point(783, 198);
            OldID.Name = "OldID";
            OldID.Size = new Size(200, 39);
            OldID.TabIndex = 29;
            OldID.TextChanged += OldID_TextChanged;
            // 
            // OldName
            // 
            OldName.BackColor = Color.DarkOliveGreen;
            OldName.ForeColor = Color.Snow;
            OldName.Location = new Point(783, 270);
            OldName.Name = "OldName";
            OldName.Size = new Size(200, 39);
            OldName.TabIndex = 30;
            // 
            // OldCapacity
            // 
            OldCapacity.BackColor = Color.DarkOliveGreen;
            OldCapacity.ForeColor = Color.Snow;
            OldCapacity.Location = new Point(783, 351);
            OldCapacity.Name = "OldCapacity";
            OldCapacity.Size = new Size(200, 39);
            OldCapacity.TabIndex = 31;
            // 
            // OldLocation
            // 
            OldLocation.BackColor = Color.DarkOliveGreen;
            OldLocation.ForeColor = Color.Snow;
            OldLocation.Location = new Point(783, 434);
            OldLocation.Multiline = true;
            OldLocation.Name = "OldLocation";
            OldLocation.Size = new Size(200, 39);
            OldLocation.TabIndex = 32;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(989, 92);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(711, 438);
            dataGridView1.TabIndex = 33;
            // 
            // panel3
            // 
            panel3.Controls.Add(NewLocation);
            panel3.Controls.Add(NewCapacity);
            panel3.Controls.Add(NewName);
            panel3.Controls.Add(NewID);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(label15);
            panel3.Location = new Point(441, 499);
            panel3.Name = "panel3";
            panel3.Size = new Size(542, 234);
            panel3.TabIndex = 34;
            panel3.Visible = false;
            // 
            // NewLocation
            // 
            NewLocation.BackColor = Color.DarkGreen;
            NewLocation.ForeColor = Color.Snow;
            NewLocation.Location = new Point(342, 183);
            NewLocation.Name = "NewLocation";
            NewLocation.Size = new Size(200, 39);
            NewLocation.TabIndex = 41;
            // 
            // NewCapacity
            // 
            NewCapacity.BackColor = Color.DarkGreen;
            NewCapacity.ForeColor = Color.Snow;
            NewCapacity.Location = new Point(339, 129);
            NewCapacity.Name = "NewCapacity";
            NewCapacity.Size = new Size(200, 39);
            NewCapacity.TabIndex = 40;
            // 
            // NewName
            // 
            NewName.BackColor = Color.DarkOliveGreen;
            NewName.ForeColor = Color.Snow;
            NewName.Location = new Point(342, 76);
            NewName.Name = "NewName";
            NewName.Size = new Size(200, 39);
            NewName.TabIndex = 39;
            // 
            // NewID
            // 
            NewID.BackColor = Color.DarkOliveGreen;
            NewID.ForeColor = Color.Snow;
            NewID.Location = new Point(342, 16);
            NewID.Name = "NewID";
            NewID.Size = new Size(200, 39);
            NewID.TabIndex = 38;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkGreen;
            label18.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.Snow;
            label18.Location = new Point(14, 183);
            label18.Name = "label18";
            label18.Padding = new Padding(40, 0, 40, 0);
            label18.Size = new Size(208, 37);
            label18.TabIndex = 37;
            label18.Text = "Location";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.DarkGreen;
            label17.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.Snow;
            label17.Location = new Point(14, 131);
            label17.Name = "label17";
            label17.Padding = new Padding(40, 0, 40, 0);
            label17.Size = new Size(208, 37);
            label17.TabIndex = 36;
            label17.Text = "Capacity";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.DarkGreen;
            label16.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Snow;
            label16.Location = new Point(14, 76);
            label16.Name = "label16";
            label16.Padding = new Padding(40, 0, 40, 0);
            label16.Size = new Size(262, 37);
            label16.TabIndex = 35;
            label16.Text = "Venue_Name";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.DarkGreen;
            label15.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.Snow;
            label15.Location = new Point(14, 16);
            label15.Name = "label15";
            label15.Padding = new Padding(40, 0, 40, 0);
            label15.Size = new Size(215, 37);
            label15.TabIndex = 26;
            label15.Text = "Venue_ID";
            // 
            // CheckData
            // 
            CheckData.BackColor = Color.DarkGreen;
            CheckData.ForeColor = Color.Snow;
            CheckData.Location = new Point(1152, 749);
            CheckData.Name = "CheckData";
            CheckData.Size = new Size(150, 46);
            CheckData.TabIndex = 35;
            CheckData.Text = "CheckData";
            CheckData.UseVisualStyleBackColor = false;
            CheckData.Click += CheckData_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkGreen;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(174, 74);
            label1.TabIndex = 80;
            label1.Text = "ADMIN \r\nDASHBOARD";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkGreen;
            label19.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.Snow;
            label19.Location = new Point(11, 621);
            label19.Name = "label19";
            label19.Padding = new Padding(10);
            label19.Size = new Size(338, 65);
            label19.TabIndex = 79;
            label19.Text = "Venue Management";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkGreen;
            label20.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.Snow;
            label20.Location = new Point(12, 104);
            label20.Name = "label20";
            label20.Padding = new Padding(10);
            label20.Size = new Size(410, 65);
            label20.TabIndex = 78;
            label20.Text = "Participant Management";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.DarkGreen;
            label21.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.Snow;
            label21.Location = new Point(11, 351);
            label21.Name = "label21";
            label21.Padding = new Padding(10);
            label21.Size = new Size(329, 65);
            label21.TabIndex = 77;
            label21.Text = "Event Management";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.DarkGreen;
            label22.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.Snow;
            label22.Location = new Point(11, 272);
            label22.Name = "label22";
            label22.Padding = new Padding(10);
            label22.Size = new Size(354, 60);
            label22.TabIndex = 76;
            label22.Text = "Comittee Management";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = Color.DarkGreen;
            label23.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = Color.Snow;
            label23.Location = new Point(12, 191);
            label23.Name = "label23";
            label23.Padding = new Padding(10);
            label23.Size = new Size(353, 65);
            label23.TabIndex = 74;
            label23.Text = "Edition Management";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = Color.DarkGreen;
            label24.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.ForeColor = Color.Snow;
            label24.Location = new Point(11, 446);
            label24.Name = "label24";
            label24.Padding = new Padding(10);
            label24.Size = new Size(350, 65);
            label24.TabIndex = 75;
            label24.Text = "Report Management";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.BackColor = Color.DarkGreen;
            label25.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label25.ForeColor = Color.Snow;
            label25.Location = new Point(11, 532);
            label25.Name = "label25";
            label25.Padding = new Padding(10);
            label25.Size = new Size(377, 65);
            label25.TabIndex = 73;
            label25.Text = "Finanace Management";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(342, 10);
            label2.Name = "label2";
            label2.Size = new Size(863, 79);
            label2.TabIndex = 81;
            label2.Text = "ITEC MANAGEMENT SYSTEM";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Venue
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(1742, 807);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label19);
            Controls.Add(label20);
            Controls.Add(label21);
            Controls.Add(label22);
            Controls.Add(label23);
            Controls.Add(label24);
            Controls.Add(label25);
            Controls.Add(CheckData);
            Controls.Add(panel3);
            Controls.Add(dataGridView1);
            Controls.Add(OldLocation);
            Controls.Add(OldCapacity);
            Controls.Add(OldName);
            Controls.Add(OldID);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(button4);
            Controls.Add(UpdateButton);
            Controls.Add(DeleteButton);
            Controls.Add(AddButton);
            Controls.Add(label5);
            Name = "Venue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Venue";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ColorDialog colorDialog1;
        private Button UpdateButton;
        private Button DeleteButton;
        private Button AddButton;
        private Label label5;
        private Button button4;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox OldID;
        private TextBox OldName;
        private TextBox OldCapacity;
        private TextBox OldLocation;
        private DataGridView dataGridView1;
        private Panel panel3;
        private TextBox NewLocation;
        private TextBox NewCapacity;
        private TextBox NewName;
        private TextBox NewID;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Button CheckData;
        private Label label1;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label2;
    }
}