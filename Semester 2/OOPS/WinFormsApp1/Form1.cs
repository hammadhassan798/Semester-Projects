using Microsoft.VisualBasic.Devices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int ballxSpeed = 4;
        int ballySpeed = 4;
        int speed = 2;
        Random ran = new Random();
        bool goDown, goUp;
        int ComputerSpeedChange = 50;
        int playerScore = 0;
        int computerScore = 0;
        int playerSpeed = 8;
        int[] i = { 5, 6, 8, 9 };
        int[] j = { 10, 9, 8, 11, 12 };

        public Form1()
        {
            InitializeComponent();
        }

        private void GameTimmerEvent(object sender, EventArgs e)
        {
            
            ball.Top -= ballySpeed;
            ball.Left -= ballxSpeed;
            this.Text = $"Player Score: {playerScore} -- Computer Score: {computerScore}";

            if (ball.Top < 0 || ball.Bottom > this.ClientSize.Height)
            {
                ballySpeed = -ballySpeed;
            }

            if (ball.Left < -2) 
            {
                computerScore++;
                ResetBall();
            }
            if (ball.Right > this.ClientSize.Width + 2) 
            {
                playerScore++;
                ResetBall();
            }

            if (enemy.Top <= 0)
            {
                enemy.Top = 0;
            }
            else if (enemy.Bottom > this.ClientSize.Height)
            {
                enemy.Top = this.ClientSize.Height - enemy.Height;
            }

           
            int enemyCenter = enemy.Top + (enemy.Height / 2);
            if (enemyCenter > ball.Top && ball.Left > 300)
            {
                enemy.Top -= Math.Min(speed, enemyCenter - ball.Top);
            }
            else if (enemyCenter < ball.Top && ball.Left > 300)
            {
                enemy.Top += Math.Min(speed, ball.Top - enemyCenter);
            }

            ComputerSpeedChange--;
            if (ComputerSpeedChange < 0)
            {                                  
                speed = i[ran.Next(i.Length)];
                ComputerSpeedChange = 50;
            }

            
            if (goDown && Player.Top + Player.Height < this.ClientSize.Height)
            {
                Player.Top += playerSpeed;
            }
            if (goUp && Player.Top > 0) 
            {
                Player.Top -= playerSpeed;
            }

            checkCollision(ball, Player, Player.Right + 5);
            checkCollision(ball, enemy, enemy.Left - 35);

            if (computerScore >= 5)
            {
                GameOver("Sorry, you lost the match!");
            }
            else if (playerScore >= 5)
            {
                GameOver("Congratulations, you won the match!");
            }
        }

        private void Keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = true;
            }
        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }
        }

        private void checkCollision(PictureBox Picone, PictureBox Pictwo, int offset)
        {
            if (Picone.Bounds.IntersectsWith(Pictwo.Bounds))
            {
                Picone.Left = offset;
                int x = j[ran.Next(j.Length)];
                int y = j[ran.Next(j.Length)];

                ballxSpeed = (ballxSpeed < 0) ? x : -x;
                ballySpeed = (ballySpeed < 0) ? y : -y;  
            }
        }

        private void ResetBall()
        {
            ball.Location = new Point(this.ClientSize.Width / 2, this.ClientSize.Height / 2);
            ballxSpeed = ran.Next(2) == 0 ? 4 : -4; 
            ballySpeed = ran.Next(2) == 0 ? 4 : -4;
        }

        private void GameOver(string message)
        {
            GameTimmer.Stop();
            MessageBox.Show(message, "Game Over");

            computerScore = 0;
            playerScore = 0;

            ResetBall();

            Player.Location = new Point(10, this.ClientSize.Height / 2 - Player.Height / 2);
            enemy.Location = new Point(this.ClientSize.Width - 20, this.ClientSize.Height / 2 - enemy.Height / 2);

            GameTimmer.Start();
        }
    }
}
