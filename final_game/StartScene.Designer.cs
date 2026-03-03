namespace final_game
{
    partial class StartScene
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
            ((System.ComponentModel.ISupportInitialize)start_button).BeginInit();
            SuspendLayout();
            // 
            // start_button
            // 
            start_button.Location = new Point(738, 648);
            start_button.Name = "start_button";
            start_button.Size = new Size(200, 100);
            start_button.TabIndex = 0;
            start_button.TabStop = false;
            start_button.Click += start_button_Click;
            // 
            // StartScene
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1270, 893);
            Controls.Add(start_button);
            Name = "StartScene";
            Text = "StartScene";
            Load += StartScene_Load;
            ((System.ComponentModel.ISupportInitialize)start_button).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox start_button;
    }
}