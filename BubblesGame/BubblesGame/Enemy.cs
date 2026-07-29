using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace BubblesGame
{
    public class Enemy
    {
        public BubblesWindow Window;

        public Bitmap Image;
        public Point Location;
        public int DirectionX;
        public int DirectionY;
        public bool Destroyed = false;

        public Enemy(BubblesWindow window)
        {
            Window = window;

            Image = Images.bubblealiensmall;
        }

        public int Width
        {
            get { return Image.Width; }
        }

        public int Height
        {
            get { return Image.Height; }
        }
        
        public Rectangle Rect
        {
            get
            {
                return new Rectangle(Location.X, Location.Y, Width, Height);
            }
        }

        public Point Center
        {
            get
            {
                return new Point(Location.X + (Width / 2), Location.Y + (Height / 2));
            }
        }

        public void Draw(Graphics gfx)
        {
            gfx.DrawImage(Image, Rect); 
        }

        public void CheckMove()
        {
            // Roll the dice and see if we should change the direction of the alien 
            if (BubblesWindow.Rand.Next(100) > 98)
            {
                ChangeDirection();
            }

            Move();
        }

        public void Move()
        {
            // Make sure won't cause us to move off the screen
            if (Location.X + DirectionX > 0 &&
                Location.X + DirectionX < Window.Width - Images.bubblealiensmall.Width &&
                Location.Y + DirectionY > 0 &&
                Location.Y + DirectionY < 350 - Images.bubblealiensmall.Height)
            {
                Location = new Point(
                    Location.X + DirectionX,
                    Location.Y + DirectionY);
            }
            else
            {
                ChangeDirection();
            } 
        }

        public void ChangeDirection()
        {
            // See if X coordinate should change
            int moveX = randomMove();

            // See if Y coordinate should change
            int moveY = randomMove();

            // Change direction
            DirectionX = moveX;
            DirectionY = moveY;
        }


        // See if should move or stay the same
        private int randomMove()
        {
            var r = BubblesWindow.Rand.Next(100);

            if (r < 33)
            {
                return BubblesWindow.ENEMY_MOVESPEED * -1;
            }
            else if (r > 66)
            {
                return BubblesWindow.ENEMY_MOVESPEED;
            }
            else return 0;
        }

        public void BlowUp()
        {
            // Start a new explosion
            var explosion = new Explosion(Window, Center);
            Window.Explosions.Add(explosion);

            Destroyed = true;
        }

        public void Fire()
        {
            // Start a new blast
            var blast = new AlienBlast(Window, this);
            Window.AlienBlasts.Add(blast);
        }

        public void CheckFire()
        {
            if (BubblesWindow.Rand.Next(100) > 98)
            {
                Fire();
            }
        }

    }
}
