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
    public partial class WinScene : Form
    {
        private PictureBox restartButton;
        private PictureBox exitButton;
        private Image restartNormalImage;
        private Image restartDarkImage;
        private Image exitNormalImage;
        private Image exitDarkImage;

        public WinScene()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.KeyPreview = true;
            this.KeyDown += WinScene_KeyDown;
            this.Focus();
            InitializeButtons();
        }

        private void InitializeButtons()
        {
            string basePath = Application.StartupPath;
            string restartNormalPath = Path.Combine(basePath, "Asset", "AgainButton.png");
            string restartDarkPath = Path.Combine(basePath, "Asset", "AgainButton_Dark.png");
            string exitNormalPath = Path.Combine(basePath, "Asset", "ExitButton.png");
            string exitDarkPath = Path.Combine(basePath, "Asset", "ExitButton_Dark.png");

            if (File.Exists(restartNormalPath) && File.Exists(restartDarkPath))
            {
                restartNormalImage = Image.FromFile(restartNormalPath);
                restartDarkImage = Image.FromFile(restartDarkPath);

                restartButton = new PictureBox();
                restartButton.Size = new Size(200, 80);
                restartButton.Image = restartNormalImage;
                restartButton.SizeMode = PictureBoxSizeMode.StretchImage;
                restartButton.BackColor = Color.Transparent;
                restartButton.Location = new Point(1650, 120);
                restartButton.Click += RestartButton_Click;
                restartButton.MouseEnter += (s, e) => restartButton.Image = restartDarkImage;
                restartButton.MouseLeave += (s, e) => restartButton.Image = restartNormalImage;
                this.Controls.Add(restartButton);
            }

            if (File.Exists(exitNormalPath) && File.Exists(exitDarkPath))
            {
                exitNormalImage = Image.FromFile(exitNormalPath);
                exitDarkImage = Image.FromFile(exitDarkPath);

                exitButton = new PictureBox();
                exitButton.Size = new Size(200, 80);
                exitButton.Image = exitNormalImage;
                exitButton.SizeMode = PictureBoxSizeMode.StretchImage;
                exitButton.BackColor = Color.Transparent;
                exitButton.Location = new Point(1650, 20);
                exitButton.Click += ExitButton_Click;
                exitButton.MouseEnter += (s, e) => exitButton.Image = exitDarkImage;
                exitButton.MouseLeave += (s, e) => exitButton.Image = exitNormalImage;
                this.Controls.Add(exitButton);
            }
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();
            Application.Restart();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayBackClick();
            Application.Exit();
        }

        private void WinScene_Load_1(object sender, EventArgs e)
        {
            SoundHelper.PlayBackground(BackgroundMusicType.Win);
            string win_scene_imagePath = Path.Combine(Application.StartupPath, "Asset", "win_scene.png");
            if (File.Exists(win_scene_imagePath))
            {
                Image bg = Image.FromFile(win_scene_imagePath);
                this.ClientSize = bg.Size;
                this.BackgroundImage = bg;
                this.BackgroundImageLayout = ImageLayout.None;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                MessageBox.Show("找不到背景圖片：" + win_scene_imagePath);
            }
        }

        private void WinScene_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Application.Exit();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Application.Exit();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
