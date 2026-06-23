using EZInput;

namespace Space_Shooter.Managers
{
    internal class InputManager
    {
        public bool MoveLeft()
        {
            return Keyboard.IsKeyPressed(Key.LeftArrow);
        }

        public bool MoveRight()
        {
            return Keyboard.IsKeyPressed(Key.RightArrow);
        }

        public bool Fire()
        {
            return Keyboard.IsKeyPressed(Key.Space);
        }
    }
}
