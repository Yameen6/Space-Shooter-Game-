using System.Drawing;
using System.Windows.Forms;
using Space_Shooter.Enums;
using Space_Shooter.Interfaces;

namespace Space_Shooter.GameObjects
{
  
    internal class Bullet : GameObject, ICollidable, IMovable
    {
        public BulletDirection Direction { get; set; }
        public int HorizontalDrift { get; set; }

        public Bullet(Image image, int x, int y, int width, int height, int speed, BulletDirection direction)
            : base(image, x, y, width, height, speed)
        {
            Direction = direction;
            HorizontalDrift = 0;
        }

       
        public override void Update()
        {
            Move();
        }

 
        public void Move()
        {
            if (Direction == BulletDirection.Up)
            {
                MoveUp();
            }
            else
            {
                MoveDown();
                if (HorizontalDrift != 0)
                {
                    X += HorizontalDrift * 4;
                }
            }
        }

       
        public void OnCollision(GameObject other)
        {
            IsAlive = false;
        }

        public void AddTo(Control parent)
        {
            parent.Controls.Add(Sprite);
            Sprite.BringToFront();
        }
    }
}
