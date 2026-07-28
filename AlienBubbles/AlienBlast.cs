using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AlienBubbles
{
    public class AlienBlast : Sprite
    {
        public Enemy FromEnemy;
        public Vector2 InitialLocation;
        public float InitialScale; // Scale of enemy when blast was fired

        // How many pixels alien blast moves per second
        public const float NORMAL_MOVESPEED = 400.0f;
        public float MoveSpeed = NORMAL_MOVESPEED;

        public AlienBlast(Game1 theGame, Enemy fromEnemy) : base(theGame)
        {
            Tex = TheGame.txAlienBlast;
            FromEnemy = fromEnemy;
            InitialScale = fromEnemy.Scale;

            // Middle of alien
            int middleX = (FromEnemy.Width / 2) + FromEnemy.X;

            InitialLocation = new Vector2(
                middleX - (Width / 2),
                FromEnemy.Location.Y + Height + 3);
            Location = new Vector2(InitialLocation.X, InitialLocation.Y);
        }

        public override void Update(GameTime gameTime)
        {
            Scale = InitialScale + ((Location.Y - InitialLocation.Y) / (TheGame.Height - InitialLocation.Y));            

            Fly(gameTime);
        }

        public void Fly(GameTime gameTime)
        {
            // How far should the blasts fly
            float flyY = (float)gameTime.ElapsedGameTime.TotalSeconds * MoveSpeed; 

            if (Location.Y < TheGame.Height)
            {
                Location = new Vector2(Location.X, Location.Y + flyY);

                // Check for collision
                CheckCollision();
            }
            else
            {
                Destroyed = true;
            }

        }

        public void CheckCollision()
        {
            foreach (Ship ship in TheGame.World.Ships)
            {
                // Use the bottom half of the ship as the collision area
                var collision = false;
                var shipRect = new Rectangle(
                    ship.X,
                    ship.Y + (ship.Height / 2),
                    ship.Width,
                    ship.Height / 2);
                Rect.Intersects(ref shipRect, out collision);
                if (collision && ship.WaitToPlayTicks == 0 && !ship.GameOver)
                {
                    // Blow up the alien blast
                    BlowUp();

                    // The ship takes a hit
                    ship.TakeHit();
                }
            }
        }

        public void BlowUp()
        {
            var explosion = new Explosion(TheGame, Location, Scale, false);
            TheGame.World.CurrentLevel.Explosions.Add(explosion);

            Destroyed = true;
        }



    }
}
