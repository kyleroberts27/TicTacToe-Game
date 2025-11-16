using System.Diagnostics.Eventing.Reader;
using System.Reflection;

namespace TicTacToe2
{
    public partial class Form1 : Form
    {
        bool turn = true; // true = X turn, false = O Turn
        int turnCount = 0;

        Button[] buttons = new Button[9];

        int playerXWinCount = 0;
        int playerOWinCount = 0;

        public Form1()
        {
            InitializeComponent();

            SetButtons();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            turnLbl.Text = "Player X";
        }

        /// <summary>
        /// Sets buttons to an array of Type Button
        /// </summary>
        private void SetButtons()
        {
            buttons[0] = A1;
            buttons[1] = A2;
            buttons[2] = A3;
            buttons[3] = B1;
            buttons[4] = B2;
            buttons[5] = B3;
            buttons[6] = C1;
            buttons[7] = C2;
            buttons[8] = C3;
        }

        /// <summary>
        /// Function that is responsible for setting a new game
        /// </summary>
        private void newGame()
        {
            turn = true;
            turnCount = 0;
            turnLbl.Text = "Player X";
            turnHeaderLbl.Text = "Turn";

            foreach (Button button in buttons)
            {
                button.Enabled = true;
                button.Text = string.Empty;
            }
        }

        /// <summary>
        /// Allows a user to click the New Game Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void newGameBtn_Click(object sender, EventArgs e)
        {
            newGame();
        }

        /// <summary>
        /// Allows a user to click the Reset Game Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void resetBtn_Click(object sender, EventArgs e)
        {
            newGame();

            // Code below resets win counts
            playerXWinCount = 0;
            playerOWinCount = 0;

            player1Label.Text = playerXWinCount.ToString();
            playerOLabel.Text = playerOWinCount.ToString();
        }

        /// <summary>
        /// Allows a user to exit the application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Allows a user to click on all the TicTacToe Buttons
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (turn)
            {
                button.Text = "X";
                turnLbl.Text = "Player O";
            }
            else
            {
                button.Text = "O";
                turnLbl.Text = "Player X";
            }

            turn = !turn;
            button.Enabled = false;
            turnCount++;
            checkForWinner();
        }


        /// <summary>
        /// Checks if there is a winner
        /// </summary>
        private void checkForWinner()
        {
            bool isThereAWinner = false;

            // Horizontal Checks
            if ((A1.Text == A2.Text) && (A2.Text == A3.Text) && (!A1.Enabled))
            {
                isThereAWinner = true;
            }
            else  if ((B1.Text == B2.Text) && (B2.Text == B3.Text) && (!B1.Enabled))
            {
                isThereAWinner = true;
            }
            else if ((C1.Text == C2.Text) && (C2.Text == C3.Text) && (!C1.Enabled))
            {
                isThereAWinner = true;
            }

            // Vertical Checks
            else if ((A1.Text == B1.Text) && (B1.Text == C1.Text) && (!A1.Enabled))
            {
                isThereAWinner = true;
            }
            else if ((A2.Text == B2.Text) && (B2.Text == C2.Text) && (!A2.Enabled))
            {
                isThereAWinner = true;
            }
            else if ((A3.Text == B3.Text) && (B3.Text == C3.Text) && (!A3.Enabled))
            {
                isThereAWinner = true;
            }

            // Diagonal Checks
            else if ((A1.Text == B2.Text) && (B2.Text == C3.Text) && (!A1.Enabled))
            {
                isThereAWinner = true;
            }
            else if ((A3.Text == B2.Text) && (B2.Text == C1.Text) && (!C1.Enabled))
            {
                isThereAWinner = true;
            }


            // If winner is true
            if (isThereAWinner)
            {
                disableAllButtons();
                string winner = string.Empty;

                if (turn)
                {
                    winner = "O";
                    turnHeaderLbl.Text = "Winner";
                    turnLbl.Text = "Player O Wins!";
                    playerOWinCount++;
                    playerOLabel.Text = playerOWinCount.ToString();
                }
                else
                {
                    winner = "X";
                    turnHeaderLbl.Text = "Winner";
                    turnLbl.Text = "Player X Wins!";
                    playerXWinCount++;
                    player1Label.Text = playerXWinCount.ToString();
                }

            }
            else // If winner is false
            {
                if(turnCount == 9)
                {
                    turnHeaderLbl.Text = "Result";
                    turnLbl.Text = "Game Drawn!";
                }
            }
        }

        /// <summary>
        /// Disables all the buttons after game end
        /// </summary>
        private void disableAllButtons()
        {
            foreach(Button button in buttons)
            {
                button.Enabled = false;
            }
        }
    }
}
