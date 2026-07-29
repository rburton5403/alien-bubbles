using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Media;
using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;

namespace BubblesGame
{
    public partial class BubblesWindow : Form
    {
        public const float SHIP_MOVESPEED = 50f;
        public const int ENEMY_MOVESPEED = 5;
        public const int ROCKET_MOVESPEED = 15;
        public const int ROCKET_RECOVERY_TICKS = 4000000;
        public const int BLAST_MOVESPEED = 10;
        public const int WAIT_SPAWN_TICKS = 10000000;
        
        Device DX_Device = null; 

        public bool InGame = false;
        public int CurrentLevel = 1;
        public List<Enemy> Enemies;
        public static Random Rand = new Random();
        public List<Ship> Ships;
        public List<ShipRocket> ShipRockets;
        public List<Explosion> Explosions;
        public List<AlienBlast> AlienBlasts;
        public ISoundEngine SoundEngine;

        public BubblesWindow()
        {
            InitializeComponent();

            
        }

        public bool InitializeDirect3D()
        {
            try
            {
                PresentParameters pps = new PresentParameters();
                pps.Windowed = true; // Specify that it will be in a window
                pps.SwapEffect = SwapEffect.Discard; // After the current screen is drawn, it will be automatically // deleted from memory
                DX_Device = new Device(0, DeviceType.Hardware, this, CreateFlags.SoftwareVertexProcessing, pps); // Put everything into the device
                return true;
            }
            catch (DirectXException e)
            {
                MessageBox.Show(e.ToString(), "Error"); // Handle all the exceptions
                return false;
            }
        }

        private void loadSounds()
        {
            SoundEngine.AddSoundSourceFromIOStream(Sounds.explosion_01, "exp1");
            SoundEngine.AddSoundSourceFromIOStream(Sounds.explosion_02, "exp2");
            SoundEngine.AddSoundSourceFromIOStream(Sounds.explosion_03, "exp3");
            SoundEngine.AddSoundSourceFromIOStream(Sounds.explosion_04, "exp4");
            SoundEngine.AddSoundSourceFromIOStream(Sounds.Arcade_Explo_A, "exp5");
        }

        public void CheckMoveShip()
        {
            KeyStateInfo leftArrow = KeyboardInfo.GetKeyState(Keys.Left);
            KeyStateInfo rightArrow = KeyboardInfo.GetKeyState(Keys.Right);

            if (leftArrow.IsPressed)
            {
                Ships[0].MoveShipLeft();
            }
            else if (rightArrow.IsPressed)
            {
                Ships[0].MoveShipRight();
            }
        }

        public void CheckRespawnShip()
        {
            foreach (var ship in Ships)
            {
                ship.CheckRespawn();
            }
        }

        public void CheckFireRocket()
        {
            KeyStateInfo ctrl = KeyboardInfo.GetKeyState(Keys.ControlKey);

            if (ctrl.IsPressed && Ships[0].CanFireRocket())
            {
                Ships[0].FireRocket(); 
            }
        }

        public void CheckFireAliens()
        {
            foreach (var enemy in Enemies)
            {
                enemy.CheckFire();
            }
        }

        private void BubblesWindow_Load(object sender, EventArgs e)
        {           
        }

        private void btnQuitGame_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPlayGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        public void NewGame()
        {
            InGame = true;
            pnlIntro.Visible = false;
            pnlGame.Visible = true;
            pnlGame.Focus();

            // Reset our ship rockets
            ShipRockets = new List<ShipRocket>();

            // Reset explosions
            Explosions = new List<Explosion>();

            // Reset alien blasts
            AlienBlasts = new List<AlienBlast>();

            // Initialize our ships
            Ships = new List<Ship>();
            var player1 = new Ship(this);
            player1.Location = new Point(366, 474);
            Ships.Add(player1);

            // Start game play at level 1
            timerPlay.Start();
            StartLevel(1);
        }

        public void StopGame()
        {
            InGame = false;
            pnlIntro.Visible = true;
            pnlGame.Visible = false;
            pnlIntro.Focus();
            timerPlay.Stop();
        }

