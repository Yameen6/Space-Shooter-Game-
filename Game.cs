using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Space_Shooter.Enums;
using Space_Shooter.GameObjects;
using Space_Shooter.Managers;

namespace Space_Shooter.Game
{
  
    internal class Game
    {
        private const int Level2Threshold = 5;

        private readonly Form form;
        private readonly Timer gameLoop;
        private readonly Random random;
        private readonly InputManager inputManager;
        private readonly CollisionManager collisionManager;

        
        private readonly List<GameObject> gameObjects;

      
        private Player player;
        private Enemy enemy;

        private Label scoreBoard;
        private Label levelBoard;
        private Label livesBoard;
        private Label weaponBoard;

        private readonly List<Bullet> playerFire;
        private readonly List<Bullet> enemyFire;
        private readonly List<PictureBox> walls;
        private readonly List<PictureBox> scorePills;
        private readonly List<PictureBox> healthPills;

        private int enemySpeed;
        private int playerSpeed;
        private int bulletSpeed;
        private int fireCooldown;
        private int fireInterval;
        private int pillSpawnTimer;
        private int pillSpawnInterval;
        private int pillSpeed;
        private int score;
        private int level;
        private int enemyHits;
        private int enemiesToWin;
        private bool gameEnded;
        private int timeWithoutEnemyHit;
        private int enemyFireGenerationTime;
        private int enemyFireCurrentTime;

        private static int highScore = 0;

        public Game(Form form, Timer gameLoop)
        {
            this.form = form;
            this.gameLoop = gameLoop;
            random = new Random();
            inputManager = new InputManager();
            collisionManager = new CollisionManager();
            gameObjects = new List<GameObject>();
            playerFire = new List<Bullet>();
            enemyFire = new List<Bullet>();
            walls = new List<PictureBox>();
            scorePills = new List<PictureBox>();
            healthPills = new List<PictureBox>();
        }

        public void Start()
        {
            form.Controls.Clear();
            gameLoop.Enabled = true;

            gameObjects.Clear();
            playerFire.Clear();
            enemyFire.Clear();
            walls.Clear();
            scorePills.Clear();
            healthPills.Clear();

            score = 0;
            level = 1;
            enemyHits = 0;
            enemiesToWin = 10;
            gameEnded = false;
            enemySpeed = 2;
            playerSpeed = 8;
            bulletSpeed = 12;
            fireCooldown = 0;
            fireInterval = 5;
            timeWithoutEnemyHit = 0;
            pillSpawnTimer = 0;
            pillSpawnInterval = 300;
            pillSpeed = 2;
            enemyFireGenerationTime = 35;
            enemyFireCurrentTime = 0;

            CreateScoreBoard();
            CreatePlayer();
            CreateWalls();
            CreateEnemy();
        }

        // Main game loop tick —
    
        public void Update()
        {
            if (gameEnded) return;

            HandleInput();

            // Prepare enemy context before its Update() call
            if (enemy != null)
            {
                enemy.Speed = enemySpeed;
                enemy.SetContext(form.ClientSize, walls, random);
            }

            foreach (GameObject go in gameObjects)
            {
                if (go.IsAlive)
                {
                    go.Update();
                }
            }

            MoveBullets();
            RemoveBullets();
            HandleEnemyFire();
            SpawnPills();
            MovePills();
            player.UpdateHealthBar(form.ClientSize.Width);
            DetectCollisions();
            CheckLevelUp();
            CheckGameResult();
        }

        private void HandleInput()
        {
            int newLeft = player.X;

            if (inputManager.MoveLeft())  newLeft -= playerSpeed;
            if (inputManager.MoveRight()) newLeft += playerSpeed;

            player.MoveHorizontally(newLeft, form.ClientSize.Width, walls);

            if (fireCooldown > 0) fireCooldown--;

            if (inputManager.Fire() && fireCooldown == 0)
            {
                CreatePlayerBullet();
                fireCooldown = fireInterval;
            }
        }

