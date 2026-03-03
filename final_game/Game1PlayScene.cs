using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace final_game
{
    public partial class Game1PlayScene : Form
    {
        private System.Windows.Forms.Timer game1Timer = new System.Windows.Forms.Timer();
        List<Button> allButtons = new List<Button>();
        List<Button> flippedCards = new List<Button>();
        private System.Windows.Forms.Timer flipBackTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer countdownTimer = new System.Windows.Forms.Timer();
        int timeLeft = 20;
        int score = 0;
        private MainScene mainScene;

        Dictionary<int, Image> imageMap = new Dictionary<int, Image>();
        Image BackImage;
        private Label gameOverLabel;
        private bool gameOver = false;
        private Label enterLabel;

        public Game1PlayScene(MainScene mainScene)
        {
            InitializeComponent();
            this.mainScene = mainScene;

            // === 設定全螢幕 ===
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            LoadImages();
            InitializeTimers();
            setupButtons();
            ResetGame();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.KeyPreview = true;
            this.KeyDown += Game1PlayScene_KeyDown;
            this.Focus();

            // Resize 時自動調整卡片排版
            this.Resize += (s, e) => ResizeCards();
        }

        private void Game1PlayScene_Load(object sender, EventArgs e)
        {
            string bgPath = Path.Combine(Application.StartupPath, "Asset", "game1_background.jpg");
            if (File.Exists(bgPath))
            {
                this.BackgroundImage = Image.FromFile(bgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + bgPath);
            }
        }

        void LoadImages()
        {
            for (int i = 1; i <= 6; i++)
            {
                imageMap[i] = Image.FromFile($"{i}.jpg");
            }
            BackImage = Image.FromFile("card_background.jpg");
        }

        void setupButtons()
        {
            allButtons.AddRange(new Button[]
            {
                card1, card2, card3,
                card4, card5, card6,
                card7, card8, card9,
                card10, card11, card12,
            });

            foreach (Button btn in allButtons)
            {
                btn.Click += Card_Click;
                btn.BackgroundImageLayout = ImageLayout.Stretch;
                btn.FlatStyle = FlatStyle.Flat;
            }

            ResizeCards();
        }

        void ResizeCards()
        {
            // 中央區域的比例邊界（依背景圖比例計算）
            double leftRightRatio = 154.0 / 1364;
            double topRatio = 110.0 / 768;
            double bottomRatio = 165.0 / 768;

            int leftMargin = (int)(this.ClientSize.Width * leftRightRatio);
            int rightMargin = leftMargin;
            int topMargin = (int)(this.ClientSize.Height * topRatio);
            int bottomMargin = (int)(this.ClientSize.Height * bottomRatio);

            int availableWidth = this.ClientSize.Width - leftMargin - rightMargin;
            int availableHeight = this.ClientSize.Height - topMargin - bottomMargin;

            int columns = 4;
            int rows = 3;

            int spacing = 30; // 卡片之間的間距

            int maxCardWidth = (availableWidth - spacing * (columns - 1)) / columns;
            int maxCardHeight = (availableHeight - spacing * (rows - 1)) / rows;

            double targetAspectRatio = 3.0 / 4.0;

            int cardWidth = maxCardWidth;
            int cardHeight = (int)(cardWidth / targetAspectRatio);

            if ((cardHeight + spacing) * rows - spacing > availableHeight)
            {
                cardHeight = maxCardHeight;
                cardWidth = (int)(cardHeight * targetAspectRatio);
            }

            int totalCardsWidth = cardWidth * columns + spacing * (columns - 1);
            int totalCardsHeight = cardHeight * rows + spacing * (rows - 1);

            int startX = (this.ClientSize.Width - totalCardsWidth) / 2;
            int startY = (this.ClientSize.Height - totalCardsHeight) / 2 - 60;

            startX -= 100; // 整體向左偏移 20px

            for (int i = 0; i < allButtons.Count; i++)
            {
                int row = i / columns;
                int col = i % columns;

                Button btn = allButtons[i];
                btn.Size = new Size(cardWidth, cardHeight);
                btn.Location = new Point(startX + col * (cardWidth + spacing), startY + row * (cardHeight + spacing));
            }

            // 調整剩餘時間 Label 位置（右側但略微向上）
            if (lblTime != null)
            {
                int labelWidth = 200;
                int labelHeight = 40;
                int labelSpacing = 20;

                int rightEdgeOfCards = startX + totalCardsWidth;
                int labelX = rightEdgeOfCards + labelSpacing;
                int labelY = startY + (totalCardsHeight - labelHeight) / 2 - 500; // 向上移動 50px

                lblTime.Location = new Point(labelX, labelY);
                lblTime.Size = new Size(labelWidth, labelHeight);
                lblTime.BackColor = Color.Transparent;
                lblTime.ForeColor = Color.Black;
                lblTime.BringToFront();
            }
        }

        void InitializeTimers()
        {
            flipBackTimer.Interval = 1000;
            flipBackTimer.Tick += (s, e) =>
            {
                foreach (var btn in flippedCards)
                {
                    btn.BackgroundImage = BackImage;
                }
                flippedCards.Clear();
                flipBackTimer.Stop();
            };

            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        void ResetGame()
        {
            flippedCards.Clear();
            timeLeft = 20;
            lblTime.Text = $"剩餘時間：{timeLeft} 秒";
            countdownTimer.Stop();
            countdownTimer.Start();
            InitializedCards();
        }

        void InitializedCards()
        {
            List<int> CardValues = new List<int>();
            for (int i = 1; i <= 6; i++)
            {
                CardValues.Add(i);
                CardValues.Add(i);
            }

            Random rand = new Random();
            CardValues = CardValues.OrderBy(x => rand.Next()).ToList();

            for (int i = 0; i < allButtons.Count; i++)
            {
                Button btn = allButtons[i];
                btn.Tag = CardValues[i];
                btn.BackgroundImage = BackImage;
                btn.Enabled = true;
            }
        }

        void Card_Click(object sender, EventArgs e)
        {
            if (gameOver || flippedCards.Count >= 2) return;

            Button clicked = sender as Button;
            if (clicked.BackgroundImage != BackImage) return;

            int cardNumber = (int)clicked.Tag;
            clicked.BackgroundImage = imageMap[cardNumber];
            flippedCards.Add(clicked);

            if (flippedCards.Count == 2)
            {
                Button first = flippedCards[0];
                Button second = flippedCards[1];

                if (first.Tag.Equals(second.Tag))
                {
                    flippedCards.Clear();
                    CheckWin();
                }
                else
                {
                    flipBackTimer.Start();
                }
            }
        }

        private void Game1PlayScene_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver && e.KeyCode == Keys.Enter)
            {
                if (mainScene != null)
                {
                    mainScene.UpdateGame1Score(score);
                    mainScene.Show();
                    this.Close();
                }
            }
        }

        void CountdownTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = $"剩餘時間:{timeLeft}秒";

            if (timeLeft <= 0)
            {
                countdownTimer.Stop();
                score = 0;
                ShowGameOver();
            }
        }

        void CheckWin()
        {
            bool allMatched = allButtons.All(btn => btn.BackgroundImage != BackImage);
            if (allMatched)
            {
                countdownTimer.Stop();

                if (timeLeft >= 10)
                    score = 100;
                else if (timeLeft >= 8)
                    score = 90;
                else if (timeLeft >= 5)
                    score = 80;
                else
                    score = 60;

                ShowGameOver();
            }
        }

        private void ShowGameOver()
        {
            gameOver = true;
            foreach (Button btn in allButtons)
            {
                int cardNumber = (int)btn.Tag;
                btn.BackgroundImage = imageMap[cardNumber];
                btn.Enabled = false;
            }

            if (gameOverLabel == null)
            {
                gameOverLabel = new Label();
                gameOverLabel.AutoSize = false;
                gameOverLabel.Size = new Size(800, 100);
                gameOverLabel.Font = lblTime.Font;
                gameOverLabel.ForeColor = Color.Black;
                gameOverLabel.BackColor = Color.Transparent;
                gameOverLabel.Location = new Point(lblTime.Location.X, lblTime.Location.Y + lblTime.Height + 110);
                gameOverLabel.TextAlign = ContentAlignment.MiddleLeft;
                this.Controls.Add(gameOverLabel);
                gameOverLabel.BringToFront();
            }
            gameOverLabel.Text = $"分數：{score}";

            if (enterLabel == null)
            {
                enterLabel = new Label();
                enterLabel.AutoSize = false;
                enterLabel.Size = new Size(800, 100);
                enterLabel.Font = lblTime.Font;
                enterLabel.ForeColor = Color.Black;
                enterLabel.BackColor = Color.Transparent;
                enterLabel.Location = new Point(gameOverLabel.Location.X, gameOverLabel.Location.Y + gameOverLabel.Height + 110);
                enterLabel.TextAlign = ContentAlignment.MiddleLeft;
                this.Controls.Add(enterLabel);
                enterLabel.BringToFront();
            }
            enterLabel.Text = "按Enter返回主選單";

            countdownTimer.Stop();
            flipBackTimer.Stop();
            this.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gameOver && keyData == Keys.Enter)
            {
                if (mainScene != null)
                {
                    mainScene.UpdateGame1Score(score);
                    mainScene.Show();
                    this.Close();
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}