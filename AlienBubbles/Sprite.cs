using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AlienBubbles
{
    public class Sprite
    {
        public Game1 TheGame;
        public Vector2 Location;
        public Texture2D Tex;
        public float Scale = 1.0f;
        public bool Destroyed = false;

        public Sprite(Game1 theGame)
        {
            TheGame = theGame;
        }

        public virtual int Width
        {
            get { return Convert.ToInt32(Tex.Width * Scale); }
        }

        public virtual int Height
        {
            get { return Convert.ToInt32(Tex.Height * Scale); }
        }

        public int X
        {
            get { return Convert.ToInt32(Location.X); }
        }

        public int Y
        {
            get { return Convert.ToInt32(Location.Y); }
        }

        public Rectangle Rect
        {
            get
            {
                return new Rectangle(X, Y, Width, Height);
            }
        }

        public virtual Vector2 Center
        {
            get
            {
                return new Vector2(Location.X + (Width / 2), Location.Y + (Height / 2));
            }
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (!Destroyed)
                spriteBatch.Draw(Tex, Rect, Color.White);
        }

        public virtual void Update(GameTime gameTime)
        {
           
        }


    }
}
