using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace AlienBubbles
{
    public class Background : Sprite
    {
        // How many pixels background scrolls per second
        public const float NORMAL_MOVESPEED = 100.0f;
        public float MoveSpeed = NORMAL_MOVESPEED;
        private float backgroundOffsetY = 0; // bottom position within the starfield

        public Background(Game1 theGame)
            : base(theGame)
        {
            Tex = TheGame.txBackground;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {

            int y = (int)Math.Truncate(backgroundOffsetY);

            // See how much starfield to copy, and see if we run out of starfield
            int heightToCopy = TheGame.viewportRect.Height;
            int overage = 0;
            // See if run out of starfield
            if (y - heightToCopy < 0)
            {
                // See how much it is over
                overage = (y - heightToCopy) * -1;

                // Only copy the remaining part
                heightToCopy = TheGame.viewportRect.Height - overage;
            }

            // Copy the first part of the background 
            var sourceRect = new Rectangle(
                0, y - heightToCopy,
                Tex.Width,
                heightToCopy);

            var destRect = new Rectangle(
                0, overage,
                TheGame.viewportRect.Width,
                heightToCopy);

            spriteBatch.Draw(Tex, destRect, sourceRect, Color.White);

            // Now draw rest of the background 
            if (overage > 0)
            {
                // The overage tells us how much to copy 
                var sourceRect2 = new Rectangle(
                    0, Tex.Height - overage,
                    Tex.Width,
                    overage);

                var destRect2 = new Rectangle(
                    0, 0,
                    TheGame.viewportRect.Width,
                    overage);

                spriteBatch.Draw(Tex, destRect2, sourceRect2, Color.White);
            }

        }

        public override void Update(GameTime gameTime)
        {
            backgroundOffsetY -= ((float)gameTime.ElapsedGameTime.TotalSeconds * MoveSpeed);
            if (backgroundOffsetY < 0)
            {
                backgroundOffsetY += Tex.Height;
            }
        }


    }
}
