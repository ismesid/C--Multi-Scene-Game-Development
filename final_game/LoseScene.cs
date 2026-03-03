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
using System.Diagnostics;

namespace final_game
{
    public partial class LoseScene : Form
    {
        private PictureBox exitButton;
        private Image exitNormalImage;
        private Image exitDarkImage;

        public LoseScene()
        {
            SoundHelper.PlayBackground(BackgroundMusicType.Lose);
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.KeyPreview = true;
            this.KeyDown += LoseScene_KeyDown;
            this.Focus();
            InitializeButton();
        }

        private void InitializeButton()
        {
            string basePath = Application.StartupPath;
            string exitNormalPath = Path.Combine(basePath, "Asset", "ExitButton.png");
            string exitDarkPath = Path.Combine(basePath, "Asset", "ExitButton_Dark.png");

            if (File.Exists(exitNormalPath) && File.Exists(exitDarkPath))
            {
                exitNormalImage = Image.FromFile(exitNormalPath);
                exitDarkImage = Image.FromFile(exitDarkPath);

                exitButton = new PictureBox();
                exitButton.Size = new Size(200, 80);
                exitButton.Image = exitNormalImage;
                exitButton.SizeMode = PictureBoxSizeMode.StretchImage;
                exitButton.BackColor = Color.Transparent;
                exitButton.Location = new Point(1300, 400);
                exitButton.Click += ExitButton_Click;
                exitButton.MouseEnter += (s, e) => exitButton.Image = exitDarkImage;
                exitButton.MouseLeave += (s, e) => exitButton.Image = exitNormalImage;
                this.Controls.Add(exitButton);
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayBackClick();
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.cac.edu.tw/apply114/index.php",
                UseShellExecute = true
            });
            Application.Exit();
        }

        private void LoseScene_Load_1(object sender, EventArgs e)
        {
            string lose_scene_imagePath = Path.Combine(Application.StartupPath, "Asset", "lose_scene.jpg");
            if (File.Exists(lose_scene_imagePath))
            {
                Image bg = Image.FromFile(lose_scene_imagePath);
                this.ClientSize = bg.Size;
                this.BackgroundImage = bg;
                this.BackgroundImageLayout = ImageLayout.None;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + lose_scene_imagePath);
            }
        }

        private void LoseScene_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.cac.edu.tw/apply114/index.php",
                    UseShellExecute = true
                });
                Application.Exit();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.cac.edu.tw/apply114/index.php",
                    UseShellExecute = true
                });
                Application.Exit();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
