using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AlienBubbles
{
    public class ShipRocket : Sprite
    {
        // How many pixels rockets move per second
        public const float NORMAL_MOVESPEED = 700.0f;
        public const float MACHINEROCKET_MOVESPEED = NORMAL_MOVESPEED * 3f;
        public float MoveSpeed = NORMAL_MOVESPEED;

        // Who fired the rocket
        public Ship FiredBy;

        public ShipRocket(Game1 theGame, Ship firedBy, float moveSpeed) : base(theGame)
        {
            Tex = TheGame.txShipRocket;
            FiredBy = firedBy;
            MoveSpeed = moveSpeed;

            // Middle of ship
            float middleX = (FiredBy.Width / 2) + FiredBy.Location.X;

            Location = new Vector2(
                middleX - (Width / 2),
                FiredBy.Location.Y - Height - 10);
        }

        public override void Update(GameTime gameTime)
        {
            Fly(gameTime);
        }

        public void Fly(GameTime gameTime)
        {
            if (Destroyed) return;

            var flyY = (float)gameTime.ElapsedGameTime.TotalSeconds * MoveSpeed; 

            if (Y + Height > 0)
            {
                Location = new Vector2(Location.X,
                    Location.Y - flyY);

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
            foreach (var enemy in TheGame.World.CurrentLevel.Enemies)
            {
                // If the enemy has not been destroyed, then check to see
                // if the rocket collides with the enemy
                if (!enemy.Destroyed)
                {
                    var collision = false;
                    var enemyRect = enemy.Rect;
                    Rect.Intersects(ref enemyRect, out collision);
                    if (collision)
                    {
                        // Blow up the rocket
                        BlowUp();

                        // Enemy takes a hit
                        enemy.TakeHit(FiredBy);
                    }
                }
            }

            // Check to see if shoot alien blast
            foreach (var blast in TheGame.World.CurrentLevel.AlienBlasts)
            {
                if (!blast.Destroyed && !blast.FromEnemy.Boss)
                {
                    if (Rect.Intersects(blast.Rect))
                    {
                        BlowUp();
                        blast.BlowUp();

                        // Award points 
                        FiredBy.Score += 1;
                    }
                }
            }
        }

        // Blow up the rocket
        public void BlowUp()
        {
            // Flag the rocket as destroyed
            Destroyed = true;

            var explosion = new Explosion(TheGame, Location, Scale, false);
            TheGame.World.CurrentLevel.Explosions.Add(explosion);
        }




    }
}
