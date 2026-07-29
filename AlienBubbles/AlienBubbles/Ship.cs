using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace AlienBubbles
{
    public class Ship : Sprite
    {
        public long LastFireTicks = 0; //Last time a rocket was fired (in ticks)
        public long WaitToPlayTicks = 0;
        public int ExtraLives = 4;
        public int Score = 0;
        public float Shields = 1.0f;  // 100%
        public Scoreboard Board;
        public int PlayerNumber = 1;
        public int Players = 1;
        public float RocketMoveSpeed;
        public long RocketRecoveryTicks;
        public long PowerdownEnds = 0;
        public bool GameOver = false;

        // How many pixels ship moves per second
        public const float NORMAL_MOVESPEED = 500.0f;
        public float MoveSpeed = NORMAL_MOVESPEED;

        // How many seconds you have to wait after you fire a rocket, before you can fire again
        public long ROCKET_RECOVERY_TICKS = Convert.ToInt32(TimeSpan.TicksPerSecond * (4f / 10f));

        // How many seconds you have to wait to spawn
        public long WAIT_SPAWN_TICKS = TimeSpan.TicksPerSecond * 1;

        // Is ship currently in play?
        public bool Playing
        {
            get
            {
                return !GameOver && WaitToPlayTicks == 0;
            }
        }

        public Ship(Game1 theGame, int playerNumber, int players) : base(theGame)
        {
            PlayerNumber = playerNumber;
            Players = players;
            if (PlayerNumber == 1) Tex = TheGame.txRedShip;
            if (PlayerNumber == 2) Tex = TheGame.txBlueShip;
            if (PlayerNumber == 3) Tex = TheGame.txGreenShip;
            Board = new Scoreboard(TheGame, this);
            RocketMoveSpeed = ShipRocket.NORMAL_MOVESPEED;
            RocketRecoveryTicks = ROCKET_RECOVERY_TICKS;
        }
        
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Playing)
            {
                spriteBatch.Draw(Tex, Rect, Color.White);
            }

            // Draw scoreboard
            Board.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            if (GameOver) return;

            CheckMove(gameTime);
            CheckFire(gameTime);
            CheckCollideEnemy(gameTime);
            CheckRespawn(gameTime);

            // Check for powerdown
            if (PowerdownEnds > 0 && DateTime.Now.Ticks > PowerdownEnds)
            {
                Powerdown_MachineRockets();
            }
        }

        public void MoveShipTowards(Vector2 destination, GameTime gameTime)
        {
            if (WaitToPlayTicks > 0) return;
            
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // How many pixels should we move
            float pixels = elapsed * MoveSpeed;

            // How far away are we?
            var dist = Vector2.Distance(Location, destination);

            // If we are moving farther than our destination, only move how far we need to move
            if (pixels > dist) pixels = dist;
            
            // Move us               
            if (dist > 0)
            {
                // Move us
                Location = Vector2.Lerp(Location, destination, pixels / dist);

                // But keep us in the game area
                if (Location.X < 0) Location.X = 0;
                if (Location.X > TheGame.Width - Width - 1) Location.X = TheGame.Width - Width - 1;
                if (Location.Y < 0) Location.Y = 0;
                if (Location.Y > TheGame.Height - Height - 1) Location.Y = TheGame.Height - Height - 1; 
            }
        }

        public void MoveShipLeft(GameTime gameTime)
        {
            if (WaitToPlayTicks > 0) return;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float x = Location.X - elapsed * MoveSpeed;
            if (x < 0) x = 0;

            Location = new Vector2(x, Location.Y);
        }

        public void MoveShipRight(GameTime gameTime)
        {
            if (WaitToPlayTicks > 0) return;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float x = Location.X + elapsed * MoveSpeed;
            if (x > TheGame.Width - Width - 1) x = TheGame.Width - Width - 1;

            Location = new Vector2(x, Location.Y);
        }

        public void MoveShipUp(GameTime gameTime)
        {
            if (WaitToPlayTicks > 0) return;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float y = Location.Y - elapsed * MoveSpeed;
            if (y < 0) y = 0;

            Location = new Vector2(Location.X, y);
        }

        public void MoveShipDown(GameTime gameTime)
        {
            if (WaitToPlayTicks > 0) return;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float y = Location.Y + elapsed * MoveSpeed;
            if (y > TheGame.Height - Height - 1) y = TheGame.Height - Height - 1; 

            Location = new Vector2(Location.X, y);
        }
        
        public bool CanFireRocket()
        {
            if (WaitToPlayTicks > 0) return false;
            if (LastFireTicks == 0) return true;

            return (DateTime.Now.Ticks > LastFireTicks + RocketRecoveryTicks);
        }

        public void FireRocket()
        {
            // Create a new rocket
            var rocket = new ShipRocket(TheGame, this, RocketMoveSpeed);
            TheGame.World.ShipRockets.Add(rocket);

            // Remember the current time (in ticks)
            LastFireTicks = DateTime.Now.Ticks;
        }

        public void CheckCollideEnemy(GameTime gameTime)
        {
            if (!Playing) return;

            foreach (var e in TheGame.World.CurrentLevel.Enemies)
            {
                if (!e.Destroyed)
                {
                    if (Rect.Intersects(e.Rect))
                    {
                        BlowUp();
                        e.BlowUp();
                    }
                }
            }
        }

        public void BlowUp()
        {
            // Zero out our shields
            Shields = 0;

            // Start a new explosion
            var explosion = new Explosion(TheGame, Center, Scale * 2f, false);
            TheGame.World.CurrentLevel.Explosions.Add(explosion);                  

            // Check for end of game
            if (ExtraLives > 0)
            {
                // Wait to spawn
                WaitToPlay();
            }
            else
            {
                // End game for player
                EndGame();       
            }
        }

        public void EndGame()
        {
            GameOver = true;
        }

        public void WaitToPlay()
        {
            WaitToPlayTicks = DateTime.Now.Ticks + WAIT_SPAWN_TICKS;
        }

        public void CheckMove(GameTime gameTime)
        {   
            // Player #1 move (mouse)
            if (PlayerNumber == 1)
            {
                MoveShipTowards(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), gameTime);
            }

            // Player #2 move (arrow keys)
            if (PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.Left))
            {
                MoveShipLeft(gameTime);
            }
            if (PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.Right))
            {
                MoveShipRight(gameTime);
            }
            if (PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.Up))
            {
                MoveShipUp(gameTime);
            }
            if (PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.Down))
            {
                MoveShipDown(gameTime);
            }

            // Player #3 move (wasd)
            if (PlayerNumber == 3 && Keyboard.GetState().IsKeyDown(Keys.A))
            {
                MoveShipLeft(gameTime);
            }
            if (PlayerNumber == 3 && Keyboard.GetState().IsKeyDown(Keys.D))
            {
                MoveShipRight(gameTime);
            }
            if (PlayerNumber == 3 && Keyboard.GetState().IsKeyDown(Keys.W))
            {
                MoveShipUp(gameTime);
            }
            if (PlayerNumber == 3 && Keyboard.GetState().IsKeyDown(Keys.S))
            {
                MoveShipDown(gameTime);
            }

        }

        public void CheckRespawn(GameTime gameTime)
        {
            if (WaitToPlayTicks > 0 && DateTime.Now.Ticks > WaitToPlayTicks)
            {
                Respawn();
            }
        }

        public void Respawn()
        {
            // Make sure we have lives to respawn
            if (ExtraLives > 0)
            {
                // Decrease # of available lives
                ExtraLives--;

                // Reset Shields for new ship
                Shields = 1.0f;

                // Reset ship back to starting position
                ResetPosition(TheGame.World.Players);
            }
            else
            {
                EndGame();
            }

            // Start gameplay again
            WaitToPlayTicks = 0;
        }

        public void CheckFire(GameTime gameTime)
        {
            if (
                (
                    (TheGame.World.Players == 1 && PlayerNumber == 1 && Mouse.GetState().LeftButton == ButtonState.Pressed) ||
                    (TheGame.World.Players == 2 && PlayerNumber == 1 && Mouse.GetState().LeftButton == ButtonState.Pressed) ||
                    (TheGame.World.Players == 2 && PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.RightControl)) ||
                    (TheGame.World.Players == 3 && PlayerNumber == 1 && Mouse.GetState().LeftButton == ButtonState.Pressed) || 
                    (TheGame.World.Players == 3 && PlayerNumber == 2 && Keyboard.GetState().IsKeyDown(Keys.RightControl)) ||
                    (TheGame.World.Players == 3 && PlayerNumber == 3 && Keyboard.GetState().IsKeyDown(Keys.LeftControl))
                )
                && CanFireRocket()
            )
            {
                FireRocket();
            }
        }

        public void ResetPosition(int players)
        {
            Vector2 left = new Vector2(TheGame.Width / 3 - (Width / 2), TheGame.Height - Height);
            Vector2 middle = new Vector2((TheGame.Width / 2) - (Tex.Width / 2), TheGame.Height - Height);
            Vector2 right = new Vector2(TheGame.Width / 3 * 2 - (Width / 2), TheGame.Height - Height);
            
            switch (players)
            {
                case 1:
                    Location = middle;
                    break;

                case 2:
                    if (PlayerNumber == 1)
                    {
                        Location = right;
                    }
                    else if (PlayerNumber == 2)
                    {
                        Location = left;
                    }
                    break;
                case 3:
                    if (PlayerNumber == 1)
                    {
                        Location = right;
                    }
                    else if (PlayerNumber == 2)
                    {
                        Location = middle;
                    }
                    else if (PlayerNumber == 3)
                    {
                        Location = left;
                    }
                    break;
            }
        }

        public void TakeHit()
        {
            // Descrease our shields
            Shields -= (float)Game1.Rand.Next(100) / 100f * 0.25f;

            // Blow up the ship
            if (Shields < 0)
            {
                BlowUp();
            }
        }

        public void Powerup_MachineRockets()
        {
            RocketMoveSpeed = ShipRocket.MACHINEROCKET_MOVESPEED;
            RocketRecoveryTicks = ROCKET_RECOVERY_TICKS / 4;
            PowerdownEnds = DateTime.Now.Ticks + (TimeSpan.TicksPerSecond * 20);

            // Award points for powerup
            Score += 100;
        }

        public void Powerdown_MachineRockets()
        {
            RocketMoveSpeed = ShipRocket.NORMAL_MOVESPEED;
            RocketRecoveryTicks = ROCKET_RECOVERY_TICKS;
            PowerdownEnds = 0;
        }
        


    }
}
