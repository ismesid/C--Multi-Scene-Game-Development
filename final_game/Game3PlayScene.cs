using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace final_game
{
    public partial class Game3PlayScene : Form
    {
        private MainScene mainScene;
        private System.Windows.Forms.Timer questionTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
        private bool gameOver = false;
        private int score = 0;
        private int timeLeft = 8;
        private int currentQuestionIndex = 0;
        private int totalScore = 0;
        private List<Question> questionPool = new List<Question>();

        class Question
        {
            public string Text;
            public string[] Options;
            public int CorrectIndex;
        }

        public Game3PlayScene(MainScene mainScene)
        {
            InitializeComponent();
            this.mainScene = mainScene;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.KeyPreview = true;
            this.KeyDown += Game3PlayScene_KeyDown;
            this.Focus();

            // 為選項設定編號
            btnOption1.Tag = 0;
            btnOption2.Tag = 1;
            btnOption3.Tag = 2;

            InitGame();
        }

        private float xScale = 1f, yScale = 1f, fontScale = 0.8f;
        private Size originalFormSize;

        private void Game3PlayScene_Load(object sender, EventArgs e)
        {
            string game3_background_imagePath = Path.Combine(Application.StartupPath, "Asset", "game3_background.png");
            if (File.Exists(game3_background_imagePath))
            {
                Image bg = Image.FromFile(game3_background_imagePath);
                this.ClientSize = bg.Size;
                this.BackgroundImage = bg;
                this.BackgroundImageLayout = ImageLayout.None;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;

                originalFormSize = new Size(1920, 1152); // 預設設計尺寸
                xScale = (float)this.ClientSize.Width / originalFormSize.Width;
                yScale = (float)this.ClientSize.Height / originalFormSize.Height;
                fontScale = (xScale + yScale) / 2f;

                ApplyScaling(this.Controls);
                CenterUIElements(); //新增這一行
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + game3_background_imagePath);
            }
        }

        // 遞迴調整所有控制項的位置、大小與字體
        private void ApplyScaling(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // 調整位置與大小
                control.Location = new Point((int)(control.Location.X * xScale), (int)(control.Location.Y * yScale));
                control.Size = new Size((int)(control.Size.Width * xScale), (int)(control.Size.Height * yScale));

                // 調整字體大小
                float newFontSize = control.Font.Size * fontScale;
                control.Font = new Font(control.Font.FontFamily, newFontSize, control.Font.Style);

                // 遞迴子控制項
                if (control.HasChildren)
                {
                    ApplyScaling(control.Controls);
                }
            }
        }

        private void CenterUIElements()
        {
            // 中心 X 軸
            int centerX = this.ClientSize.Width / 2;

            // 問題置中，最大寬度限制
            lblQuestion.AutoSize = true;
            lblQuestion.MaximumSize = new Size(this.ClientSize.Width - 100, 0);
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestion.Location = new Point(centerX - lblQuestion.Width / 2, this.ClientSize.Height / 4 + 100);

            // 三個按鈕垂直置中排列
            int spacing = 50;
            int totalHeight = btnOption1.Height * 3 + spacing * 2;
            int startY = lblQuestion.Bottom + 135;

            btnOption1.Location = new Point(centerX - btnOption1.Width / 2, startY);
            btnOption2.Location = new Point(centerX - btnOption2.Width / 2, btnOption1.Bottom + spacing);
            btnOption3.Location = new Point(centerX - btnOption3.Width / 2, btnOption2.Bottom + spacing);

            // 分數在左上角
            lblScore.Location = new Point(250, 65);
            progressBarScore.Location = new Point(lblScore.Right + 20, 70);

            // 時間在右上角
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(this.ClientSize.Width - lblTimer.Width - 220, 65);
        }

        private void InitGame()
        {
            currentQuestionIndex = 0;
            totalScore = 0;
            lblScore.Text = "0";
            lblScore.ForeColor = Color.Red;
            progressBarScore.Value = 0;
            LoadQuestionPool();
            ShowNextQuestion();
        }

        private void LoadQuestionPool()
        {
            questionPool.Clear();

            questionPool.Add(new Question
            {
                Text = "地球是第幾顆行星？",
                Options = new[] { "第一", "第三", "第五" },
                CorrectIndex = 1
            });

            questionPool.Add(new Question
            {
                Text = "台灣最高的山是？",
                Options = new[] { "玉山", "阿里山", "大霸尖山" },
                CorrectIndex = 0
            });

            questionPool.Add(new Question
            {
                Text = "請問我們的感情好像什麼？",
                Options = new[] { "跳樓機", "噴射機", "發射機" },
                CorrectIndex = 0
            });

            questionPool.Add(new Question
            {
                Text = "請問｢工廠實習」的授課教師是以下哪位？",
                Options = new[] { "簡子凡", "梁育禎", "張睿哲" },
                CorrectIndex = 1
            });

            questionPool.Add(new Question
            {
                Text = "請問｢磨豆」的豆花只加一份料是多少錢？",
                Options = new[] { "50", "55", "60" },
                CorrectIndex = 0
            });

            questionPool.Add(new Question
            {
                Text = "請問在RC電路中，電容器C在剛接上電的一瞬間，行為像什麼？",
                Options = new[] { "斷路", "短路", "迴路" },
                CorrectIndex = 1
            });

            questionPool.Add(new Question
            {
                Text = "請問國立清華大學的退學制度為以下何者？",
                Options = new[] { "雙二一", "爽而已", "單二一" },
                CorrectIndex = 0
            });

            questionPool.Add(new Question
            {
                Text = "請問以下何者並非清華校狗？",
                Options = new[] { "牛排", "巧巧", "爽爽" },
                CorrectIndex = 2
            });

            var rnd = new Random();
            questionPool = questionPool.OrderBy(x => rnd.Next()).Take(4).ToList();
        }

        private void ShowNextQuestion()
        {
            if (currentQuestionIndex >= 4)
            {
                ShowResult();
                return;
            }

            var q = questionPool[currentQuestionIndex];
            lblQuestion.Text = q.Text;
            btnOption1.Text = q.Options[0];
            btnOption2.Text = q.Options[1];
            btnOption3.Text = q.Options[2];

            StartQuestionTimer();
            CenterUIElements(); //新增
        }

        private void StartQuestionTimer()
        {
            timeLeft = 8;
            lblTimer.Text = timeLeft.ToString();
            questionTimer.Interval = 1000;

            questionTimer.Tick -= QuestionTimer_Tick;
            questionTimer.Tick += QuestionTimer_Tick;

            questionTimer.Start();
        }

        private void QuestionTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTimer.Text = timeLeft.ToString();

            if (timeLeft <= 0)
            {
                lblTimer.Text = $"0";
                questionTimer.Stop();
                AnswerQuestion(-1);
            }
        }

        private void btnOption_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int selected = int.Parse(btn.Tag.ToString());
            AnswerQuestion(selected);
        }

        private void AnswerQuestion(int selectedIndex)
        {
            questionTimer.Stop();

            var q = questionPool[currentQuestionIndex];
            int score = 0;

            if (selectedIndex == q.CorrectIndex)
            {
                score = (int)(25.0 * timeLeft / 8);
            }

            totalScore += score;
            lblScore.Text = $"{totalScore}";
            progressBarScore.Value = totalScore;
            lblScore.ForeColor = totalScore >= 60 ? Color.Green : Color.Red;

            HighlightAnswers(selectedIndex, q.CorrectIndex);

            if (selectedIndex == -1)
                lblQuestion.Text = $"作答時間已到！該題獲得 0 分...";
            else if (selectedIndex == q.CorrectIndex)
                lblQuestion.Text = $"答對了！恭喜獲得 {score} 分！";
            else
                lblQuestion.Text = $"答錯了，該題獲得 0 分...";

            CenterUIElements();

            delayTimer.Interval = 3000;
            delayTimer.Tick -= DelayTimer_Tick;
            delayTimer.Tick += DelayTimer_Tick;
            delayTimer.Start();
        }

        private void HighlightAnswers(int selected, int correct)
        {
            Button[] options = { btnOption1, btnOption2, btnOption3 };

            for (int i = 0; i < options.Length; i++)
            {
                if (i == correct)
                    options[i].BackColor = Color.Green;
                else if (i == selected)
                    options[i].BackColor = Color.Red;
                else
                    options[i].BackColor = SystemColors.Control;
            }
        }

        private void ResetOptionButtonColors()
        {
            btnOption1.BackColor = SystemColors.Control;
            btnOption2.BackColor = SystemColors.Control;
            btnOption3.BackColor = SystemColors.Control;
        }

        private void DelayTimer_Tick(object sender, EventArgs e)
        {
            delayTimer.Stop();
            ResetOptionButtonColors();
            currentQuestionIndex++;
            ShowNextQuestion();
        }

        private void ShowResult()
        {
            gameOver = true;
            score = totalScore;
            lblQuestion.Text = totalScore >= 60 ? $"成功！    總分為{totalScore}    按enter退出" : $"失敗…    總分為{totalScore}    按enter退出";
            CenterUIElements();

            btnOption1.Visible = false;
            btnOption2.Visible = false;
            btnOption3.Visible = false;
            lblTimer.Visible = false;
            progressBarScore.Visible = false;

            CenterUIElements(); // 用來置中 lblQuestion
        }

        private void Game3PlayScene_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver && e.KeyCode == Keys.Enter)
            {
                if (mainScene != null)
                {
                    mainScene.UpdateGame3Score(score);
                    mainScene.Show();
                    this.Close();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gameOver && keyData == Keys.Enter)
            {
                if (mainScene != null)
                {
                    mainScene.UpdateGame3Score(score);
                    mainScene.Show();
                    this.Close();
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
