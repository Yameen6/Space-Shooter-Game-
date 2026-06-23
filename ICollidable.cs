using Space_Shooter.GameObjects;

namespace Space_Shooter.Interfaces
{
  
    internal interface ICollidable
    {
        void OnCollision(GameObject other);
    }
}
