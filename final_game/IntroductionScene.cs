using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace final_game
{
    public partial class IntroductionScene : Form
    {
        public IntroductionScene()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        private Image normal_start_Image;
        private Image dark_start_Image;

        private void IntroductionScene_Load(object sender, EventArgs e)
        {
            string game_introduction_imagePath = Path.Combine(Application.StartupPath, "Asset", "game_introduction.png");
            Image bg = Image.FromFile(game_introduction_imagePath);
            if (File.Exists(game_introduction_imagePath))
            {
                this.ClientSize = bg.Size;
                this.BackgroundImage = bg;
                this.BackgroundImageLayout = ImageLayout.None;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + game_introduction_imagePath);
            }

            introduction_rule.Text = "你是一位即將被二一的大學生，命懸一線，只剩最後一次機會拯救你的學期！" +
                "\r\n在這個遊戲中，你必須挑戰三大科目，每科滿分 100 分，最終成績以三科的平均分數計算。\r\n\r\n" +
                "• 超過 60 分：恭喜你擺脫二一，繼續大學人生！\r\n• 60 分以下：很遺憾，你被當了…請準備重修人生！" +
                "\r\n\r\n你能否力挽狂瀾，在壓力中逆風翻盤？快來挑戰，證明你不是被當的料！";
            introduction_rule.ForeColor = Color.Black;
            introduction_rule.BackColor = Color.Transparent;
            introduction_rule.Location = new Point(500, 450);
            introduction_rule.TextAlign = ContentAlignment.MiddleCenter;
            ResizeFontByBackgroundImage(bg);
            introduction_rule.Size = TextRenderer.MeasureText(introduction_rule.Text, introduction_rule.Font);  // 重新測量實際大小
            CenterControl(introduction_rule);
            this.Controls.Add(introduction_rule);

            string basePath = Application.StartupPath;
            string normal_start_Path = Path.Combine(basePath, "Asset", "start_button_blacktext.png");
            string dark_start_Path = Path.Combine(basePath, "Asset", "start_button_dark_blacktext.png");

            if (File.Exists(normal_start_Path) && File.Exists(dark_start_Path))
            {
                normal_start_Image = Image.FromFile(normal_start_Path);
                dark_start_Image = Image.FromFile(dark_start_Path);

                // 使用 PictureBox 作為按鈕
                start_button.Size = new Size(250, 103);
                start_button.Image = normal_start_Image;
                start_button.SizeMode = PictureBoxSizeMode.StretchImage;
                start_button.BackColor = Color.Transparent;
                start_button.Location = new Point(835, 800); // 自行調整位置

                // 滑鼠事件
                start_button.MouseEnter += (s, e2) => start_button.Image = dark_start_Image;
                start_button.MouseLeave += (s, e2) => start_button.Image = normal_start_Image;
                //start_button.Click += (s, e2) => MessageBox.Show("Start clicked!");

                this.Controls.Add(start_button);
            }
        }

        private void ResizeFontByBackgroundImage(Image bgImage)
        {
            // 設計時預設的參考解析度（背景圖原始大小）
            float designWidth = 1920f;
            float designHeight = 1080f;

            // 實際背景圖大小
            float actualWidth = bgImage.Width;
            float actualHeight = bgImage.Height;

            // 計算縮放比例（以較小比例為準，避免超出）
            float scaleX = actualWidth / designWidth;
            float scaleY = actualHeight / designHeight;
            float scale = Math.Min(scaleX, scaleY);

            // 設計時原本的字體大小
            float baseFontSize = 14f;

            // 計算新字體大小
            float newFontSize = baseFontSize * scale;

            // 限制字體大小範圍（可根據需求調整）
            newFontSize = Math.Max(12f, Math.Min(newFontSize, 36f));

            // 套用新字體
            introduction_rule.Font = new Font("Kristen ITC", newFontSize, FontStyle.Bold);
        }
        private void CenterControl(Control control)
        {
            control.Location = new Point(
                (this.ClientSize.Width - control.Width) / 2,
                (this.ClientSize.Height - control.Height) / 2
            );
        }

        private void start_button_Click(object sender, EventArgs e)
        {
            
            SoundHelper.PlayStartClick();
            MainScene mainScene = new MainScene(); // 建立 MainScene 實例
            mainScene.Show();                      // 顯示 MainScene
            this.Hide();
        }

        
    }
}
