using System;
using System.Drawing;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class frmGameEnd : Form
    {
        public frmGameEnd(Image img)
        {
            InitializeComponent();
            SetupEndForm(img, "Play Again");
        }

        public frmGameEnd(Image img, string playButtonText)
        {
            InitializeComponent();
            SetupEndForm(img, playButtonText);
        }

        public frmGameEnd(Image img, string playButtonText, int score, int highScore)
        {
            InitializeComponent();
            SetupEndForm(img, playButtonText);
            ShowScore(score, highScore);
        }

        private void SetupEndForm(Image img, string playButtonText)
        {
            BackgroundImage = img;
            BackgroundImageLayout = ImageLayout.Stretch;
            RestartBTN.Text = playButtonText;
            CancelBTN.Text = "Cancel";
        }

        private void ShowScore(int score, int highScore)
        {
            Label scoreLabel = new Label();
            scoreLabel.AutoSize = false;
            scoreLabel.Width = 380;
            scoreLabel.Height = 36;
            scoreLabel.Left = (ClientSize.Width / 2) - (scoreLabel.Width / 2);
            scoreLabel.Top = 250;
            scoreLabel.BackColor = Color.FromArgb(165, 0, 0, 0);
            scoreLabel.ForeColor = Color.White;
            scoreLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            scoreLabel.TextAlign = ContentAlignment.MiddleCenter;
            scoreLabel.Text = "Score: " + score + "    High Score: " + highScore;
            Controls.Add(scoreLabel);
            scoreLabel.BringToFront();
        }

        private void RestartBTN_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
        }

        private void CancelBTN_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
        }

        private void EndForm_Load(object sender, EventArgs e)
        {
        }
    }
}
