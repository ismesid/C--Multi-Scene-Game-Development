namespace final_game
{
    partial class IntroductionScene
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
            introduction_rule = new Label();
            ((System.ComponentModel.ISupportInitialize)start_button).BeginInit();
            SuspendLayout();
            // 
            // start_button
            // 
            start_button.Location = new Point(402, 317);
            start_button.Name = "start_button";
            start_button.Size = new Size(200, 100);
            start_button.TabIndex = 0;
            start_button.TabStop = false;
            start_button.Click += start_button_Click;
            // 
            // introduction_rule
            // 
            introduction_rule.AutoSize = true;
            introduction_rule.Location = new Point(366, 151);
            introduction_rule.Name = "introduction_rule";
            introduction_rule.Size = new Size(81, 30);
            introduction_rule.TabIndex = 1;
            introduction_rule.Text = "label1";
            // 
            // IntroductionScene
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(introduction_rule);
            Controls.Add(start_button);
            Name = "IntroductionScene";
            Text = "IntroductionScene";
            Load += IntroductionScene_Load;
            ((System.ComponentModel.ISupportInitialize)start_button).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox start_button;
        private Label introduction_rule;
    }
}