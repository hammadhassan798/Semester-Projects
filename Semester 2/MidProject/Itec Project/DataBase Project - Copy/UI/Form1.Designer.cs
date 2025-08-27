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
            UpButton = new Button();
            InButton = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // UpButton
            // 
            UpButton.Anchor = AnchorStyles.Top;
            UpButton.BackColor = Color.Black;
            UpButton.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UpButton.ForeColor = Color.Snow;
            UpButton.Location = new Point(574, 292);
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
            InButton.BackColor = Color.DarkRed;
            InButton.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InButton.ForeColor = Color.Snow;
            InButton.Location = new Point(574, 483);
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
            label1.BackColor = Color.Black;
            label1.Font = new Font("Monotype Corsiva", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(223, 24);
            label1.Name = "label1";
            label1.Size = new Size(863, 79);
            label1.TabIndex = 2;
            label1.Text = "ITEC MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1394, 805);
            Controls.Add(label1);
            Controls.Add(InButton);
            Controls.Add(UpButton);
            Name = "Form1";
            Text = "Form1";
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
