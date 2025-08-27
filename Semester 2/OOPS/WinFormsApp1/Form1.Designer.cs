namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            Player = new PictureBox();
            enemy = new PictureBox();
            ball = new PictureBox();
            GameTimmer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ball).BeginInit();
            SuspendLayout();
            // 
            // Player
            // 
            Player.Image = Properties.Resources.player;
            Player.Location = new Point(12, 136);
            Player.Name = "Player";
            Player.Size = new Size(30, 120);
            Player.SizeMode = PictureBoxSizeMode.StretchImage;
            Player.TabIndex = 1;
            Player.TabStop = false;
            // 
            // enemy
            // 
            enemy.Image = Properties.Resources.enemy;
            enemy.Location = new Point(758, 136);
            enemy.Name = "enemy";
            enemy.Size = new Size(30, 120);
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.TabIndex = 2;
            enemy.TabStop = false;
            // 
            // ball
            // 
            ball.Image = Properties.Resources.ball;
            ball.Location = new Point(385, 165);
            ball.Name = "ball";
            ball.Size = new Size(30, 30);
            ball.SizeMode = PictureBoxSizeMode.StretchImage;
            ball.TabIndex = 3;
            ball.TabStop = false;
            // 
            // GameTimmer
            // 
            GameTimmer.Enabled = true;
            GameTimmer.Interval = 20;
            GameTimmer.Tick += GameTimmerEvent;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(ball);
            Controls.Add(enemy);
            Controls.Add(Player);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Player0--Computer";
            KeyDown += Keyisdown;
            KeyUp += keyisup;
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemy).EndInit();
            ((System.ComponentModel.ISupportInitialize)ball).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox Player;
        private PictureBox enemy;
        private PictureBox ball;
        private System.Windows.Forms.Timer GameTimmer;
    }
}
