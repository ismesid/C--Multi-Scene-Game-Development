namespace final_game
{
    partial class Game1Scene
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
            start_button = new PictureBox();
            back_button = new PictureBox();
            game1_rule = new Label();
            ((System.ComponentModel.ISupportInitialize)start_button).BeginInit();
            ((System.ComponentModel.ISupportInitialize)back_button).BeginInit();
            SuspendLayout();
            // 
            // start_button
            // 
            start_button.Location = new Point(244, 162);
            start_button.Margin = new Padding(2);
            start_button.Name = "start_button";
            start_button.Size = new Size(100, 50);
            start_button.TabIndex = 0;
            start_button.TabStop = false;
            start_button.Click += start_button_Click;
            // 
            // back_button
            // 
            back_button.Location = new Point(116, 166);
            back_button.Margin = new Padding(2);
            back_button.Name = "back_button";
            back_button.Size = new Size(100, 50);
            back_button.TabIndex = 1;
            back_button.TabStop = false;
            back_button.Click += back_button_Click;
            // 
            // game1_rule
            // 
            game1_rule.AutoSize = true;
            game1_rule.Location = new Point(192, 73);
            game1_rule.Name = "game1_rule";
            game1_rule.Size = new Size(42, 15);
            game1_rule.TabIndex = 2;
            game1_rule.Text = "label1";
            // 
            // Game1Scene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 225);
            Controls.Add(game1_rule);
            Controls.Add(back_button);
            Controls.Add(start_button);
            Margin = new Padding(2);
            Name = "Game1Scene";
            Text = "Game1Scene";
            Load += Game1Scene_Load;
            ((System.ComponentModel.ISupportInitialize)start_button).EndInit();
            ((System.ComponentModel.ISupportInitialize)back_button).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox start_button;
        private PictureBox back_button;
        private Label game1_rule;
    }
}