        private void CreateScoreBoard()
        {
            levelBoard = new Label();
            levelBoard.AutoSize = false;
            levelBoard.Height = 24;
            levelBoard.Width = 80;
            levelBoard.Left = (form.ClientSize.Width / 2) - 130;
            levelBoard.Top = 14;
            levelBoard.BackColor = Color.Goldenrod;
            levelBoard.ForeColor = Color.White;
            levelBoard.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            levelBoard.TextAlign = ContentAlignment.MiddleCenter;
            form.Controls.Add(levelBoard);

            scoreBoard = new Label();
            scoreBoard.AutoSize = false;
            scoreBoard.Height = 24;
            scoreBoard.Width = 200;
            scoreBoard.Left = levelBoard.Right + 4;
            scoreBoard.Top = levelBoard.Top;
            scoreBoard.BackColor = Color.FromArgb(230, 184, 35);
            scoreBoard.ForeColor = Color.White;
            scoreBoard.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            scoreBoard.TextAlign = ContentAlignment.MiddleCenter;
            form.Controls.Add(scoreBoard);

            livesBoard = new Label();
            livesBoard.AutoSize = false;
            livesBoard.Height = 24;
            livesBoard.Width = 100;
            livesBoard.Left = scoreBoard.Right + 4;
            livesBoard.Top = levelBoard.Top;
            livesBoard.BackColor = Color.FromArgb(180, 60, 60);
            livesBoard.ForeColor = Color.White;
            livesBoard.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            livesBoard.TextAlign = ContentAlignment.MiddleCenter;
            form.Controls.Add(livesBoard);

            weaponBoard = new Label();
            weaponBoard.AutoSize = false;
            weaponBoard.Height = 30;
            weaponBoard.Width = 150;
            weaponBoard.Left = (form.ClientSize.Width / 2) - (weaponBoard.Width / 2);
            weaponBoard.Top = 112;
            weaponBoard.BackColor = Color.FromArgb(80, 80, 80);
            weaponBoard.ForeColor = Color.White;
            weaponBoard.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            weaponBoard.TextAlign = ContentAlignment.MiddleCenter;
            weaponBoard.Text = "PLASMA BOMB";
            form.Controls.Add(weaponBoard);

            UpdateScoreBoard();
        }

        private void UpdateScoreBoard()
        {
            if (scoreBoard != null) scoreBoard.Text = "Enemies " + enemyHits + "   Score " + score;
            if (levelBoard != null) levelBoard.Text = "LEVEL " + level;
            if (livesBoard != null && player != null) livesBoard.Text = "Lives: " + player.Lives;
        }

        private void CreatePlayer()
        {
            int x = (form.ClientSize.Width / 2) - 41;
            int y = form.ClientSize.Height - 105;
            player = new Player(Properties.Resources.player, x, y, playerSpeed);
            player.AddTo(form);
            gameObjects.Add(player);  // Register in master list
        }

        private void CreateWalls()
        {
            int[][] wallDefs = new int[][]
            {
                new int[] { 80, 140, 18, 110 },
                new int[] { 720, 140, 18, 110 },
                new int[] { 200, 250, 130, 18 },
                new int[] { 490, 250, 130, 18 },
            };

            foreach (int[] def in wallDefs)
            {
                PictureBox wall = new PictureBox();
                wall.BackColor = Color.FromArgb(200, 80, 80, 80);
                wall.Left = def[0];
                wall.Top = def[1];
                wall.Width = def[2];
                wall.Height = def[3];
                wall.BorderStyle = BorderStyle.FixedSingle;
                form.Controls.Add(wall);
                walls.Add(wall);
            }
        }

        private void CreateEnemy()
        {
            int enemyType = random.Next(3);
            Image image = GetEnemyImageForType(enemyType);
            int x = random.Next(20, form.ClientSize.Width - 52 - 20);
            int y = random.Next(40, 80);

            enemy = new Enemy(image, x, y, enemySpeed, enemyType, level, random);
            enemy.AddTo(form);
            gameObjects.Add(enemy);  // Register in master list
        }

        private Image GetEnemyImageForType(int type)
        {
            Image[] byType =
            {
                Properties.Resources.Enemy1,
                Properties.Resources.Enemy_2,
                Properties.Resources.Enemy3,
            };
            return byType[type];
        }

        private void CreatePlayerBullet()
        {
            Bullet bullet = player.Fire(Properties.Resources.bullet, bulletSpeed);
            bullet.AddTo(form);
            playerFire.Add(bullet);
            gameObjects.Add(bullet);  // Register in master list
        }

