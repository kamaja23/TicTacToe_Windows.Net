using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    public class TicTacToeGame : Form
    {
        private Button[,] buttons = new Button[3, 3];
        private bool isXTurn = true;
        private int moveCount = 0;
        private Label statusLabel;
        private Button resetButton;

        public TicTacToeGame()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            this.Text = "Tic Tac Toe";
            this.Size = new Size(400, 480);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create status label
            statusLabel = new Label
            {
                Text = "Player X's turn",
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 10),
                Size = new Size(384, 30)
            };
            this.Controls.Add(statusLabel);

            // Create game board buttons
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    buttons[row, col] = new Button
                    {
                        Size = new Size(100, 100),
                        Location = new Point(30 + col * 110, 60 + row * 110),
                        Font = new Font("Arial", 36, FontStyle.Bold),
                        BackColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    buttons[row, col].FlatAppearance.BorderSize = 2;
                    buttons[row, col].FlatAppearance.BorderColor = Color.Black;
                    
                    int r = row, c = col; // Capture for lambda
                    buttons[row, col].Click += (sender, e) => ButtonClick(r, c);
                    
                    this.Controls.Add(buttons[row, col]);
                }
            }

            // Create reset button
            resetButton = new Button
            {
                Text = "New Game",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(120, 400),
                Size = new Size(150, 40),
                BackColor = Color.LightBlue
            };
            resetButton.Click += (sender, e) => ResetGame();
            this.Controls.Add(resetButton);
        }

        private void ButtonClick(int row, int col)
        {
            if (buttons[row, col].Text != "" || moveCount >= 9)
                return;

            // Make move
            buttons[row, col].Text = isXTurn ? "X" : "O";
            buttons[row, col].ForeColor = isXTurn ? Color.Blue : Color.Red;
            moveCount++;

            // Check for winner
            if (CheckWinner())
            {
                string winner = isXTurn ? "X" : "O";
                statusLabel.Text = $"Player {winner} wins!";
                statusLabel.ForeColor = Color.Green;
                DisableAllButtons();
                return;
            }

            // Check for tie
            if (moveCount >= 9)
            {
                statusLabel.Text = "It's a tie!";
                statusLabel.ForeColor = Color.Orange;
                return;
            }

            // Switch turns
            isXTurn = !isXTurn;
            statusLabel.Text = $"Player {(isXTurn ? "X" : "O")}'s turn";
            statusLabel.ForeColor = Color.Black;
        }

        private bool CheckWinner()
        {
            string player = isXTurn ? "X" : "O";

            // Check rows
            for (int row = 0; row < 3; row++)
            {
                if (buttons[row, 0].Text == player &&
                    buttons[row, 1].Text == player &&
                    buttons[row, 2].Text == player)
                {
                    HighlightWinningCells(row, 0, row, 1, row, 2);
                    return true;
                }
            }

            // Check columns
            for (int col = 0; col < 3; col++)
            {
                if (buttons[0, col].Text == player &&
                    buttons[1, col].Text == player &&
                    buttons[2, col].Text == player)
                {
                    HighlightWinningCells(0, col, 1, col, 2, col);
                    return true;
                }
            }

            // Check diagonals
            if (buttons[0, 0].Text == player &&
                buttons[1, 1].Text == player &&
                buttons[2, 2].Text == player)
            {
                HighlightWinningCells(0, 0, 1, 1, 2, 2);
                return true;
            }

            if (buttons[0, 2].Text == player &&
                buttons[1, 1].Text == player &&
                buttons[2, 0].Text == player)
            {
                HighlightWinningCells(0, 2, 1, 1, 2, 0);
                return true;
            }

            return false;
        }

        private void HighlightWinningCells(int r1, int c1, int r2, int c2, int r3, int c3)
        {
            buttons[r1, c1].BackColor = Color.LightGreen;
            buttons[r2, c2].BackColor = Color.LightGreen;
            buttons[r3, c3].BackColor = Color.LightGreen;
        }

        private void DisableAllButtons()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    buttons[row, col].Enabled = false;
                }
            }
        }

        private void ResetGame()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    buttons[row, col].Text = "";
                    buttons[row, col].BackColor = Color.White;
                    buttons[row, col].Enabled = true;
                }
            }

            isXTurn = true;
            moveCount = 0;
            statusLabel.Text = "Player X's turn";
            statusLabel.ForeColor = Color.Black;
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TicTacToeGame());
        }
    }
}