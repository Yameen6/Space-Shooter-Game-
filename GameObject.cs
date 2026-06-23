using System.Drawing;
using System.Windows.Forms;

namespace Space_Shooter.GameObjects
{
    
    internal abstract class GameObject
    {
        public PictureBox Sprite { get; set; }
        public int Speed { get; set; }
        public bool IsAlive { get; set; }

        public int X
        {
            get { return Sprite.Left; }
            set { Sprite.Left = value; }
        }

        public int Y
        {
            get { return Sprite.Top; }
            set { Sprite.Top = value; }
        }

        public int Width
        {
            get { return Sprite.Width; }
        }

        public int Height
        {
            get { return Sprite.Height; }
        }

        public Rectangle Bounds
        {
            get { return Sprite.Bounds; }
        }

      
        protected GameObject(Image image, int x, int y, int width, int height, int speed)
        {
            Sprite = new PictureBox();
            Sprite.Image = image;
            Sprite.Width = width;
            Sprite.Height = height;
            Sprite.SizeMode = PictureBoxSizeMode.StretchImage;
            Sprite.BackColor = Color.Transparent;
            Sprite.Left = x;
            Sprite.Top = y;
            Speed = speed;
            IsAlive = true;
        }

     
        public abstract void Update();

        // Shared movement helpers for subclasses
        protected void MoveLeft()  { X -= Speed; }
        protected void MoveRight() { X += Speed; }
        protected void MoveUp()    { Y -= Speed; }
        protected void MoveDown()  { Y += Speed; }

       
        public virtual void Destroy(Control parent)
        {
            IsAlive = false;
            parent.Controls.Remove(Sprite);
            Sprite.Dispose();
        }
    }
}
