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
    public partial class MainScene : Form
    {
        public MainScene()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        private Image normal1Image;
        private Image dark1Image;
        private Image normal2Image;
        private Image dark2Image;
        private Image normal3Image;
        private Image dark3Image;
        private Image scoreBoardImage;

        public static bool game1Played = false;
        public static bool game2Played = false;
        public static bool game3Played = false;

        private Label averageScoreLabel;

        private System.Windows.Forms.Timer sceneTransitionTimer = new System.Windows.Forms.Timer();

        private void MainScene_Load(object sender, EventArgs e)
        {
            SoundHelper.PlayBackground(BackgroundMusicType.Main);
            string start_scene_imagePath = Path.Combine(Application.StartupPath, "Asset", "main_page.jpg");
            if (File.Exists(start_scene_imagePath))
            {
                Image bg = Image.FromFile(start_scene_imagePath);
                this.ClientSize = bg.Size;
                this.BackgroundImage = bg;
                this.BackgroundImageLayout = ImageLayout.None;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + start_scene_imagePath);
            }

            string basePath = Application.StartupPath;
            string normal1Path = Path.Combine(basePath, "Asset", "game1_button.png");
            string dark1Path = Path.Combine(basePath, "Asset", "game1_button_dark.png");

            if (File.Exists(normal1Path) && File.Exists(dark1Path))
            {
                normal1Image = Image.FromFile(normal1Path);
                dark1Image = Image.FromFile(dark1Path);

                // 使用 PictureBox 作為按鈕
                game1_button.Size = new Size(375, 250);
                game1_button.Image = normal1Image;
                game1_button.SizeMode = PictureBoxSizeMode.StretchImage;
                game1_button.BackColor = Color.Transparent;
                game1_button.Location = new Point(1155, 590); // 自行調整位置

                // 滑鼠事件
                game1_button.MouseEnter += (s, e2) => game1_button.Image = dark1Image;
                game1_button.MouseLeave += (s, e2) => game1_button.Image = normal1Image;
                //game1_button.Click += (s, e2) => MessageBox.Show("1 clicked!");

                this.Controls.Add(game1_button);
            }

            string normal2Path = Path.Combine(basePath, "Asset", "game2_button.png");
            string dark2Path = Path.Combine(basePath, "Asset", "game2_button_dark.png");

            if (File.Exists(normal2Path) && File.Exists(dark2Path))
            {
                normal2Image = Image.FromFile(normal2Path);
                dark2Image = Image.FromFile(dark2Path);

                // 使用 PictureBox 作為按鈕
                game2_button.Size = new Size(147, 211);
                game2_button.Image = normal2Image;
                game2_button.SizeMode = PictureBoxSizeMode.StretchImage;
                game2_button.BackColor = Color.Transparent;
                game2_button.Location = new Point(275, 187); // 自行調整位置

                // 滑鼠事件
                game2_button.MouseEnter += (s, e2) => game2_button.Image = dark2Image;
                game2_button.MouseLeave += (s, e2) => game2_button.Image = normal2Image;
                //game2_button.Click += (s, e2) => MessageBox.Show("2 clicked!");

                this.Controls.Add(game2_button);
            }

            string normal3Path = Path.Combine(basePath, "Asset", "game3_button.png");
            string dark3Path = Path.Combine(basePath, "Asset", "game3_button_dark.png");

            if (File.Exists(normal3Path) && File.Exists(dark3Path))
            {
                normal3Image = Image.FromFile(normal3Path);
                dark3Image = Image.FromFile(dark3Path);

                // 使用 PictureBox 作為按鈕
                game3_button.Size = new Size(131, 146);
                game3_button.Image = normal3Image;
                game3_button.SizeMode = PictureBoxSizeMode.StretchImage;
                game3_button.BackColor = Color.Transparent;
                game3_button.Location = new Point(767, 177); // 自行調整位置

                // 滑鼠事件
                game3_button.MouseEnter += (s, e2) => game3_button.Image = dark3Image;
                game3_button.MouseLeave += (s, e2) => game3_button.Image = normal3Image;
                game3_button.Click += game3_button_Click; // 添加點擊事件

                this.Controls.Add(game3_button);
            }

            string scoreBoardPath = Path.Combine(basePath, "Asset", "scorebroad.png");
            if (File.Exists(scoreBoardPath))
            {
                scoreBoardImage = Image.FromFile(scoreBoardPath);
                
                scoreBroad.Size = new Size(420, 300);
                scoreBroad.Image = scoreBoardImage;
                scoreBroad.SizeMode = PictureBoxSizeMode.StretchImage;
                scoreBroad.BackColor = Color.Transparent;
                scoreBroad.Location = new Point(1307, 37); // 自行調整位置

                this.Controls.Add(scoreBroad);
            }

            // 初始化分數顯示
            if (game1ScoreLabel != null)
            {
                game1ScoreLabel.Text = $"Score: {game1Score}";
                game1ScoreLabel.BringToFront();
            }
            if (game2ScoreLabel != null)
            {
                game2ScoreLabel.Text = $"Score: {game2Score}";
                game2ScoreLabel.BringToFront();
            }
        }

        private void game1_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();

            if (!game1Played)
            {
                Game1Scene game1Scene = new Game1Scene(this); 
                game1Scene.Show();                      
                this.Hide();
                if (game1Played)
                {
                    game1_button.Image = dark1Image;
                    game1_button.Enabled = false;
                }
            }
        }

        private void game2_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();

            if (!game2Played)
            {
                Game2Scene game2Scene = new Game2Scene(this);
                game2Scene.Show();
                this.Hide();
                if (game2Played)
                {
                    game2_button.Image = dark2Image;
                    game2_button.Enabled = false;
                }
                
            }
        }

        private int game1Score = 0;
        private int game2Score = 0;
        private int game3Score = 0;
        private Label game1ScoreLabel;
        private Label game2ScoreLabel;
        private Label game3ScoreLabel;

        private void UpdateAverageScore()
        {
            if (game1Played && game2Played && game3Played)
            {
                if (averageScoreLabel == null)
                {
                    averageScoreLabel = new Label();
                    averageScoreLabel.AutoSize = false;
                    averageScoreLabel.Size = new Size(250, 40);
                    averageScoreLabel.Font = new Font("Times New Roman", 14, FontStyle.Bold);
                    averageScoreLabel.ForeColor = Color.Black;
                    averageScoreLabel.BackColor = Color.Khaki;
                    averageScoreLabel.Location = new Point(1375, game3ScoreLabel.Bottom + 60);
                    averageScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
                    this.Controls.Add(averageScoreLabel);
                }
                double average = (game1Score + game2Score + game3Score) / 3.0;
                averageScoreLabel.Text = $"Average: {average:F1}";
                averageScoreLabel.BringToFront();
                 
                // 設置場景切換計時器
                sceneTransitionTimer.Interval = 3000; // 3秒
                sceneTransitionTimer.Tick -= SceneTransitionTimer_Tick;
                sceneTransitionTimer.Tick += SceneTransitionTimer_Tick;
                sceneTransitionTimer.Start();
            }
        }

        private void SceneTransitionTimer_Tick(object sender, EventArgs e)
        {
            sceneTransitionTimer.Stop();
            double average = (game1Score + game2Score + game3Score) / 3.0;
            
            if (average >= 60)
            {
                WinScene winScene = new WinScene();
                winScene.Show();
            }
            else
            {
                LoseScene loseScene = new LoseScene();
                loseScene.Show();
            }
            this.Hide();
        }

        public void UpdateGame1Score(int score)
        {
            game1Score = score;
            if (game1ScoreLabel == null)
            {
                game1ScoreLabel = new Label();
                game1ScoreLabel.AutoSize = false;
                game1ScoreLabel.Size = new Size(80, 40);
                game1ScoreLabel.Font = new Font("Times New Roman", 14, FontStyle.Bold);
                game1ScoreLabel.ForeColor = Color.Black;
                game1ScoreLabel.BackColor = Color.Khaki;
                game1ScoreLabel.Location = new Point(1540, 120);
                game1ScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(game1ScoreLabel);
                game1ScoreLabel.BringToFront();
            }
            game1ScoreLabel.Text = game1Score.ToString();
            game1ScoreLabel.BringToFront();
            game1Played = true;
            game1_button.Image = dark1Image;
            game1_button.Enabled = false;
            UpdateAverageScore();
        }

        public void UpdateGame2Score(int score)
        {
            game2Score = score;
            if (game2ScoreLabel == null)
            {
                game2ScoreLabel = new Label();
                game2ScoreLabel.AutoSize = false;
                game2ScoreLabel.Size = new Size(80, 40);
                game2ScoreLabel.Font = new Font("Times New Roman", 14, FontStyle.Bold);
                game2ScoreLabel.ForeColor = Color.Black;
                game2ScoreLabel.BackColor = Color.Khaki;
                game2ScoreLabel.Location = new Point(1540, 190);
                game2ScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(game2ScoreLabel);
                game2ScoreLabel.BringToFront();
            }
            game2ScoreLabel.Text = game2Score.ToString();
            game2ScoreLabel.BringToFront();
            game2Played = true;
            game2_button.Image = dark2Image;
            game2_button.Enabled = false;
            UpdateAverageScore();
        }

        public void UpdateGame3Score(int score)
        {
            game3Score = score;
            if (game3ScoreLabel == null)
            {
                game3ScoreLabel = new Label();
                game3ScoreLabel.Size = new Size(80, 40);
                game3ScoreLabel.Font = new Font("Times New Roman", 14, FontStyle.Bold);
                game3ScoreLabel.ForeColor = Color.Black;
                game3ScoreLabel.BackColor = Color.Khaki;
                game3ScoreLabel.Location = new Point(1540, 260);
                game3ScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(game3ScoreLabel);
            }
            game3ScoreLabel.Text = game3Score.ToString();
            game3ScoreLabel.BringToFront();
            game3Played = true;
            game3_button.Image = dark3Image;
            game3_button.Enabled = false;
            UpdateAverageScore();
        }

        private void game3_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();

            if (!game3Played)
            {
                Game3Scene game3Scene = new Game3Scene(this);
                game3Scene.Show();
                this.Hide();
                if (game3Played)
                {
                    game3_button.Image = dark3Image;
                    game3_button.Enabled = false;
                }
            }
        }
    }

}
