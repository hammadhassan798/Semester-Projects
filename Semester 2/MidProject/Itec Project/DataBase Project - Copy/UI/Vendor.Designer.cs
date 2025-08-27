namespace DataBase_Project
{
    partial class Vendor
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            dataBaseHelpperBindingSource = new BindingSource(components);
            dataGridView1 = new DataGridView();
            OldName = new TextBox();
            itc = new TextBox();
            OldID = new TextBox();
            label2 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            button4 = new Button();
            panel2 = new Panel();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            CommitteeDelete = new Button();
            CommitteeUpdate = new Button();
            CommitteeAdd = new Button();
            colorDialog1 = new ColorDialog();
            label5 = new Label();
            textBox1 = new TextBox();
            label15 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataBaseHelpperBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(309, 9);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(653, 57);
            label1.TabIndex = 50;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // dataBaseHelpperBindingSource
            // 
            dataBaseHelpperBindingSource.DataSource = typeof(DataBaseHelpper);
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.DataSource = dataBaseHelpperBindingSource;
            dataGridView1.Location = new Point(864, 108);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(493, 368);
            dataGridView1.TabIndex = 47;
            dataGridView1.Click += dataGridView1_Click;
            // 
            // OldName
            // 
            OldName.BackColor = Color.DarkOliveGreen;
            OldName.ForeColor = Color.Snow;
            OldName.Location = new Point(608, 285);
            OldName.Margin = new Padding(2);
            OldName.Name = "OldName";
            OldName.Size = new Size(155, 31);
            OldName.TabIndex = 46;
            // 
            // itc
            // 
            itc.BackColor = Color.DarkOliveGreen;
            itc.ForeColor = Color.Snow;
            itc.Location = new Point(608, 229);
            itc.Margin = new Padding(2);
            itc.Name = "itc";
            itc.Size = new Size(155, 31);
            itc.TabIndex = 45;
            // 
            // OldID
            // 
            OldID.BackColor = Color.DarkOliveGreen;
            OldID.ForeColor = Color.Snow;
            OldID.Location = new Point(608, 170);
            OldID.Margin = new Padding(2);
            OldID.Name = "OldID";
            OldID.Size = new Size(155, 31);
            OldID.TabIndex = 44;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(26, 9);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(193, 76);
            label2.TabIndex = 34;
            label2.Text = "ADMIN \r\nDASHBOARD";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkGreen;
            label14.ForeColor = Color.Snow;
            label14.Location = new Point(377, 170);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Padding = new Padding(38, 8, 23, 8);
            label14.Size = new Size(153, 41);
            label14.TabIndex = 43;
            label14.Text = "Vender_ID";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.ForeColor = Color.Snow;
            label13.Location = new Point(377, 280);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Padding = new Padding(38, 8, 23, 8);
            label13.Size = new Size(134, 41);
            label13.TabIndex = 42;
            label13.Text = "Contact";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.DarkGreen;
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(377, 219);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Padding = new Padding(38, 8, 23, 8);
            label12.Size = new Size(178, 41);
            label12.TabIndex = 41;
            label12.Text = "vender_name";
            // 
            // button4
            // 
            button4.BackColor = Color.DarkGreen;
            button4.ForeColor = Color.Snow;
            button4.Location = new Point(1157, 690);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(115, 36);
            button4.TabIndex = 40;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panel2
            // 
            panel2.AutoSize = true;
            panel2.BackColor = Color.DarkOliveGreen;
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(1, 136);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(337, 449);
            panel2.TabIndex = 35;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkGreen;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(-3, 366);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Padding = new Padding(15, 8, 15, 8);
            label10.Size = new Size(272, 48);
            label10.TabIndex = 8;
            label10.Text = "Venue Management";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkGreen;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(4, 14);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Padding = new Padding(15, 8, 15, 8);
            label9.Size = new Size(327, 48);
            label9.TabIndex = 7;
            label9.Text = "Participant Management";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkGreen;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(4, 178);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Padding = new Padding(15, 8, 15, 8);
            label8.Size = new Size(265, 48);
            label8.TabIndex = 6;
            label8.Text = "Event Management";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkGreen;
            label7.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(2, 123);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Padding = new Padding(15, 8, 15, 8);
            label7.Size = new Size(282, 46);
            label7.TabIndex = 5;
            label7.Text = "Comittee Management";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkGreen;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(7, 67);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Padding = new Padding(15, 8, 15, 8);
            label4.Size = new Size(283, 48);
            label4.TabIndex = 2;
            label4.Text = "Edition Management";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkGreen;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(2, 244);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Padding = new Padding(15, 8, 15, 8);
            label6.Size = new Size(280, 48);
            label6.TabIndex = 4;
            label6.Text = "Report Management";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkGreen;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(0, 302);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Padding = new Padding(15, 8, 15, 8);
            label3.Size = new Size(302, 48);
            label3.TabIndex = 1;
            label3.Text = "Finanace Management";
            // 
            // CommitteeDelete
            // 
            CommitteeDelete.BackColor = Color.DarkGreen;
            CommitteeDelete.ForeColor = Color.Snow;
            CommitteeDelete.Location = new Point(755, 690);
            CommitteeDelete.Margin = new Padding(2);
            CommitteeDelete.Name = "CommitteeDelete";
            CommitteeDelete.Size = new Size(115, 36);
            CommitteeDelete.TabIndex = 39;
            CommitteeDelete.Text = "Delete";
            CommitteeDelete.UseVisualStyleBackColor = false;
            CommitteeDelete.Click += CommitteeDelete_Click;
            // 
            // CommitteeUpdate
            // 
            CommitteeUpdate.BackColor = Color.DarkGreen;
            CommitteeUpdate.ForeColor = Color.Snow;
            CommitteeUpdate.Location = new Point(599, 690);
            CommitteeUpdate.Margin = new Padding(2);
            CommitteeUpdate.Name = "CommitteeUpdate";
            CommitteeUpdate.Size = new Size(115, 36);
            CommitteeUpdate.TabIndex = 38;
            CommitteeUpdate.Text = "UpDate";
            CommitteeUpdate.UseVisualStyleBackColor = false;
            CommitteeUpdate.Click += CommitteeUpdate_Click;
            // 
            // CommitteeAdd
            // 
            CommitteeAdd.BackColor = Color.DarkGreen;
            CommitteeAdd.ForeColor = Color.Snow;
            CommitteeAdd.Location = new Point(407, 690);
            CommitteeAdd.Margin = new Padding(2);
            CommitteeAdd.Name = "CommitteeAdd";
            CommitteeAdd.Size = new Size(115, 36);
            CommitteeAdd.TabIndex = 37;
            CommitteeAdd.Text = "Add";
            CommitteeAdd.UseVisualStyleBackColor = false;
            CommitteeAdd.Click += CommitteeAdd_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Snow;
            label5.Location = new Point(377, 108);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Padding = new Padding(31, 8, 31, 8);
            label5.Size = new Size(299, 48);
            label5.TabIndex = 36;
            label5.Text = "Veder Management";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkOliveGreen;
            textBox1.ForeColor = Color.Snow;
            textBox1.Location = new Point(608, 338);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 31);
            textBox1.TabIndex = 52;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.DarkGreen;
            label15.ForeColor = Color.Snow;
            label15.Location = new Point(377, 333);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Padding = new Padding(38, 8, 23, 8);
            label15.Size = new Size(172, 41);
            label15.TabIndex = 51;
            label15.Text = "Service_Type";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1421, 103);
            panel1.TabIndex = 53;
            // 
            // Vendor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Olive;
            ClientSize = new Size(1421, 747);
            Controls.Add(panel1);
            Controls.Add(textBox1);
            Controls.Add(label15);
            Controls.Add(dataGridView1);
            Controls.Add(OldName);
            Controls.Add(itc);
            Controls.Add(OldID);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(button4);
            Controls.Add(panel2);
            Controls.Add(CommitteeDelete);
            Controls.Add(CommitteeUpdate);
            Controls.Add(CommitteeAdd);
            Controls.Add(label5);
            Name = "Vendor";
            ((System.ComponentModel.ISupportInitialize)dataBaseHelpperBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private BindingSource dataBaseHelpperBindingSource;
        private DataGridView dataGridView1;
        private TextBox OldName;
        private TextBox itc;
        private TextBox OldID;
        private Label label2;
        private Label label14;
        private Label label13;
        private Label label12;
        private Button button4;
        private Panel panel2;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label label3;
        private Button CommitteeDelete;
        private Button CommitteeUpdate;
        private Button CommitteeAdd;
        private ColorDialog colorDialog1;
        private Label label5;
        private TextBox textBox1;
        private Label label15;
        private Panel panel1;
    }
}