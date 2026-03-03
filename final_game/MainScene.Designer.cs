namespace final_game
{
    partial class MainScene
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
            game1_button = new PictureBox();
            game2_button = new PictureBox();
            game3_button = new PictureBox();
            scoreBroad = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)game1_button).BeginInit();
            ((System.ComponentModel.ISupportInitialize)game2_button).BeginInit();
            ((System.ComponentModel.ISupportInitialize)game3_button).BeginInit();
            ((System.ComponentModel.ISupportInitialize)scoreBroad).BeginInit();
            SuspendLayout();
            // 
            // game1_button
            // 
            game1_button.Location = new Point(126, 116);
            game1_button.Margin = new Padding(2, 2, 2, 2);
            game1_button.Name = "game1_button";
            game1_button.Size = new Size(100, 50);
            game1_button.TabIndex = 0;
            game1_button.TabStop = false;
            game1_button.Click += game1_button_Click;
            // 
            // game2_button
            // 
            game2_button.Location = new Point(189, 58);
            game2_button.Margin = new Padding(2, 2, 2, 2);
            game2_button.Name = "game2_button";
            game2_button.Size = new Size(100, 50);
            game2_button.TabIndex = 1;
            game2_button.TabStop = false;
            game2_button.Click += game2_button_Click;
            // 
            // game3_button
            // 
            game3_button.Location = new Point(63, 54);
            game3_button.Margin = new Padding(2, 2, 2, 2);
            game3_button.Name = "game3_button";
            game3_button.Size = new Size(100, 50);
            game3_button.TabIndex = 2;
            game3_button.TabStop = false;
            // 
            // scoreBroad
            // 
            scoreBroad.Location = new Point(308, 22);
            scoreBroad.Name = "scoreBroad";
            scoreBroad.Size = new Size(100, 50);
            scoreBroad.TabIndex = 3;
            scoreBroad.TabStop = false;
            // 
            // MainScene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 225);
            Controls.Add(scoreBroad);
            Controls.Add(game3_button);
            Controls.Add(game2_button);
            Controls.Add(game1_button);
            Margin = new Padding(2, 2, 2, 2);
            Name = "MainScene";
            Text = "MainScene";
            Load += MainScene_Load;
            ((System.ComponentModel.ISupportInitialize)game1_button).EndInit();
            ((System.ComponentModel.ISupportInitialize)game2_button).EndInit();
            ((System.ComponentModel.ISupportInitialize)game3_button).EndInit();
            ((System.ComponentModel.ISupportInitialize)scoreBroad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox game1_button;
        private PictureBox game2_button;
        private PictureBox game3_button;
        private PictureBox scoreBroad;
    }
}