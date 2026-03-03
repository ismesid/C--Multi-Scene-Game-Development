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
    public partial class Game3Scene : Form
    {
        private MainScene mainScene;
        public Game3Scene(MainScene mainScene)
        {
            InitializeComponent();
            this.mainScene = mainScene;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        private Image normal_start_Image;
        private Image dark_start_Image;
        private Image normal_back_Image;
        private Image dark_back_Image;

        private void Game3Scene_Load(object sender, EventArgs e)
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

            game3_rule.Text = "身為稱職的清華人必須知道的小知識\n快來證明你是真正的清華人！";
            game3_rule.ForeColor = Color.Black;
            game3_rule.BackColor = Color.Transparent;
            game3_rule.Location = new Point(500, 450);
            game3_rule.TextAlign = ContentAlignment.MiddleCenter;
            ResizeFontByBackgroundImage(bg);
            game3_rule.Size = TextRenderer.MeasureText(game3_rule.Text, game3_rule.Font);  // 重新測量實際大小
            CenterControl(game3_rule);
            this.Controls.Add(game3_rule);

            string basePath = Application.StartupPath;
            string normal_start_Path = Path.Combine(basePath, "Asset", "start_button_blacktext.png");
            string dark_start_Path = Path.Combine(basePath, "Asset", "start_button_dark_blacktext.png");

            if (File.Exists(normal_start_Path) && File.Exists(dark_start_Path))
            {
                normal_start_Image = Image.FromFile(normal_start_Path);
                dark_start_Image = Image.FromFile(dark_start_Path);

                start_button.Size = new Size(250, 103);
                start_button.Image = normal_start_Image;
                start_button.SizeMode = PictureBoxSizeMode.StretchImage;
                start_button.BackColor = Color.Transparent;
                start_button.Location = new Point(1135, 720);

                start_button.MouseEnter += (s, e2) => start_button.Image = dark_start_Image;
                start_button.MouseLeave += (s, e2) => start_button.Image = normal_start_Image;

                this.Controls.Add(start_button);
            }

            string normal_back_Path = Path.Combine(basePath, "Asset", "back_button.png");
            string dark_back_Path = Path.Combine(basePath, "Asset", "back_button_dark.png");

            if (File.Exists(normal_back_Path) && File.Exists(dark_back_Path))
            {
                normal_back_Image = Image.FromFile(normal_back_Path);
                dark_back_Image = Image.FromFile(dark_back_Path);

                back_button.Size = new Size(255, 95);
                back_button.Image = normal_back_Image;
                back_button.SizeMode = PictureBoxSizeMode.StretchImage;
                back_button.BackColor = Color.Transparent;
                back_button.Location = new Point(535, 720);

                back_button.MouseEnter += (s, e2) => back_button.Image = dark_back_Image;
                back_button.MouseLeave += (s, e2) => back_button.Image = normal_back_Image;

                this.Controls.Add(back_button);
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
            float baseFontSize = 20f;

            // 計算新字體大小
            float newFontSize = baseFontSize * scale;

            // 限制字體大小範圍（可根據需求調整）
            newFontSize = Math.Max(12f, Math.Min(newFontSize, 36f));

            // 套用新字體
            game3_rule.Font = new Font("Kristen ITC", newFontSize, FontStyle.Bold);
        }
        private void CenterControl(Control control)
        {
            control.Location = new Point(
                (this.ClientSize.Width - control.Width) / 2,
                (this.ClientSize.Height - control.Height) / 2
            );
        }

        private void back_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayBackClick();
            this.Close();
            mainScene.Show();
        }

        private void start_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();
            MainScene.game3Played = true;
            Game3PlayScene game3PlayScene = new Game3PlayScene(mainScene);
            game3PlayScene.Show();
            this.Hide();
        }
    }
}
