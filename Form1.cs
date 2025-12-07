using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe.Properties;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        enum enPlayer { 
        
            Player1,
            Player2
        }
        enum enWinner { 
            
            Player1,
            Player2,
            Draw,
            InProgress
        }
        struct stGameStatus {

            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }
        struct stWholeGame {

            public short PlayedRounds;
            enWinner Winner;
            public short Player1WonRounds;
            public short Player2WonRounds;
        }

        stWholeGame Game;
        enPlayer PlayerTurn = enPlayer.Player1;
        stGameStatus GameStatus;
        private void Paint_LineOfGame(object sender, PaintEventArgs e)
        {
            Color color = Color.FromArgb(255, 0, 0, 0);
            Pen pen = new Pen(color);
            pen.Width = 5;

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 150, 25, 150, 250);
            e.Graphics.DrawLine(pen, 250, 25, 250, 250);

            e.Graphics.DrawLine(pen, 25, 105, 375, 105);
            e.Graphics.DrawLine(pen, 25, 185, 375, 185);
        }

        void EndGame() {

            lblPlayerTurn.Text = "Game Over";
            switch (GameStatus.Winner) {

                case enWinner.Player1:
                    lblWinner.Text = "Player 1";
                    break;
                case enWinner.Player2:
                    lblWinner.Text = "Player 2";
                    break;
                default:
                    lblWinner.Text = "Draw";
                    break;
            }
            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gbGame.Enabled = false;
            Statics();
            EndWholeGame();
        }

        string GameWinner() {

            if (Game.Player1WonRounds > Game.Player2WonRounds)
                return "Player 1";
            else if (Game.Player2WonRounds > Game.Player1WonRounds)
                return "Player 2";
            else
                return "Draw";
        }

        void EndWholeGame() {

            if (Game.PlayedRounds == 10) {

                string Message = "The Winner of Game is: " + GameWinner() + ".";
                MessageBox.Show(Message, "End Of Game", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnResetRound.Enabled = false;
            }
        }

        void Statics() {

            Game.PlayedRounds++;
            lblPlayer1WonTimes.Text = Game.Player1WonRounds + " time(s)";
            lblPlayer2WonTimes.Text = Game.Player2WonRounds + " time(s)";
        }

        bool CheckValues(Button btn1, Button btn2, Button btn3) {

            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString()) {

                btn1.BackColor = Color.DarkGreen;
                btn2.BackColor = Color.DarkGreen;
                btn3.BackColor = Color.DarkGreen;

                if (btn1.Tag.ToString() == "X")
                {

                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    Game.Player1WonRounds++;
                    EndGame();
                    return true;
                }
                else {

                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    Game.Player2WonRounds++;
                    EndGame();
                    return true;
                }

            }
            GameStatus.GameOver = false;
            return false;
        }

        void CheckWinner() {

            if (CheckValues(button1, button2, button3))
                return;

            if (CheckValues(button4, button5, button6))
                return;

            if (CheckValues(button7, button8, button9))
                return;

            if (CheckValues(button1, button4, button7))
                return;

            if (CheckValues(button2, button5, button8))
                return;

            if (CheckValues(button3, button6, button9))
                return;

            if (CheckValues(button1, button5, button9))
                return;

            if (CheckValues(button3, button5, button7))
                return;
        }

        void ChangeImage(Button Btn) {

            if (Btn.Tag.ToString() == "?")
            {

                switch (PlayerTurn)
                {

                    case enPlayer.Player1:

                        //Btn.Image = Resources.X;

                        Image original = Resources.X;
                        Image resized = new Bitmap(original, new Size(50, 50)); // New desired size
                        Btn.Image = resized;


                        GameStatus.PlayCount++;
                        PlayerTurn = enPlayer.Player2;
                        lblPlayerTurn.Text = "Player 2";
                        Btn.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:

                        //Btn.Image = Resources.O;

                        Image original2 = Resources.O;
                        Image resized2 = new Bitmap(original2, new Size(50, 50)); // New desired size
                        Btn.Image = resized2;

                        GameStatus.PlayCount++;
                        PlayerTurn = enPlayer.Player1;
                        lblPlayerTurn.Text = "Player 1";
                        Btn.Tag = "O";
                        CheckWinner();
                        break;
                }

            }
            else {

                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9) {


                GameStatus.Winner = enWinner.Draw;
                GameStatus.GameOver = true;
                EndGame();
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        void ResetButton(Button btn) {

            btn.Image = null;
            btn.Tag = "?";
            btn.BackColor = Color.Black;
        }

        void ResetGame() {

            gbGame.Enabled = true;
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);

            GameStatus.Winner = enWinner.InProgress;
            lblWinner.Text = "In Progress";
            PlayerTurn = enPlayer.Player1;
            lblPlayerTurn.Text = "Player 1";
            GameStatus.GameOver = false;
            GameStatus.PlayCount = 0;
        }

        private void btnResetRound_Click(object sender, EventArgs e)
        {

            ResetGame();
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            Game.PlayedRounds = 0;
            Game.Player1WonRounds = 0;
            Game.Player2WonRounds = 0;
            lblPlayer1WonTimes.Text = "0 time(s)";
            lblPlayer2WonTimes.Text = "0 time(s)";
            btnResetRound.Enabled = true;
            ResetGame();

        }
    }
}