        private void BubblesWindow_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (InGame)
            {
                if (e.KeyChar == (char)27)
                {
                    if (MessageBox.Show("Are you sure you want to quit your game?", "Quit Game",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                    {
                        StopGame();
                    }
                }

                e.Handled = true;
            }
        }

        public void StartLevel(int level)
        {
            // Set the current level
            CurrentLevel = level;

            // Load all the enemies for this level
            LoadAllEnemies();

            // Update our scoreboard
            ResetScoreboard();
        }

        public void ResetScoreboard()
        {
        }

        public void DrawBackground()
        {
            var stars = Images.stars_sky_lg;

            var surface = new Surface(DX_Device, stars, Pool.Default);
            var sd = surface.Description;
            sd.Width = stars.Width;
            sd.Height = stars.Height;

         
            var s = DX_Device.CreateRenderTarget(ClientSize.Width, ClientSize.Height, Format.R8G8B8,
                MultiSampleType.None, 0, false);
            
            
            gfx.DrawImage(stars,
                new Rectangle(0, 0, ClientRectangle.Width, ClientRectangle.Height));

        }

        public void DrawShips(Graphics gfx)
        {
            foreach (var ship in Ships)
            {
                ship.Draw(gfx);
            }
        }

        public void DrawEnemies(Graphics gfx)
        {
            foreach (var enemy in Enemies)
            {
                // Draw the enemy
                if (!enemy.Destroyed)
                {
                    enemy.Draw(gfx);
                }

                // Draw any alien blasts for that enemy
                foreach (var blast in AlienBlasts)
                {
                    if (blast.FromEnemy == enemy)
                    {
                        blast.Draw(gfx);
                    }
                }

            }
        }

        public void DrawShipRockets(Graphics gfx)
        {
            foreach (var rocket in ShipRockets)
            {
                if (!rocket.Destroyed)
                {
                    rocket.Draw(gfx);
                }
            }
        }

        public void DrawExplosions(Graphics gfx)
        {
            foreach (var explosion in Explosions)
            {
                if (!explosion.Done)
                {
                    explosion.Draw(gfx);
                }
            }
        }

        public void DrawAlienBlasts(Graphics gfx)
        {
            foreach (var blast in AlienBlasts) 
            {
                if (!blast.Done)
                {
                    blast.Draw(gfx);
                }
            }
        }

        public void LoadAllEnemies()
        {
            // Create a new list of enemies
            Enemies = new List<Enemy>();

            // Add each enemy to the list one at a time
            for (int i = 0; i < CurrentLevel + 4; i++)
            {
                AddEnemy();
            }

        }

        public void AddEnemy()
        {
            // Create new enemy class
            var enemy = new Enemy(this);

            // Figure out where enemy needs to be on the screen
            int x = -1;
            int y = -1;
            while (x < 0 || x > ClientRectangle.Width - Images.bubblealiensmall.Width)
            {
                x = Rand.Next(ClientRectangle.Width - Images.bubblealiensmall.Width);
            }
            while (y < 0 || y > 350 - Images.bubblealiensmall.Height)
            {
                y = Rand.Next(350 - Images.bubblealiensmall.Height);
            }  
            enemy.Location = new Point(x, y);

            // Add the enemy to our enemy list
            Enemies.Add(enemy);
            
        }       

        private void timerPlay_Tick(object sender, EventArgs e)
        {
            // Check if should respawn ship
            CheckRespawnShip();

            // Check to see if we are pressing Left or Right
            CheckMoveShip();

            // Check to see if we should move our aliens
            CheckMoveAliens();

            // Check to fire from aliens
            CheckFireAliens();

            // Check to see if we press Ctrl to fire a rocket
            CheckFireRocket();                 

            // Fly all our rockets
            FlyAllRockets();

            // Animate the explosion
            AnimateExplosions();

            // Clean up destroyed rockets
            CleanupRockets();
     
            // Clean up destroyed aliens
            CleanupEnemies();

            // Clean up enemy explosions
            CleanupEnemyExplosions();

            // Clean up alien blasts
            CleanupAlienBlasts();

            // Check if advance to next level
            CheckAdvanceLevel();

            // Render a frame
            pnlGame.Invalidate();
        }

        public void FlyAllRockets()
        {
            foreach (var rocket in ShipRockets)
            {
                if (!rocket.Destroyed)
                {
                    rocket.Fly();
                }
            }

            foreach (var blast in AlienBlasts)
            {
                if (!blast.Done)
                {
                    blast.Fly();
                }
            }
        }

        public void AnimateExplosions()
        {
            foreach (var explosion in Explosions)
            {
                if (!explosion.Done)
                {
                    explosion.NextFrame();
                }
            }
        }

        public void CleanupRockets()
        {
            var list = new List<ShipRocket>();
            foreach (var rocket in ShipRockets)
            {
                if (rocket.Destroyed)
                {
                    list.Add(rocket);
                }
            }

            // Erase all rockets that have been destroyed
            foreach (var rocket in list)
            {
                ShipRockets.Remove(rocket);
            }
        }

        public void CleanupEnemies()
        {
            var list = new List<Enemy>();
            foreach (var enemy in Enemies)
            {
                if (enemy.Destroyed)
                {
                    // Make sure enemy does not have any alien blasts
                    var blasts = false;
                    foreach (var blast in AlienBlasts)
                    {
                        if (blast.FromEnemy == enemy) 
                        {
                            blasts = true;
                            break;
                        }
                    }

                    if (!blasts) list.Add(enemy);
                }
            }

            // Erase all enemies that have been destroyed
            foreach (var enemy in list)
            {
                Enemies.Remove(enemy);
            }
        }

        public void CleanupEnemyExplosions()
        {
            var list = new List<Explosion>();
            foreach (var explosion in Explosions)
            {
                if (explosion.Done)
                {
                    list.Add(explosion);
                }
            }

            foreach (var explosion in list)
            {
                Explosions.Remove(explosion);
            }
        }

        public void CleanupAlienBlasts()
        {
            var list = new List<AlienBlast>();
            foreach (var blast in AlienBlasts) 
            {
                if (blast.Done)
                {
                    list.Add(blast);
                }
            }

            foreach (var blast in list)
            {
                AlienBlasts.Remove(blast);
            }
        }

        public void CheckAdvanceLevel()
        {
            if (Enemies.Count == 0)
            {
                StartLevel(CurrentLevel + 1);
            }
        }

        public void Render()
        {
            if (DX_Device == null) // If the device is empty don't bother rendering
            {
                return;
            }

            DX_Device.Clear(ClearFlags.Target, Color.Black, 1.0f, 0); 
            DX_Device.BeginScene();

            // Draw background
            DrawBackground();

            // Drawing our ship
            DrawShips();

            // Drawing our aliens and alien blasts
            DrawEnemies();

            // Draw ship rockets
            DrawShipRockets();

            // Drawing explosions
            DrawExplosions();

            // Draw scoreboard

            // Present the frame 
            DX_Device.EndScene();
            DX_Device.Present();
        }
        
        public void CheckMoveAliens()
        {
            for (int i = 0; i < Enemies.Count; i++)
            {
                // Get the enemy
                var enemy = Enemies[i];

                // Check to move the alien
                enemy.CheckMove();


            }


        }
       

        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {
            RenderFrame(e.Graphics);
        }



    }
}
