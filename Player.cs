using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Space_Shooter.Enums;
using Space_Shooter.Interfaces;

namespace Space_Shooter.GameObjects
{

    internal class Player : GameObject, ICollidable
    {
        public ProgressBar HealthBar { get; set; }
        public int Lives { get; set; }

        public int Health
        {
            get { return HealthBar.Value; }
            set { HealthBar.Value = Math.Max(HealthBar.Minimum, Math.Min(HealthBar.Maximum, value)); }
        }

        public Player(Image image, int x, int y, int speed)
            : base(image, x, y, 82, 54, speed)
        {
            Lives = 3;

            HealthBar = new ProgressBar();
            HealthBar.Width = 160;
            HealthBar.Height = 18;
            HealthBar.Value = 100;
            UpdateHealthBar(818);
        }

        public override void Update()
        {
            
        }

      
        public void OnCollision(GameObject other)
        {
            Health -= 20;
        }

        public void MoveHorizontally(int newLeft, int formWidth, List<PictureBox> walls)
        {
            newLeft = Math.Max(0, Math.Min(formWidth - Width, newLeft));
            Rectangle proposed = new Rectangle(newLeft, Y, Width, Height);

            foreach (PictureBox wall in walls)
            {
                if (proposed.IntersectsWith(wall.Bounds))
                {
                    return;
                }
            }

            X = newLeft;
        }

        public Bullet Fire(Image image, int bulletSpeed)
        {
            int bulletLeft = X + (Width - 8) / 2;
            int bulletTop = Y - 22;
            return new Bullet(image, bulletLeft, bulletTop, 8, 22, bulletSpeed, BulletDirection.Up);
        }

        public void UpdateHealthBar(int formWidth)
        {
            HealthBar.Left = Math.Min(formWidth - HealthBar.Width, Math.Max(0, X - 38));
            HealthBar.Top = Y + Height + 10;
        }

        public void AddTo(Control parent)
        {
            parent.Controls.Add(Sprite);
            parent.Controls.Add(HealthBar);
        }
    }
}
