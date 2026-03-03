namespace final_game
{
    partial class Game2PlayScene
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            game2Timer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // game2Timer
            // 
            game2Timer.Tick += game2TimerEvent;
            // 
            // Game2PlayScene
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.flybird_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(963, 976);
            DoubleBuffered = true;
            Name = "Game2PlayScene";
            Text = "Game2PlayScene";
            Load += Game2PlayScene_Load;
            KeyDown += gamekeyisdown;
            KeyUp += gamekeysiup;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer game2Timer;
    }
}