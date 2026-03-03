using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace final_game
{
    public partial class Game2PlayScene : Form
    {
        Bitmap birdImg, pipeTopImg, pipeBottomImg, groundImg;
        Rectangle birdRect, pipeTopRect, pipeBottomRect, groundRect;
        Rectangle pipeTopRect2, pipeBottomRect2;

        int gravity = 5;
        int pipeSpeed = 6;
        int score = 0;
        bool gameOver = false;
        Random random = new Random();

        bool waitForUserToPressEnter = false;

        public Game2PlayScene()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.SupportsTransparentBackColor, true);
            this.UpdateStyles();

            this.Width = 900;
            this.Height = 1047;

            game2Timer.Interval = 30; // 使用 Designer 中的 Timer
            game2Timer.Tick += game2TimerEvent;
        }

        private void Game2PlayScene_Load(object sender, EventArgs e)
        {
            birdImg = new Bitmap("Asset/Steak.png");
            pipeTopImg = new Bitmap("Asset/pipedown.png");
            pipeBottomImg = new Bitmap("Asset/pipe.png");
            groundImg = new Bitmap("Asset/ground.png");
            this.MaximizeBox = false;
            ResetGame();

            this.Paint += Form_Paint;
            this.KeyDown += gamekeyisdown;
            this.KeyUp += gamekeysiup;

            game2Timer.Start();
        }

        private void ResetGame()
        {
            gravity = 5;
            score = 0;
            gameOver = false;

            birdRect = new Rectangle(64, 393, 120, 115);
            groundRect = new Rectangle(-51, 861, 1101, 121);

            int gap = 250;
            int randomHeight1 = random.Next(-200, 0);
            GenerateFirstGroup(randomHeight1, 0, gap);

            int randomHeight2 = random.Next(-200, 0);
            GenerateSecondGroup(randomHeight2, 500, gap);
        }

        private void GenerateFirstGroup(int randomHeight, int xOffset, int gap)
        {
            pipeTopRect = new Rectangle(this.Width + xOffset, randomHeight, 132, 534);
            pipeBottomRect = new Rectangle(pipeTopRect.X, pipeTopRect.Bottom + gap, 134, 463);
        }

        private void GenerateSecondGroup(int randomHeight, int xOffset, int gap)
        {
            pipeTopRect2 = new Rectangle(this.Width + xOffset, randomHeight, 132, 534);
            pipeBottomRect2 = new Rectangle(pipeTopRect2.X, pipeTopRect2.Bottom + gap, 134, 463);
        }

        private void game2TimerEvent(object sender, EventArgs e)
        {
            if (gameOver) return;

            birdRect.Y += gravity;
            pipeTopRect.X -= pipeSpeed;
            pipeBottomRect.X -= pipeSpeed;
            pipeTopRect2.X -= pipeSpeed;
            pipeBottomRect2.X -= pipeSpeed;

            int gap = 200;

            if (pipeTopRect.Right < 0)
            {
                int randomHeight = random.Next(-200, 0);
                GenerateFirstGroup(randomHeight, pipeTopRect2.X + 500 - this.Width, gap);
                score += 10;
            }

            if (pipeTopRect2.Right < 0)
            {
                int randomHeight = random.Next(-200, 0);
                GenerateSecondGroup(randomHeight, pipeTopRect.X + 500 - this.Width, gap);
                score += 10;
            }

            if (score >= 100 && !gameOver)
            {
                gameOver = true;
                waitForUserToPressEnter = true;
                game2Timer.Stop();
                this.Invalidate(); // 強制重繪以顯示 "Press Enter"
                return;
            }

            if (CheckCollision())
            {
                EndGame();
            }

            if (score > 50)
                pipeSpeed = 8;

            this.Invalidate();
        }

        private bool CheckCollision()
        {
            return birdRect.IntersectsWith(pipeTopRect) ||
                   birdRect.IntersectsWith(pipeBottomRect) ||
                   birdRect.IntersectsWith(pipeTopRect2) ||
                   birdRect.IntersectsWith(pipeBottomRect2) ||
                   birdRect.IntersectsWith(groundRect) ||
                   birdRect.Top < 0;
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.SkyBlue);

            g.DrawImage(pipeTopImg, pipeTopRect);
            g.DrawImage(pipeBottomImg, pipeBottomRect);
            g.DrawImage(pipeTopImg, pipeTopRect2);
            g.DrawImage(pipeBottomImg, pipeBottomRect2);
            g.DrawImage(groundImg, groundRect);
            g.DrawImage(birdImg, birdRect);

            using (Font font = new Font("Kristen ITC", 14, FontStyle.Bold))
            {
                Brush brush = Brushes.Black;
                string text = $"Score: {score}";
                if (gameOver) text += "  Game Over! Press Enter.";
                g.DrawString(text, font, brush, 12, 899);
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !gameOver)
            {
                gravity = -5;
            }
            else if (e.KeyCode == Keys.Enter && (gameOver || waitForUserToPressEnter))
            {
                // 將分數回傳到MainScene並返回
                MainScene mainScene = Application.OpenForms.OfType<MainScene>().FirstOrDefault();
                if (mainScene != null)
                {
                    mainScene.UpdateGame2Score(score);
                    mainScene.Show();
                    this.Close();
                }
            }
        }

        private void gamekeysiup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 5;
            }
        }

        private void EndGame()
        {
            gameOver = true;
            game2Timer.Stop();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            birdImg?.Dispose();
            pipeTopImg?.Dispose();
            pipeBottomImg?.Dispose();
            groundImg?.Dispose();
            base.OnFormClosing(e);
        }
    }
}