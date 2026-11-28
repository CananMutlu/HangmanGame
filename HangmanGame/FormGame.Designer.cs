namespace HangmanGame
{
    partial class FormGame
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
            this.lblWordDisplay = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.lblWrongGuesses = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.txtGuess = new System.Windows.Forms.TextBox();
            this.btnEndGame = new System.Windows.Forms.Button();
            this.btnGuess = new System.Windows.Forms.Button();
            this.picHangman = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picHangman)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWordDisplay
            // 
            this.lblWordDisplay.AutoSize = true;
            this.lblWordDisplay.Location = new System.Drawing.Point(97, 62);
            this.lblWordDisplay.Name = "lblWordDisplay";
            this.lblWordDisplay.Size = new System.Drawing.Size(17, 16);
            this.lblWordDisplay.TabIndex = 0;
            this.lblWordDisplay.Text = "\"\"";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(42, 196);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(42, 16);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "İpucu:";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Location = new System.Drawing.Point(33, 259);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(109, 16);
            this.lblLength.TabIndex = 2;
            this.lblLength.Text = "Kelime Uzunluğu:";
            // 
            // lblWrongGuesses
            // 
            this.lblWrongGuesses.AutoSize = true;
            this.lblWrongGuesses.Location = new System.Drawing.Point(33, 286);
            this.lblWrongGuesses.Name = "lblWrongGuesses";
            this.lblWrongGuesses.Size = new System.Drawing.Size(110, 16);
            this.lblWrongGuesses.TabIndex = 3;
            this.lblWrongGuesses.Text = "Yanlış Tahminler:";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(64, 335);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(72, 16);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "PUAN: 100";
            // 
            // txtGuess
            // 
            this.txtGuess.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGuess.Location = new System.Drawing.Point(36, 114);
            this.txtGuess.MaxLength = 1;
            this.txtGuess.Name = "txtGuess";
            this.txtGuess.Size = new System.Drawing.Size(100, 38);
            this.txtGuess.TabIndex = 5;
            // 
            // btnEndGame
            // 
            this.btnEndGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEndGame.Location = new System.Drawing.Point(129, 379);
            this.btnEndGame.Name = "btnEndGame";
            this.btnEndGame.Size = new System.Drawing.Size(92, 29);
            this.btnEndGame.TabIndex = 6;
            this.btnEndGame.Text = "Oyunu Bitir";
            this.btnEndGame.UseVisualStyleBackColor = false;
            this.btnEndGame.Click += new System.EventHandler(this.btnEndGame_Click);
            // 
            // btnGuess
            // 
            this.btnGuess.BackColor = System.Drawing.Color.Lime;
            this.btnGuess.Location = new System.Drawing.Point(192, 123);
            this.btnGuess.Name = "btnGuess";
            this.btnGuess.Size = new System.Drawing.Size(95, 29);
            this.btnGuess.TabIndex = 7;
            this.btnGuess.Text = "Tahmin Et";
            this.btnGuess.UseVisualStyleBackColor = false;
            this.btnGuess.Click += new System.EventHandler(this.btnGuess_Click);
            // 
            // picHangman
            // 
            this.picHangman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHangman.Location = new System.Drawing.Point(413, 62);
            this.picHangman.Name = "picHangman";
            this.picHangman.Size = new System.Drawing.Size(365, 356);
            this.picHangman.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picHangman.TabIndex = 8;
            this.picHangman.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Swis721 Blk BT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(287, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 34);
            this.label1.TabIndex = 9;
            this.label1.Text = "HANDMAN";
            // 
            // FormGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picHangman);
            this.Controls.Add(this.btnGuess);
            this.Controls.Add(this.btnEndGame);
            this.Controls.Add(this.txtGuess);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblWrongGuesses);
            this.Controls.Add(this.lblLength);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblWordDisplay);
            this.Name = "FormGame";
            this.Text = "FormGame";
            this.Load += new System.EventHandler(this.FormGame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picHangman)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWordDisplay;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.Label lblWrongGuesses;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnEndGame;
        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.PictureBox picHangman;
        private System.Windows.Forms.Label label1;
    }
}