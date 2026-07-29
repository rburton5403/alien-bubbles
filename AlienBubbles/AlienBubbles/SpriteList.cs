using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace AlienBubbles
{
    public class SpriteList<T> : List<T>
    {
        public SpriteList(Game1 theGame)
            : base()
        {

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < Count; i++)
            {
                var sprite = this[i] as Sprite;
                sprite.Draw(spriteBatch);
            }
        }

        public void Update(GameTime gameTime)
        {
            for (int i = 0; i < Count; i++)
            {
                var sprite = this[i] as Sprite;
                sprite.Update(gameTime);
            }
            cleanup();
        }

        private void cleanup()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                var sprite = this[i] as Sprite;
                if (sprite.Destroyed) RemoveAt(i);              
            }
        }

       

    }
}