        private Bullet MakeEnemyBullet()
        {
            Bullet bullet = new Bullet(Properties.Resources.bulletenemy, 0, 0, 14, 14, 10, BulletDirection.Down);
            bullet.AddTo(form);
            return bullet;
        }

        private void HandleEnemyFire()
        {
            enemyFireCurrentTime++;
            if (enemyFireCurrentTime >= enemyFireGenerationTime)
            {
                CreateEnemyBullet();
                enemyFireCurrentTime = 0;
            }
        }

        private void CreateEnemyBullet()
        {
            if (enemy == null) return;

            switch (enemy.EnemyType)
            {
                case 0: FireEnemySingleBullet(); break;
                case 1: FireEnemyDoubleBullet(); break;
                case 2: FireEnemyRapidBullet(); break;
            }
        }

        private void FireEnemySingleBullet()
        {
            Bullet bullet = MakeEnemyBullet();
            bullet.X = enemy.X + (enemy.Width - bullet.Width) / 2;
            bullet.Y = enemy.Y + enemy.Height;
            enemyFire.Add(bullet);
            gameObjects.Add(bullet);
        }

        private void FireEnemyDoubleBullet()
        {
            for (int offset = -15; offset <= 15; offset += 30)
            {
                Bullet bullet = MakeEnemyBullet();
                bullet.X = enemy.X + (enemy.Width - bullet.Width) / 2 + offset;
                bullet.Y = enemy.Y + enemy.Height;
                bullet.HorizontalDrift = offset > 0 ? 1 : -1;
                enemyFire.Add(bullet);
                gameObjects.Add(bullet);
            }
        }

        private void FireEnemyRapidBullet()
        {
            Bullet bullet = MakeEnemyBullet();
            bullet.X = enemy.X + (enemy.Width - bullet.Width) / 2;
            bullet.Y = enemy.Y + enemy.Height;
            enemyFire.Add(bullet);
            gameObjects.Add(bullet);

            Bullet bullet2 = MakeEnemyBullet();
            bullet2.X = bullet.X;
            bullet2.Y = bullet.Y + 20;
            bullet2.Sprite.Visible = true;
            enemyFire.Add(bullet2);
            gameObjects.Add(bullet2);
        }

        
        private void MoveBullets()
        {
    
        }

        private void RemoveBullets()
        {
            for (int i = playerFire.Count - 1; i >= 0; i--)
            {
                if (playerFire[i].Sprite.Bottom <= 0)
                {
                    RemoveBullet(playerFire, i);
                }
            }

            for (int i = enemyFire.Count - 1; i >= 0; i--)
            {
                if (enemyFire[i].Y >= form.ClientSize.Height || !enemyFire[i].Sprite.Visible)
                {
                    RemoveBullet(enemyFire, i);
                    continue;
                }

                if (collisionManager.EnemyBulletHitWall(enemyFire[i], walls))
                {
                    RemoveBullet(enemyFire, i);
                }
            }
        }

        private void RemoveBullet(List<Bullet> bullets, int index)
        {
            Bullet bullet = bullets[index];
            gameObjects.Remove(bullet);
            form.Controls.Remove(bullet.Sprite);
            bullet.Sprite.Dispose();
            bullets.RemoveAt(index);
        }

        private void SpawnPills()
        {
            pillSpawnTimer++;
            if (pillSpawnTimer < pillSpawnInterval) return;
            pillSpawnTimer = 0;
            SpawnScorePill();
            SpawnHealthPill();
        }

        private void SpawnScorePill()
        {
            scorePills.Add(CreatePill(Color.Gold, "S"));
        }

        private void SpawnHealthPill()
        {
            healthPills.Add(CreatePill(Color.LimeGreen, "H"));
        }

        private PictureBox CreatePill(Color color, string text)
        {
            PictureBox pill = new PictureBox();
            pill.Width = 20;
            pill.Height = 20;
            pill.BackColor = color;
            pill.BorderStyle = BorderStyle.FixedSingle;
            pill.Left = random.Next(20, form.ClientSize.Width - 30);
            pill.Top = random.Next(80, form.ClientSize.Height - 200);

            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lbl.ForeColor = Color.Black;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = false;
            lbl.Width = pill.Width;
            lbl.Height = pill.Height;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            pill.Controls.Add(lbl);

            form.Controls.Add(pill);
            return pill;
        }

