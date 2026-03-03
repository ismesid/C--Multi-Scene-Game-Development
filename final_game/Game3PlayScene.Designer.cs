namespace final_game
{
    partial class Game3PlayScene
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
            lblQuestion = new Label();
            btnOption1 = new Button();
            btnOption2 = new Button();
            btnOption3 = new Button();
            lblTimer = new Label();
            lblScore = new Label();
            progressBarScore = new ProgressBar();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.BackColor = Color.Transparent;
            lblQuestion.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblQuestion.Location = new Point(800, 400);
            lblQuestion.Margin = new Padding(6, 0, 6, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(0, 55);
            lblQuestion.TabIndex = 0;
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOption1
            // 
            btnOption1.Font = new Font("Kristen ITC", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOption1.Location = new Point(874, 587);
            btnOption1.Margin = new Padding(6);
            btnOption1.Name = "btnOption1";
            btnOption1.Size = new Size(600, 100);
            btnOption1.TabIndex = 1;
            btnOption1.UseVisualStyleBackColor = true;
            btnOption1.Click += btnOption_Click;
            // 
            // btnOption2
            // 
            btnOption2.Font = new Font("Kristen ITC", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOption2.Location = new Point(874, 728);
            btnOption2.Margin = new Padding(6);
            btnOption2.Name = "btnOption2";
            btnOption2.Size = new Size(600, 100);
            btnOption2.TabIndex = 2;
            btnOption2.UseVisualStyleBackColor = true;
            btnOption2.Click += btnOption_Click;
            // 
            // btnOption3
            // 
            btnOption3.Font = new Font("Kristen ITC", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOption3.Location = new Point(874, 869);
            btnOption3.Margin = new Padding(6);
            btnOption3.Name = "btnOption3";
            btnOption3.Size = new Size(600, 100);
            btnOption3.TabIndex = 3;
            btnOption3.UseVisualStyleBackColor = true;
            btnOption3.Click += btnOption_Click;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.BackColor = Color.Transparent;
            lblTimer.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblTimer.Location = new Point(800, 200);
            lblTimer.Margin = new Padding(6, 0, 6, 0);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(0, 55);
            lblTimer.TabIndex = 4;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblScore.Location = new Point(800, 300);
            lblScore.Margin = new Padding(6, 0, 6, 0);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(0, 55);
            lblScore.TabIndex = 5;
            // 
            // progressBarScore
            // 
            progressBarScore.Location = new Point(874, 170);
            progressBarScore.Margin = new Padding(6);
            progressBarScore.Name = "progressBarScore";
            progressBarScore.Size = new Size(600, 46);
            progressBarScore.TabIndex = 6;
            // 
            // Game3PlayScene
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.game3_background;
            ClientSize = new Size(1894, 1081);
            Controls.Add(progressBarScore);
            Controls.Add(lblScore);
            Controls.Add(lblTimer);
            Controls.Add(btnOption3);
            Controls.Add(btnOption2);
            Controls.Add(btnOption1);
            Controls.Add(lblQuestion);
            Margin = new Padding(6);
            Name = "Game3PlayScene";
            Text = "Game3PlayScene";
            Load += Game3PlayScene_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnOption1;
        private System.Windows.Forms.Button btnOption2;
        private System.Windows.Forms.Button btnOption3;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.ProgressBar progressBarScore;
    }
}