using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AlienBubbles
{
    public class Enemy : Sprite
    {
        // How many pixels enemy moves per second
        public const float NORMAL_MOVESPEED = 200.0f;
        public float MoveSpeed = NORMAL_MOVESPEED;

        // Where the enemy is moving towards
        public Vector3 Destination;

        // When will the enemy fire NEXT?
        public long NextFireTicks = 0;

        // How much energy enemy has left
        public float Shields = 1.0f;

        // Is this a boss?
        public bool Boss = false;

        public Enemy(Game1 theGame, bool boss) : base(theGame)
        {
            Tex = TheGame.txAlien;
            Boss = boss;

            // Random scale between 0.5 and 1.0f
            Scale = ((float)Game1.Rand.Next(50) / 50f) + 0.5f;
            if (Boss)
            {
                Scale = 3f; // extra big alien every once in a while!
                Shields = 20.0f;
            }

            // Position enemy middle of screen, above (off) screen
            Location = new Vector2(Game1.Rand.Next(TheGame.Width - Width), -100f);

            // Determine where we need to go
            ChangeDestination();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Shields > 0.5f)
                spriteBatch.Draw(Tex, Rect, Color.White);
            else
                spriteBatch.Draw(Tex, Rect, Color.Gray);
        }

        public override void Update(GameTime gameTime)
        {
            Move(gameTime);
            CheckFire(gameTime);
        }

        public void Move(GameTime gameTime)
        {
            // If we are at our destination
            var destination = new Vector2(Destination.X, Destination.Y);
            if (Vector2.Equals(Location, destination))
            {
                // Roll and see if we should move
                if (Game1.Rand.Next(1000) > 990) ChangeDestination();
            }
            else // Move us towards our destination
            {
                // How much time has elapsed since last update
                float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

                // How many pixels should we move
                float pixels = elapsed * MoveSpeed;

                // How far away are we?
                var dist = Vector2.Distance(Location, destination);

                // If we are moving farther than our destination, only move how far we need to move
                if (pixels > dist) pixels = dist;

                // Move the enemy                
                Location = Vector2.Lerp(Location, destination, pixels / dist);

                // Change scale of enemy
                var newScale = Vector2.Lerp(new Vector2(Scale, 0), new Vector2(Destination.Z, 0), pixels / dist);
                Scale = newScale.X;
            }
        }

        public void ChangeDestination()
        {
            float x = Game1.Rand.Next(TheGame.Width - Width);
            float y = Game1.Rand.Next(350);
            float scale = ((float)Game1.Rand.Next(50) / 50f) + 0.5f;
            if (Boss) scale = Scale; // Don't adjust scale if boss

            Destination = new Vector3(x, y, scale);
        }

        public void BlowUp()
        {
            // Start a new explosion
            var explosion = new Explosion(TheGame, Center, Scale * 2f, false);
            TheGame.World.CurrentLevel.Explosions.Add(explosion);

            Destroyed = true;

            // See if should show smoke
            if (Game1.Rand.Next(100) > 50)
            {
                var smoke = new Explosion(TheGame,
                    new Vector2(
                        Center.X + (Game1.Rand.Next(50) - 25),
                        Center.Y + (Game1.Rand.Next(50) - 25)),
                    Scale * 4f,
                    true);
                TheGame.World.CurrentLevel.Explosions.Insert(0, smoke);
            }

            // See if should drop powerup
            if (Game1.Rand.Next(100) > 90)
            {
                // If all ships already have powerups then don't drop any
                bool needPowerup = false;
                foreach (var ship in TheGame.World.Ships)
                {
                    // If ship not destroyed and NOT powered-up
                    if (!ship.Destroyed && ship.PowerdownEnds == 0)
                    {
                        needPowerup = true;
                        break;
                    }
                }

                if (needPowerup)
                {
                    var powerup = new Powerup(TheGame, Powerup.TYPE_MACHINEROCKET, Center);
                    TheGame.World.CurrentLevel.Powerups.Add(powerup);
                }
            }
        }

        public void Fire()
        {
            // Start a new blast
            var blast = new AlienBlast(TheGame, this);
            TheGame.World.CurrentLevel.AlienBlasts.Add(blast);

            // Determine next time to fire
            CalcNextFire();
        }

        // Calculate next time enemy should fire
        public void CalcNextFire()
        {
            var percent = (float)Game1.Rand.Next(100) / 100f;
            var ticks = percent * TimeSpan.TicksPerSecond * 5f; // up to 10 seconds

            NextFireTicks = DateTime.Now.Ticks + Convert.ToInt64(ticks);
        }

        public void CheckFire(GameTime gameTime)
        {
            // Don't fire if we've been blown up!
            if (Destroyed) return;

            if (NextFireTicks == 0)
            {
                CalcNextFire();
            }
            else if (DateTime.Now.Ticks > NextFireTicks)
            {
                // Is there a ship below the enemy?
                var enemyFirePath = new Rectangle(X - 50, Y, Width + 100, TheGame.Height - Y);
                
                // Look at ships
                bool shipInPath = false;
                foreach (var ship in TheGame.World.Ships)
                {
                    if (!ship.GameOver && ship.WaitToPlayTicks == 0)
                    {
                        if (enemyFirePath.Intersects(ship.Rect))
                        {
                            shipInPath = true;
                            break;
                        }
                    }
                }

                if (shipInPath)
                {
                    Fire();
                }
            }
        }

        public void TakeHit(Ship fromShip)
        {
            Shields -= (float)Game1.Rand.Next(100) / 100f;

            if (Shields < 0)
            {
                // Blow up the enemy
                BlowUp();

                // Award points to player
                if (Boss)
                {
                    fromShip.Score += 500;
                }
                else
                {
                    fromShip.Score += 50;
                }
            }
            else
            {
                // Award points just for hitting the enemy, period
                fromShip.Score += 2;
            }

        }





    }
}