        private void MovePills()
        {
            MovePillList(scorePills);
            MovePillList(healthPills);
        }

        private void MovePillList(List<PictureBox> pills)
        {
            for (int i = pills.Count - 1; i >= 0; i--)
            {
                pills[i].Top += pillSpeed;
                if (pills[i].Top > form.ClientSize.Height)
                {
                    pills[i].Top = random.Next(-60, -20);
                    pills[i].Left = random.Next(20, form.ClientSize.Width - 30);
                }
            }
        }

        private void DetectCollisions()
        {
            // Targeted collision methods (preserve specific game logic)
            collisionManager.HandleEnemyBullets(player, enemyFire, form, ResetEnemyHitTimer);

            bool enemyKilled = collisionManager.HandlePlayerBulletsAgainstEnemy(playerFire, enemy, form);
            if (enemyKilled)
            {
                DestroyCurrentEnemy();
                CreateEnemy();
            }

            collisionManager.HandlePlayerBulletsAgainstWalls(playerFire, walls, form);
            collisionManager.HandlePillCollection(player, scorePills, healthPills, form, AddScore);
        }

        private void ResetEnemyHitTimer()
        {
            timeWithoutEnemyHit = 0;
        }

        private void DestroyCurrentEnemy()
        {
            enemyHits++;
            AddScore(10);
            gameObjects.Remove(enemy);
            enemy.Destroy(form);
            enemy = null;
        }

        private void AddScore(int points)
        {
            score += points;
            if (score > 0 && score % 100 == 0)
            {
                player.Lives = Math.Min(player.Lives + 1, 5);
            }
            UpdateScoreBoard();
        }

        private void CheckLevelUp()
        {
            if (level == 1 && enemyHits >= Level2Threshold)
            {
                level = 2;
                enemySpeed = 7;
                bulletSpeed = 14;
                enemyFireGenerationTime = 12;
                pillSpawnInterval = 200;
                UpdateScoreBoard();
                ShowLevelUpMessage();
            }
        }

        private void ShowLevelUpMessage()
        {
            Label lvlUpMsg = new Label();
            lvlUpMsg.AutoSize = false;
            lvlUpMsg.Width = 300;
            lvlUpMsg.Height = 40;
            lvlUpMsg.Left = (form.ClientSize.Width / 2) - 150;
            lvlUpMsg.Top = (form.ClientSize.Height / 2) - 20;
            lvlUpMsg.BackColor = Color.FromArgb(200, 0, 0, 0);
            lvlUpMsg.ForeColor = Color.Gold;
            lvlUpMsg.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lvlUpMsg.TextAlign = ContentAlignment.MiddleCenter;
            lvlUpMsg.Text = "LEVEL 2 !";
            form.Controls.Add(lvlUpMsg);
            lvlUpMsg.BringToFront();

            Timer removeMsg = new Timer();
            removeMsg.Interval = 1500;
            removeMsg.Tick += delegate
            {
                form.Controls.Remove(lvlUpMsg);
                lvlUpMsg.Dispose();
                removeMsg.Stop();
                removeMsg.Dispose();
            };
            removeMsg.Start();
        }

        private void CheckGameResult()
        {
            if (player.Health <= 0)
            {
                player.Lives--;
                if (player.Lives > 0)
                {
                    player.Health = 50;
                    timeWithoutEnemyHit = 0;
                    UpdateScoreBoard();
                }
                else
                {
                    ShowEndScreen(Properties.Resources.GameOver, "Play Again");
                }
            }
            else if (enemyHits >= enemiesToWin && level >= 2)
            {
                ShowEndScreen(Properties.Resources.YouWon, "Play Again");
            }
        }

        private void ShowEndScreen(Image img, string playButtonText)
        {
            gameEnded = true;
            gameLoop.Enabled = false;

            if (score > highScore) highScore = score;

            frmGameEnd newform = new frmGameEnd(img, playButtonText, score, highScore);
            DialogResult result = newform.ShowDialog();

            if (result == DialogResult.Yes) Start();
            if (result == DialogResult.No) form.Close();
        }
    }
}
