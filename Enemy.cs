using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Space_Shooter.Enums;
using Space_Shooter.Interfaces;

namespace Space_Shooter.GameObjects
{
  
    internal class Enemy : GameObject, ICollidable, IMovable
    {
        public int EnemyType { get; private set; }
        public int Health { get; set; }
        public Direction Direction { get; set; }
        public int DX { get; set; }
        public int DY { get; set; }
        public bool IsSwooping { get; set; }
        public ProgressBar HealthBar { get; private set; }

        private Size _clientSize;
        private List<PictureBox> _walls;
        private Random _random;

        public Enemy(Image image, int x, int y, int speed, int enemyType, int level, Random random)
            : base(image, x, y, 52, 48, speed)
        {
            EnemyType = enemyType;
            Health = 3;
            Direction = Direction.Left;
            DX = (random.Next(2) == 0 ? 1 : -1) * (1 + level);
            DY = 1 + level;
            IsSwooping = false;

            HealthBar = new ProgressBar();
            HealthBar.Minimum = 0;
            HealthBar.Maximum = 3;
            HealthBar.Value = 3;
            HealthBar.Width = Width + 10;
            HealthBar.Height = 10;
            UpdateHealthBar();
        }

      
        public void SetContext(Size clientSize, List<PictureBox> walls, Random random)
        {
            _clientSize = clientSize;
            _walls = walls;
            _random = random;
        }

       
        public override void Update()
        {
            Move();
            UpdateHealthBar();
        }

        public void Move()
        {
            switch (EnemyType)
            {
                case 0: MoveSideSweep(_clientSize.Width); break;
                case 1: MoveDiagonal(_clientSize, _walls); break;
                case 2: MoveSwoop(_clientSize, _random); break;
            }
        }

        private void MoveSideSweep(int formWidth)
        {
            if (Direction == Direction.Left)
            {
                MoveLeft();
                if (X <= 0) Direction = Direction.Right;
            }
            else
            {
                MoveRight();
                if (X + Width >= formWidth - 10) Direction = Direction.Left;
            }
        }

        private void MoveDiagonal(Size clientSize, List<PictureBox> walls)
        {
            X += DX;
            Y += DY;

            if (X <= 0 || X + Width >= clientSize.Width) DX = -DX;
            if (Y <= 30 || Y + Height >= clientSize.Height / 2) DY = -DY;

            foreach (PictureBox wall in walls)
            {
                if (Bounds.IntersectsWith(wall.Bounds))
                {
                    DX = -DX;
                    DY = -DY;
                }
            }
        }

        private void MoveSwoop(Size clientSize, Random random)
        {
            if (!IsSwooping)
            {
                X += Speed * (Direction == Direction.Left ? -1 : 1);
                if (X <= 0) Direction = Direction.Right;
                if (X + Width >= clientSize.Width) Direction = Direction.Left;
                if (random.Next(120) == 0) IsSwooping = true;
            }
            else
            {
                Y += Speed * 2;
                if (Y > clientSize.Height / 2)
                {
                    X = random.Next(20, clientSize.Width - Width - 20);
                    Y = random.Next(40, 80);
                    IsSwooping = false;
                }
            }
        }

    
        public void OnCollision(GameObject other)
        {
            TakeHit();
        }

        public void TakeHit()
        {
            Health--;
            HealthBar.Value = Math.Max(0, Health);
        }

        public void UpdateHealthBar()
        {
            HealthBar.Left = X - 5;
            HealthBar.Top = Y + Height + 2;
        }

        public void AddTo(Control parent)
        {
            parent.Controls.Add(Sprite);
            parent.Controls.Add(HealthBar);
        }

     
        public override void Destroy(Control parent)
        {
            base.Destroy(parent);
            parent.Controls.Remove(HealthBar);
            HealthBar.Dispose();
        }
    }
}
