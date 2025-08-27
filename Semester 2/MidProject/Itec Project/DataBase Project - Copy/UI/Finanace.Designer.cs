namespace DataBase_Project
{
    partial class Finanace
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
            Update = new Button();
            Delete = new Button();
            Add = new Button();
            label5 = new Label();
            Back = new Button();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            OldTranId = new TextBox();
            OldAmount = new TextBox();
            olddes = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            comboBoxdeliverid = new ComboBox();
            comboBoxdelivertyp = new ComboBox();
            comboBoxentityid = new ComboBox();
            comboboxenitytyp = new ComboBox();
            comboBoxtype = new ComboBox();
            comboBoxevent = new ComboBox();
            comboBoxitec = new ComboBox();
            dateTimePicker2 = new DateTimePicker();
            panel2 = new Panel();
            button4 = new Button();
            button3 = new Button();
            NewDeliverentityid = new ComboBox();
            Newdeliverentitytyp = new ComboBox();
            NewEntityid = new ComboBox();
            NewEntitytype = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            NewDes = new TextBox();
            NewAmount = new TextBox();
            NewTranId = new TextBox();
            label2 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label22 = new Label();
            label23 = new Label();
            label24 = new Label();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            dataGridView1 = new DataGridView();
            Check = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Update
            // 
            Update.BackColor = Color.DarkGreen;
            Update.ForeColor = Color.Snow;
            Update.Location = new Point(945, 811);
            Update.Name = "Update";
            Update.Size = new Size(150, 46);
            Update.TabIndex = 23;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.BackColor = Color.DarkGreen;
            Delete.ForeColor = Color.Snow;
            Delete.Location = new Point(736, 811);
            Delete.Name = "Delete";
            Delete.Size = new Size(150, 46);
            Delete.TabIndex = 22;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // Add
            // 
            Add.BackColor = Color.DarkGreen;
            Add.ForeColor = Color.Snow;
            Add.Location = new Point(545, 811);
            Add.Name = "Add";
            Add.Size = new Size(150, 46);
            Add.TabIndex = 21;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkGreen;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Snow;
            label5.Location = new Point(12, 25);
            label5.Name = "label5";
            label5.Padding = new Padding(10);
            label5.Size = new Size(360, 65);
            label5.TabIndex = 20;
            label5.Text = "Finance Management";
            // 
            // Back
            // 
            Back.BackColor = Color.DarkGreen;
            Back.ForeColor = Color.Snow;
            Back.Location = new Point(1348, 811);
            Back.Name = "Back";
            Back.Size = new Size(150, 46);
            Back.TabIndex = 24;
            Back.Text = "Back";
            Back.UseVisualStyleBackColor = false;
            Back.Click += Back_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.DarkGreen;
            label11.ForeColor = Color.Snow;
            label11.Location = new Point(18, 26);
            label11.Name = "label11";
            label11.Padding = new Padding(40, 0, 40, 0);
            label11.Size = new Size(247, 32);
            label11.TabIndex = 25;
            label11.Text = "Transaction_ID";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.DarkGreen;
            label12.ForeColor = Color.Snow;
            label12.Location = new Point(28, 68);
            label12.Name = "label12";
            label12.Padding = new Padding(40, 0, 40, 0);
            label12.Size = new Size(173, 32);
            label12.TabIndex = 26;
            label12.Text = "ITEC_ID";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkGreen;
            label13.ForeColor = Color.Snow;
            label13.Location = new Point(15, 122);
            label13.Name = "label13";
            label13.Padding = new Padding(40, 0, 40, 0);
            label13.Size = new Size(186, 32);
            label13.TabIndex = 27;
            label13.Text = "Event_ID";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.DarkGreen;
            label14.ForeColor = Color.Snow;
            label14.Location = new Point(18, 175);
            label14.Name = "label14";
            label14.Padding = new Padding(40, 0, 40, 0);
            label14.Size = new Size(178, 32);
            label14.TabIndex = 28;
            label14.Text = "Type_ID";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.DarkGreen;
            label15.ForeColor = Color.Snow;
            label15.Location = new Point(13, 220);
            label15.Name = "label15";
            label15.Padding = new Padding(40, 0, 40, 0);
            label15.Size = new Size(180, 32);
            label15.TabIndex = 29;
            label15.Text = "Amount";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.DarkGreen;
            label16.ForeColor = Color.Snow;
            label16.Location = new Point(13, 269);
            label16.Name = "label16";
            label16.Padding = new Padding(40, 0, 40, 0);
            label16.Size = new Size(280, 32);
            label16.TabIndex = 30;
            label16.Text = "From_Entity_Type";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.DarkGreen;
            label17.ForeColor = Color.Snow;
            label17.Location = new Point(15, 322);
            label17.Name = "label17";
            label17.Padding = new Padding(40, 0, 40, 0);
            label17.Size = new Size(252, 32);
            label17.TabIndex = 31;
            label17.Text = "From_Entity_ID";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.DarkGreen;
            label18.ForeColor = Color.Snow;
            label18.Location = new Point(13, 367);
            label18.Name = "label18";
            label18.Padding = new Padding(40, 0, 40, 0);
            label18.Size = new Size(250, 32);
            label18.TabIndex = 32;
            label18.Text = "To_Entity_Type";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.DarkGreen;
            label19.ForeColor = Color.Snow;
            label19.Location = new Point(13, 416);
            label19.Name = "label19";
            label19.Padding = new Padding(40, 0, 40, 0);
            label19.Size = new Size(222, 32);
            label19.TabIndex = 33;
            label19.Text = "To_Entity_ID";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.DarkGreen;
            label20.ForeColor = Color.Snow;
            label20.Location = new Point(13, 462);
            label20.Name = "label20";
            label20.Padding = new Padding(40, 0, 40, 0);
            label20.Size = new Size(208, 32);
            label20.TabIndex = 34;
            label20.Text = "Discription";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.DarkGreen;
            label21.ForeColor = Color.Snow;
            label21.Location = new Point(13, 511);
            label21.Name = "label21";
            label21.Padding = new Padding(40, 0, 40, 0);
            label21.Size = new Size(253, 32);
            label21.TabIndex = 35;
            label21.Text = "Data_Recorded";
            // 
            // OldTranId
            // 
            OldTranId.BackColor = Color.DarkOliveGreen;
            OldTranId.ForeColor = Color.Snow;
            OldTranId.Location = new Point(320, 23);
            OldTranId.Name = "OldTranId";
            OldTranId.Size = new Size(200, 39);
            OldTranId.TabIndex = 36;
            // 
            // OldAmount
            // 
            OldAmount.BackColor = Color.DarkOliveGreen;
            OldAmount.ForeColor = Color.Snow;
            OldAmount.Location = new Point(320, 217);
            OldAmount.Name = "OldAmount";
            OldAmount.Size = new Size(200, 39);
            OldAmount.TabIndex = 40;
            // 
            // olddes
            // 
            olddes.BackColor = Color.DarkOliveGreen;
            olddes.ForeColor = Color.Snow;
            olddes.Location = new Point(320, 466);
            olddes.Multiline = true;
            olddes.Name = "olddes";
            olddes.Size = new Size(200, 39);
            olddes.TabIndex = 45;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(1043, 11);
            label1.Name = "label1";
            label1.Size = new Size(863, 79);
            label1.TabIndex = 55;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(comboBoxdeliverid);
            panel1.Controls.Add(comboBoxdelivertyp);
            panel1.Controls.Add(comboBoxentityid);
            panel1.Controls.Add(comboboxenitytyp);
            panel1.Controls.Add(comboBoxtype);
            panel1.Controls.Add(comboBoxevent);
            panel1.Controls.Add(comboBoxitec);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(olddes);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(label17);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(OldAmount);
            panel1.Controls.Add(label19);
            panel1.Controls.Add(label20);
            panel1.Controls.Add(label21);
            panel1.Controls.Add(OldTranId);
            panel1.Location = new Point(12, 152);
            panel1.Name = "panel1";
            panel1.Size = new Size(644, 576);
            panel1.TabIndex = 56;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button2.Location = new Point(569, 368);
            button2.Name = "button2";
            button2.Size = new Size(50, 42);
            button2.TabIndex = 60;
            button2.Text = "ok";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.Location = new Point(569, 262);
            button1.Name = "button1";
            button1.Size = new Size(50, 42);
            button1.TabIndex = 59;
            button1.Text = "ok";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBoxdeliverid
            // 
            comboBoxdeliverid.FormattingEnabled = true;
            comboBoxdeliverid.Location = new Point(309, 420);
            comboBoxdeliverid.Name = "comboBoxdeliverid";
            comboBoxdeliverid.Size = new Size(242, 40);
            comboBoxdeliverid.TabIndex = 58;
            comboBoxdeliverid.Text = "Select";
            // 
            // comboBoxdelivertyp
            // 
            comboBoxdelivertyp.FormattingEnabled = true;
            comboBoxdelivertyp.Items.AddRange(new object[] { "User", "Sponsor", "Committee", "Vendor" });
            comboBoxdelivertyp.Location = new Point(309, 368);
            comboBoxdelivertyp.Name = "comboBoxdelivertyp";
            comboBoxdelivertyp.Size = new Size(242, 40);
            comboBoxdelivertyp.TabIndex = 57;
            comboBoxdelivertyp.Text = "Select";
            // 
            // comboBoxentityid
            // 
            comboBoxentityid.FormattingEnabled = true;
            comboBoxentityid.Location = new Point(309, 318);
            comboBoxentityid.Name = "comboBoxentityid";
            comboBoxentityid.Size = new Size(242, 40);
            comboBoxentityid.TabIndex = 56;
            comboBoxentityid.Text = "Select";
            // 
            // comboboxenitytyp
            // 
            comboboxenitytyp.FormattingEnabled = true;
            comboboxenitytyp.Items.AddRange(new object[] { "User", "Sponsor", "Committee", "Vendor" });
            comboboxenitytyp.Location = new Point(309, 262);
            comboboxenitytyp.Name = "comboboxenitytyp";
            comboboxenitytyp.Size = new Size(242, 40);
            comboboxenitytyp.TabIndex = 55;
            comboboxenitytyp.Text = "Select";
            // 
            // comboBoxtype
            // 
            comboBoxtype.FormattingEnabled = true;
            comboBoxtype.Location = new Point(309, 171);
            comboBoxtype.Name = "comboBoxtype";
            comboBoxtype.Size = new Size(242, 40);
            comboBoxtype.TabIndex = 54;
            comboBoxtype.Text = "Select";
            // 
            // comboBoxevent
            // 
            comboBoxevent.FormattingEnabled = true;
            comboBoxevent.Location = new Point(309, 118);
            comboBoxevent.Name = "comboBoxevent";
            comboBoxevent.Size = new Size(242, 40);
            comboBoxevent.TabIndex = 53;
            comboBoxevent.Text = "Select";
            // 
            // comboBoxitec
            // 
            comboBoxitec.FormattingEnabled = true;
            comboBoxitec.Location = new Point(309, 69);
            comboBoxitec.Name = "comboBoxitec";
            comboBoxitec.Size = new Size(242, 40);
            comboBoxitec.TabIndex = 52;
            comboBoxitec.Text = "Select";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(300, 515);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(267, 39);
            dateTimePicker2.TabIndex = 51;
            // 
            // panel2
            // 
            panel2.AutoSize = true;
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(NewDeliverentityid);
            panel2.Controls.Add(Newdeliverentitytyp);
            panel2.Controls.Add(NewEntityid);
            panel2.Controls.Add(NewEntitytype);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(NewDes);
            panel2.Controls.Add(NewAmount);
            panel2.Controls.Add(NewTranId);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label22);
            panel2.Controls.Add(label23);
            panel2.Controls.Add(label24);
            panel2.Location = new Point(687, 140);
            panel2.Name = "panel2";
            panel2.Size = new Size(680, 588);
            panel2.TabIndex = 57;
            panel2.Visible = false;
            // 
            // button4
            // 
            button4.AutoSize = true;
            button4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button4.Location = new Point(608, 232);
            button4.Name = "button4";
            button4.Size = new Size(50, 42);
            button4.TabIndex = 61;
            button4.Text = "ok";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.AutoSize = true;
            button3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button3.Location = new Point(608, 130);
            button3.Name = "button3";
            button3.Size = new Size(50, 42);
            button3.TabIndex = 60;
            button3.Text = "ok";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // NewDeliverentityid
            // 
            NewDeliverentityid.FormattingEnabled = true;
            NewDeliverentityid.Location = new Point(319, 276);
            NewDeliverentityid.Name = "NewDeliverentityid";
            NewDeliverentityid.Size = new Size(242, 40);
            NewDeliverentityid.TabIndex = 56;
            // 
            // Newdeliverentitytyp
            // 
            Newdeliverentitytyp.FormattingEnabled = true;
            Newdeliverentitytyp.Items.AddRange(new object[] { "User", "Sponsor", "Committee", "Vendor" });
            Newdeliverentitytyp.Location = new Point(319, 226);
            Newdeliverentitytyp.Name = "Newdeliverentitytyp";
            Newdeliverentitytyp.Size = new Size(242, 40);
            Newdeliverentitytyp.TabIndex = 55;
            // 
            // NewEntityid
            // 
            NewEntityid.FormattingEnabled = true;
            NewEntityid.Location = new Point(319, 180);
            NewEntityid.Name = "NewEntityid";
            NewEntityid.Size = new Size(242, 40);
            NewEntityid.TabIndex = 54;
            // 
            // NewEntitytype
            // 
            NewEntitytype.FormattingEnabled = true;
            NewEntitytype.Items.AddRange(new object[] { "User", "Sponsor", "Committee", "Vendor" });
            NewEntitytype.Location = new Point(319, 127);
            NewEntitytype.Name = "NewEntitytype";
            NewEntitytype.Size = new Size(242, 40);
            NewEntitytype.TabIndex = 53;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(310, 369);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(267, 39);
            dateTimePicker1.TabIndex = 50;
            // 
            // NewDes
            // 
            NewDes.BackColor = Color.DarkOliveGreen;
            NewDes.ForeColor = Color.Snow;
            NewDes.Location = new Point(319, 324);
            NewDes.Name = "NewDes";
            NewDes.Size = new Size(200, 39);
            NewDes.TabIndex = 49;
            // 
            // NewAmount
            // 
            NewAmount.BackColor = Color.DarkOliveGreen;
            NewAmount.ForeColor = Color.Snow;
            NewAmount.Location = new Point(319, 78);
            NewAmount.Name = "NewAmount";
            NewAmount.Size = new Size(200, 39);
            NewAmount.TabIndex = 48;
            // 
            // NewTranId
            // 
            NewTranId.BackColor = Color.DarkOliveGreen;
            NewTranId.ForeColor = Color.Snow;
            NewTranId.Location = new Point(319, 19);
            NewTranId.Name = "NewTranId";
            NewTranId.Size = new Size(200, 39);
            NewTranId.TabIndex = 47;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkGreen;
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(3, 26);
            label2.Name = "label2";
            label2.Padding = new Padding(40, 0, 40, 0);
            label2.Size = new Size(247, 32);
            label2.TabIndex = 36;
            label2.Text = "Transaction_ID";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkGreen;
            label7.ForeColor = Color.Snow;
            label7.Location = new Point(3, 78);
            label7.Name = "label7";
            label7.Padding = new Padding(40, 0, 40, 0);
            label7.Size = new Size(180, 32);
            label7.TabIndex = 40;
            label7.Text = "Amount";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkGreen;
            label8.ForeColor = Color.Snow;
            label8.Location = new Point(3, 127);
            label8.Name = "label8";
            label8.Padding = new Padding(40, 0, 40, 0);
            label8.Size = new Size(280, 32);
            label8.TabIndex = 41;
            label8.Text = "From_Entity_Type";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkGreen;
            label9.ForeColor = Color.Snow;
            label9.Location = new Point(5, 180);
            label9.Name = "label9";
            label9.Padding = new Padding(40, 0, 40, 0);
            label9.Size = new Size(252, 32);
            label9.TabIndex = 42;
            label9.Text = "From_Entity_ID";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkGreen;
            label10.ForeColor = Color.Snow;
            label10.Location = new Point(3, 225);
            label10.Name = "label10";
            label10.Padding = new Padding(40, 0, 40, 0);
            label10.Size = new Size(250, 32);
            label10.TabIndex = 43;
            label10.Text = "To_Entity_Type";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.DarkGreen;
            label22.ForeColor = Color.Snow;
            label22.Location = new Point(3, 274);
            label22.Name = "label22";
            label22.Padding = new Padding(40, 0, 40, 0);
            label22.Size = new Size(222, 32);
            label22.TabIndex = 44;
            label22.Text = "To_Entity_ID";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = Color.DarkGreen;
            label23.ForeColor = Color.Snow;
            label23.Location = new Point(3, 320);
            label23.Name = "label23";
            label23.Padding = new Padding(40, 0, 40, 0);
            label23.Size = new Size(208, 32);
            label23.TabIndex = 45;
            label23.Text = "Discription";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = Color.DarkGreen;
            label24.ForeColor = Color.Snow;
            label24.Location = new Point(3, 369);
            label24.Name = "label24";
            label24.Padding = new Padding(40, 0, 40, 0);
            label24.Size = new Size(253, 32);
            label24.TabIndex = 46;
            label24.Text = "Data_Recorded";
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1412, 133);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(1140, 581);
            dataGridView1.TabIndex = 58;
            // 
            // Check
            // 
            Check.BackColor = Color.DarkGreen;
            Check.ForeColor = Color.Snow;
            Check.Location = new Point(1143, 811);
            Check.Name = "Check";
            Check.Size = new Size(150, 46);
            Check.TabIndex = 59;
            Check.Text = "Check";
            Check.UseVisualStyleBackColor = false;
            Check.Click += Check_Click;
            // 
            // Finanace
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(2564, 907);
            Controls.Add(Check);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(Back);
            Controls.Add(Update);
            Controls.Add(Delete);
            Controls.Add(Add);
            Controls.Add(label5);
            Name = "Finanace";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Finanace";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ColorDialog colorDialog1;
        private Button Update;
        private Button Delete;
        private Button Add;
        private Label label5;
        private Button Back;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label20;
        private Label label21;
        private TextBox OldTranId;
        private TextBox OldAmount;
        private TextBox olddes;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label22;
        private Label label23;
        private Label label24;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private TextBox NewDes;
        private TextBox NewAmount;
        private TextBox NewTranId;
        private DataGridView dataGridView1;
        private ComboBox comboBoxdeliverid;
        private ComboBox comboBoxdelivertyp;
        private ComboBox comboBoxentityid;
        private ComboBox comboboxenitytyp;
        private ComboBox comboBoxtype;
        private ComboBox comboBoxevent;
        private ComboBox comboBoxitec;
        private ComboBox NewDeliverentityid;
        private ComboBox Newdeliverentitytyp;
        private ComboBox NewEntityid;
        private ComboBox NewEntitytype;
        private Button Check;
        private Button button1;
        private Button button2;
        private Button button4;
        private Button button3;
    }
}