namespace DataBase_Project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            UpButton = new Button();
            InButton = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // UpButton
            // 
            UpButton.Anchor = AnchorStyles.Top;
            UpButton.BackColor = Color.Peru;
            UpButton.Location = new Point(679, 411);
            UpButton.Name = "UpButton";
            UpButton.Size = new Size(223, 128);
            UpButton.TabIndex = 0;
            UpButton.Text = "SIGNUP";
            UpButton.UseVisualStyleBackColor = false;
            UpButton.Click += UpButton_Click_1;
            // 
            // InButton
            // 
            InButton.Anchor = AnchorStyles.Top;
            InButton.BackColor = Color.Chocolate;
            InButton.Location = new Point(706, 635);
            InButton.Name = "InButton";
            InButton.Size = new Size(223, 128);
            InButton.TabIndex = 1;
            InButton.Text = "SIGN IN";
            InButton.UseVisualStyleBackColor = false;
            InButton.Click += InButton_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = SystemColors.AppWorkspace;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(227, 156);
            label1.Name = "label1";
            label1.Size = new Size(913, 86);
            label1.TabIndex = 2;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1394, 805);
            Controls.Add(label1);
            Controls.Add(InButton);
            Controls.Add(UpButton);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UpButton;
        private Button InButton;
        private Label label1;
    }
}
