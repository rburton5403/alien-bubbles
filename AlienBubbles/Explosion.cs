using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;

namespace AlienBubbles
{
    public class Explosion : Sprite
    {
        public int CurrentFrame = 0;
        public Enemy BlowingUp;
        public long ExplosionStartedTicks; // What time explosion started
        public bool SmokeOnly = false;

        // How many ticks should animation last
        public long TicksToShow;

        // How many ticks does an explosion last
        public long EXPLOSION_TICKS = TimeSpan.TicksPerSecond * 1;

        // How many ticks does a smoke last
        public long SMOKE_TICKS = TimeSpan.TicksPerSecond * 2;

        public override int Width
        {
            get
            {
                return base.Width / 4;
            }
        }

        public override int Height
        {
            get
            {
                return base.Height / 4;
            }
        }

        public Explosion(Game1 theGame, Vector2 centerLocation, float scale, bool smokeOnly) : base(theGame)
        {
            Tex = TheGame.txExplosion;
            Scale = scale;
            Location.X = centerLocation.X - (Width / 2);
            Location.Y = centerLocation.Y - (Height / 2);
            SmokeOnly = smokeOnly;

            if (!SmokeOnly)
                TicksToShow = EXPLOSION_TICKS;
            else
                TicksToShow = SMOKE_TICKS;

            ExplosionStartedTicks = DateTime.Now.Ticks;

            if (!smokeOnly) PlayExplosion();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (CurrentFrame > 15) return;

            int x = CurrentFrame % 4;
            int y = CurrentFrame / 4;

            var tx = TheGame.txExplosion;
            if (SmokeOnly) tx = TheGame.txSmoke;

            spriteBatch.Draw(tx, 
                new Rectangle(X, Y, Width, Height),
                new Rectangle(x * 64, y * 64, 64, 64),
                Color.White); 
        }

        public override void Update(GameTime gameTime)
        {           
            // Total ticks explosion has lasted so far
            long ticks = DateTime.Now.Ticks - ExplosionStartedTicks;

            // Figure out what percentage of the explosion has already happened
            float percent = (float)ticks / (float)TicksToShow;

            // Determine what frame we are on 
            CurrentFrame = Convert.ToInt32(percent * 16f) - 1;

            // If all frames shown, then stop animation
            if (CurrentFrame > 15)
            {
                Destroyed = true;
            }
        }

        public void PlayExplosion()
        {
            int explosion = 0;
            while (explosion < 1 || explosion > 5)
            {
                explosion = Game1.Rand.Next(5);
            }

            switch (explosion)
            {
                case 1:
                    TheGame.seExplosion1.Play();
                    break;
                case 2:
                    TheGame.seExplosion2.Play();
                    break;
                case 3:
                    TheGame.seExplosion3.Play();
                    break;
                case 4:
                    TheGame.seExplosion4.Play();
                    break;
                case 5:
                    TheGame.seExplosion5.Play();
                    break;
            }
        }


    }
}
