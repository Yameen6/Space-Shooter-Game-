using System;
using System.Windows.Forms;
using Space_Shooter.Game;

namespace Space_Shooter
{
    public partial class Form1 : Form
    {
        private Game.Game game;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            game = new Game.Game(this, gameloop);
            game.Start();
        }

        private void gameloop_Tick(object sender, EventArgs e)
        {
            game.Update();
        }
    }
}
