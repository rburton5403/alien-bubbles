using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace AlienBubbles
{
    public class Powerup : Sprite
    {
        public const int TYPE_MACHINEROCKET = 0;

        // How many pixels does the powerups move per second
        public const float NORMAL_MOVESPEED = 150.0f;
        public float MoveSpeed = NORMAL_MOVESPEED;

        public int PowerupType;

        public Powerup(Game1 theGame, int powerupType, Vector2 centerLocation)
            : base(theGame)
        {
            PowerupType = powerupType;

            switch (PowerupType)
            {
                case TYPE_MACHINEROCKET:
                    Tex = TheGame.txMachineRocketPowerup;
                    break;
            }

            Location = new Vector2(
                centerLocation.X - (Width / 2),
                centerLocation.Y - (Height / 2));

        }

        public override void Update(GameTime gameTime)
        {
            // How far should the powerup drop
            float flyY = (float)gameTime.ElapsedGameTime.TotalSeconds * MoveSpeed; 

            if (Location.Y < TheGame.Height)
            {
                Location = new Vector2(Location.X, Location.Y + flyY);
            }
            else
            {
                Destroyed = true;
            }

            // Check collide with ship
            foreach (var ship in TheGame.World.Ships)
            {
                if (!ship.Destroyed)
                {
                    if (ship.Rect.Intersects(Rect))
                    {
                        Destroyed = true;

                        // Powerup ship
                        ship.Powerup_MachineRockets();
                    }
                }
            }
        }


    }
}
