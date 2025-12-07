namespace Tic_Tac_Toe
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.gbRound = new System.Windows.Forms.GroupBox();
            this.lblWinner = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblPlayerTurn = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gbStatistics = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.lblTitleOfGame = new System.Windows.Forms.Label();
            this.btnResetRound = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPlayAgain = new System.Windows.Forms.Button();
            this.gbGame = new System.Windows.Forms.GroupBox();
            this.button9 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblPlayer1WonTimes = new System.Windows.Forms.Label();
            this.lblPlayer2WonTimes = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.gbRound.SuspendLayout();
            this.gbStatistics.SuspendLayout();
            this.gbGame.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbRound
            // 
            this.gbRound.Controls.Add(this.lblWinner);
            this.gbRound.Controls.Add(this.label5);
            this.gbRound.Controls.Add(this.lblPlayerTurn);
            this.gbRound.Controls.Add(this.label4);
            this.gbRound.Font = new System.Drawing.Font("Forte", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRound.Location = new System.Drawing.Point(51, 145);
            this.gbRound.Name = "gbRound";
            this.gbRound.Size = new System.Drawing.Size(337, 187);
            this.gbRound.TabIndex = 1;
            this.gbRound.TabStop = false;
            this.gbRound.Text = "Round";
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.Location = new System.Drawing.Point(74, 125);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(123, 25);
            this.lblWinner.TabIndex = 3;
            this.lblWinner.Text = "In Progress";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(37, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 26);
            this.label5.TabIndex = 2;
            this.label5.Text = "Winner:";
            // 
            // lblPlayerTurn
            // 
            this.lblPlayerTurn.AutoSize = true;
            this.lblPlayerTurn.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerTurn.Location = new System.Drawing.Point(106, 38);
            this.lblPlayerTurn.Name = "lblPlayerTurn";
            this.lblPlayerTurn.Size = new System.Drawing.Size(91, 25);
            this.lblPlayerTurn.TabIndex = 1;
            this.lblPlayerTurn.Text = "Player 1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 26);
            this.label4.TabIndex = 0;
            this.label4.Text = "Turn:";
            // 
            // gbStatistics
            // 
            this.gbStatistics.Controls.Add(this.lblPlayer2WonTimes);
            this.gbStatistics.Controls.Add(this.lblPlayer1WonTimes);
            this.gbStatistics.Controls.Add(this.label3);
            this.gbStatistics.Controls.Add(this.lbl);
            this.gbStatistics.Font = new System.Drawing.Font("Forte", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbStatistics.Location = new System.Drawing.Point(51, 357);
            this.gbStatistics.Name = "gbStatistics";
            this.gbStatistics.Size = new System.Drawing.Size(337, 187);
            this.gbStatistics.TabIndex = 2;
            this.gbStatistics.TabStop = false;
            this.gbStatistics.Text = "Statistics";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 28);
            this.label3.TabIndex = 1;
            this.label3.Text = "Player O = ";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(32, 66);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(101, 28);
            this.lbl.TabIndex = 0;
            this.lbl.Text = "Player X =";
            // 
            // lblTitleOfGame
            // 
            this.lblTitleOfGame.AutoSize = true;
            this.lblTitleOfGame.Font = new System.Drawing.Font("Segoe Print", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleOfGame.Location = new System.Drawing.Point(407, -8);
            this.lblTitleOfGame.Name = "lblTitleOfGame";
            this.lblTitleOfGame.Size = new System.Drawing.Size(469, 127);
            this.lblTitleOfGame.TabIndex = 3;
            this.lblTitleOfGame.Text = "Tic Tac Toe";
            // 
            // btnResetRound
            // 
            this.btnResetRound.Location = new System.Drawing.Point(429, 329);
            this.btnResetRound.Name = "btnResetRound";
            this.btnResetRound.Size = new System.Drawing.Size(159, 43);
            this.btnResetRound.TabIndex = 4;
            this.btnResetRound.Text = "Reset Round";
            this.btnResetRound.UseVisualStyleBackColor = true;
            this.btnResetRound.Click += new System.EventHandler(this.btnResetRound_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(89, 595);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(481, 46);
            this.label1.TabIndex = 6;
            this.label1.Text = "Important Note: You can play 10 Rounds Only,\r\n     Playing for a long time isn\'t " +
    "beneficial.\r\n";
            // 
            // btnPlayAgain
            // 
            this.btnPlayAgain.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlayAgain.Location = new System.Drawing.Point(784, 595);
            this.btnPlayAgain.Name = "btnPlayAgain";
            this.btnPlayAgain.Size = new System.Drawing.Size(300, 52);
            this.btnPlayAgain.TabIndex = 7;
            this.btnPlayAgain.Text = "Play Again";
            this.btnPlayAgain.UseVisualStyleBackColor = true;
            this.btnPlayAgain.Click += new System.EventHandler(this.btnPlayAgain_Click);
            // 
            // gbGame
            // 
            this.gbGame.Controls.Add(this.button9);
            this.gbGame.Controls.Add(this.button8);
            this.gbGame.Controls.Add(this.button7);
            this.gbGame.Controls.Add(this.button6);
            this.gbGame.Controls.Add(this.button5);
            this.gbGame.Controls.Add(this.button4);
            this.gbGame.Controls.Add(this.button3);
            this.gbGame.Controls.Add(this.button2);
            this.gbGame.Controls.Add(this.button1);
            this.gbGame.Font = new System.Drawing.Font("Forte", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGame.Location = new System.Drawing.Point(637, 145);
            this.gbGame.Name = "gbGame";
            this.gbGame.Size = new System.Drawing.Size(596, 423);
            this.gbGame.TabIndex = 8;
            this.gbGame.TabStop = false;
            this.gbGame.Text = "Game";
            this.gbGame.Paint += new System.Windows.Forms.PaintEventHandler(this.Paint_LineOfGame);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.Black;
            this.button9.Location = new System.Drawing.Point(423, 295);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(112, 104);
            this.button9.TabIndex = 8;
            this.button9.Tag = "?";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button_Click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.Black;
            this.button8.Location = new System.Drawing.Point(240, 295);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(112, 104);
            this.button8.TabIndex = 7;
            this.button8.Tag = "?";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Black;
            this.button7.Location = new System.Drawing.Point(55, 295);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(112, 104);
            this.button7.TabIndex = 6;
            this.button7.Tag = "?";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Black;
            this.button6.Location = new System.Drawing.Point(423, 170);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(112, 104);
            this.button6.TabIndex = 5;
            this.button6.Tag = "?";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Black;
            this.button5.Location = new System.Drawing.Point(240, 170);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(112, 104);
            this.button5.TabIndex = 4;
            this.button5.Tag = "?";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(55, 170);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(112, 104);
            this.button4.TabIndex = 3;
            this.button4.Tag = "?";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(423, 37);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(112, 104);
            this.button3.TabIndex = 2;
            this.button3.Tag = "?";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(240, 37);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(112, 104);
            this.button2.TabIndex = 1;
            this.button2.Tag = "?";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button_Click);
            // 
            // lblPlayer1WonTimes
            // 
            this.lblPlayer1WonTimes.AutoSize = true;
            this.lblPlayer1WonTimes.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer1WonTimes.Location = new System.Drawing.Point(147, 66);
            this.lblPlayer1WonTimes.Name = "lblPlayer1WonTimes";
            this.lblPlayer1WonTimes.Size = new System.Drawing.Size(96, 25);
            this.lblPlayer1WonTimes.TabIndex = 2;
            this.lblPlayer1WonTimes.Text = "0 time(s)";
            // 
            // lblPlayer2WonTimes
            // 
            this.lblPlayer2WonTimes.AutoSize = true;
            this.lblPlayer2WonTimes.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer2WonTimes.Location = new System.Drawing.Point(146, 111);
            this.lblPlayer2WonTimes.Name = "lblPlayer2WonTimes";
            this.lblPlayer2WonTimes.Size = new System.Drawing.Size(96, 25);
            this.lblPlayer2WonTimes.TabIndex = 3;
            this.lblPlayer2WonTimes.Text = "0 time(s)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1106, 651);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Made By Zakaria Sahki";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(55, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 104);
            this.button1.TabIndex = 0;
            this.button1.Tag = "?";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1290, 680);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gbGame);
            this.Controls.Add(this.btnPlayAgain);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnResetRound);
            this.Controls.Add(this.lblTitleOfGame);
            this.Controls.Add(this.gbStatistics);
            this.Controls.Add(this.gbRound);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Tic Tac Toe";
            this.gbRound.ResumeLayout(false);
            this.gbRound.PerformLayout();
            this.gbStatistics.ResumeLayout(false);
            this.gbStatistics.PerformLayout();
            this.gbGame.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbRound;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblPlayerTurn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gbStatistics;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblTitleOfGame;
        private System.Windows.Forms.Button btnResetRound;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPlayAgain;
        private System.Windows.Forms.GroupBox gbGame;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblPlayer2WonTimes;
        private System.Windows.Forms.Label lblPlayer1WonTimes;
        private System.Windows.Forms.Label label2;
    }
}

