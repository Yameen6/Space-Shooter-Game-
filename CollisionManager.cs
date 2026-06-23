using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Space_Shooter.GameObjects;
using Space_Shooter.Interfaces;

namespace Space_Shooter.Managers
{
  
    internal class CollisionManager
    {
      
        public void CheckCollision(GameObject a, GameObject b)
        {
            if (a.Bounds.IntersectsWith(b.Bounds))
            {
                ICollidable ca = a as ICollidable;
                ICollidable cb = b as ICollidable;

                if (ca != null) ca.OnCollision(b);
                if (cb != null) cb.OnCollision(a);
            }
        }

        
        public void CheckCollisions(List<GameObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = i + 1; j < objects.Count; j++)
                {
                    if (objects[i].IsAlive && objects[j].IsAlive)
                    {
                        CheckCollision(objects[i], objects[j]);
                    }
                }
            }
        }


        public void HandleEnemyBullets(Player player, List<Bullet> enemyBullets, Control parent, Action onPlayerHit)
        {
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = enemyBullets[i];
                if (bullet.Bounds.IntersectsWith(player.Bounds))
                {
                    // Use ICollidable interface 
                    ICollidable collidablePlayer = player as ICollidable;
                    if (collidablePlayer != null) collidablePlayer.OnCollision(bullet);

                    onPlayerHit();
                    RemoveBullet(enemyBullets, i, parent);
                }
            }
        }

        public bool HandlePlayerBulletsAgainstEnemy(List<Bullet> playerBullets, Enemy enemy, Control parent)
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = playerBullets[i];
                if (enemy != null && bullet.Bounds.IntersectsWith(enemy.Bounds))
                {
                    RemoveBullet(playerBullets, i, parent);

                    // Use ICollidable
                    ICollidable collidableEnemy = enemy as ICollidable;
                    if (collidableEnemy != null) collidableEnemy.OnCollision(bullet);

                    return enemy.Health <= 0;
                }
            }
            return false;
        }

        public void HandlePlayerBulletsAgainstWalls(List<Bullet> playerBullets, List<PictureBox> walls, Control parent)
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = playerBullets[i];
                foreach (PictureBox wall in walls)
                {
                    if (bullet.Bounds.IntersectsWith(wall.Bounds))
                    {
                        RemoveBullet(playerBullets, i, parent);
                        break;
                    }
                }
            }
        }

        public void HandlePillCollection(Player player, List<PictureBox> scorePills, List<PictureBox> healthPills, Control parent, Action<int> addScore)
        {
            for (int i = scorePills.Count - 1; i >= 0; i--)
            {
                if (scorePills[i].Bounds.IntersectsWith(player.Bounds))
                {
                    addScore(25);
                    RemovePill(scorePills[i], scorePills, parent);
                }
            }

            for (int i = healthPills.Count - 1; i >= 0; i--)
            {
                if (healthPills[i].Bounds.IntersectsWith(player.Bounds))
                {
                    player.Health += 30;
                    RemovePill(healthPills[i], healthPills, parent);
                }
            }
        }

        public bool EnemyBulletHitWall(Bullet bullet, List<PictureBox> walls)
        {
            foreach (PictureBox wall in walls)
            {
                if (bullet.Bounds.IntersectsWith(wall.Bounds))
                    return true;
            }
            return false;
        }

        private void RemoveBullet(List<Bullet> bullets, int index, Control parent)
        {
            Bullet bullet = bullets[index];
            parent.Controls.Remove(bullet.Sprite);
            bullet.Sprite.Dispose();
            bullets.RemoveAt(index);
        }

        private void RemovePill(PictureBox pill, List<PictureBox> pills, Control parent)
        {
            parent.Controls.Remove(pill);
            pill.Dispose();
            pills.Remove(pill);
        }
    }
}
