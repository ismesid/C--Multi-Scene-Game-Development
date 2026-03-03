using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using final_game;
using static final_game.IntroductionScene;
using WMPLib;

namespace final_game
{
    public partial class StartScene : Form
    {
        public StartScene()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        private Image normalImage;
        private Image darkImage;

        private void StartScene_Load(object sender, EventArgs e)
        {

            string start_scene_imagePath = Path.Combine(Application.StartupPath, "Asset", "start_page.PNG");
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
            string normalPath = Path.Combine(basePath, "Asset", "start_button_blacktext.png");
            string darkPath = Path.Combine(basePath, "Asset", "start_button_dark_blacktext.png");

            if (File.Exists(normalPath) && File.Exists(darkPath))
            {
                normalImage = Image.FromFile(normalPath);
                darkImage = Image.FromFile(darkPath);

                // 使用 PictureBox 作為按鈕
                start_button.Size = new Size(250, 103);
                start_button.Image = normalImage;
                start_button.SizeMode = PictureBoxSizeMode.StretchImage;
                start_button.BackColor = Color.Transparent;
                start_button.Location = new Point(835, 720); // 自行調整位置

                // 滑鼠事件
                start_button.MouseEnter += (s, e2) => start_button.Image = darkImage;
                start_button.MouseLeave += (s, e2) => start_button.Image = normalImage;
                //start_button.Click += (s, e2) => MessageBox.Show("Start clicked!");

                this.Controls.Add(start_button);
            }

            SoundHelper.PlayBackground(BackgroundMusicType.Start);

            /*
            string musicPath = Path.Combine(Application.StartupPath, "Asset", "StartScene_Music.wav");
            if (File.Exists(musicPath))
            {
                MusicPlayer.PlayLoop(musicPath);
            }
            else
            {
                MessageBox.Show("找不到音樂檔案：" + musicPath);
            }*/

        }

        private void start_button_Click(object sender, EventArgs e)
        {
            SoundHelper.PlayStartClick();
            IntroductionScene introductionScene = new IntroductionScene(); // 建立 MainScene 實例
            introductionScene.Show();                      // 顯示 MainScene
            this.Hide();                           // 隱藏 StartScene（或用 this.Close(); 若你不需要回到 StartScene）
        }

    }

    public enum BackgroundMusicType
    {
        Start,
        Main,
        Win,
        Lose
    }

    public static class SoundHelper
    {
        // 資源資料夾路徑
        private static readonly string AssetFolder = Path.Combine(Application.StartupPath, "Asset");

        // 背景音路徑
        private static readonly string StartMusicPath = Path.Combine(AssetFolder, "StartScene_Music.wav");
        private static readonly string MainMusicPath = Path.Combine(AssetFolder, "MainScene_Music.wav");
        private static readonly string WinMusicPath = Path.Combine(AssetFolder, "win.wav");
        private static readonly string LoseMusicPath = Path.Combine(AssetFolder, "lose.wav");

        // 短音效路徑
        private static readonly string StartClickPath = Path.Combine(AssetFolder, "start_sound.wav");
        private static readonly string BackClickPath = Path.Combine(AssetFolder, "back_sound.wav");

        // WMP COM player for background
        private static WindowsMediaPlayer _bgPlayer;

        // SoundPlayer for effects
        private static readonly SoundPlayer _startPlayer = new SoundPlayer(StartClickPath);
        private static readonly SoundPlayer _backPlayer = new SoundPlayer(BackClickPath);

        // 靜態建構：Load 一次到記憶體
        static SoundHelper()
        {
            if (File.Exists(StartClickPath)) _startPlayer.Load();
            if (File.Exists(BackClickPath)) _backPlayer.Load();
        }

        /// 播放並迴圈背景音（切換 type 時自動 Stop 再重播）
        public static void PlayBackground(BackgroundMusicType type)
        {
            StopBackground();

            string path = type switch
            {
                BackgroundMusicType.Start => StartMusicPath,
                BackgroundMusicType.Main => MainMusicPath,
                BackgroundMusicType.Win => WinMusicPath,
                BackgroundMusicType.Lose => LoseMusicPath,
                _ => null
            };

            if (path == null || !File.Exists(path))
            {
                MessageBox.Show($"找不到背景音樂：{path}");
                return;
            }

            _bgPlayer = new WindowsMediaPlayer
            {
                URL = path
            };
            _bgPlayer.settings.setMode("loop", true);
            _bgPlayer.controls.play();
        }

        /// 停止背景音
        public static void StopBackground()
        {
            if (_bgPlayer != null)
            {
                _bgPlayer.controls.stop();
                _bgPlayer = null;
            }
        }

        /// 播放一次 Start 按鈕音效
        public static void PlayStartClick() => _startPlayer.Play();

        /// 播放一次 Back 按鈕音效
        public static void PlayBackClick() => _backPlayer.Play();
    }
}
