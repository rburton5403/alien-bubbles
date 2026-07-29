using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace BubblesGame
{
    public class Ship
    {
        public BubblesWindow Window;
        public Point Location;
        public Bitmap Image;
        public long LastFireTicks = 0; //Last time a rocket was fired (in ticks)
        public int Lives = 15;
        public long WaitToPlayTicks = 0;

        public Ship(BubblesWindow window)
        {
            Window = window;
            Image = Images.bubbleshipsmall;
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
            if (WaitToPlayTicks == 0)
            {
                gfx.DrawImage(Image, Rect);
            }
        }

        public void MoveShipLeft()
        {
            if (WaitToPlayTicks > 0) return;

            // Make sure not moving off screen
            if (Location.X >= BubblesWindow.SHIP_MOVESPEED)
            {
                Location = new Point(Location.X - BubblesWindow.SHIP_MOVESPEED, Location.Y);
            }
        }

        public void MoveShipRight()
        {
            if (WaitToPlayTicks > 0) return;

            // Make sure not moving off screen
            if (Location.X <= Window.ClientRectangle.Width - Width - BubblesWindow.SHIP_MOVESPEED)
            {
                Location = new Point(Location.X + BubblesWindow.SHIP_MOVESPEED, Location.Y);
            }
        }

        public bool CanFireRocket()
        {
            if (WaitToPlayTicks > 0) return false;
            if (LastFireTicks == 0) return true;

            return (DateTime.Now.Ticks > LastFireTicks + BubblesWindow.ROCKET_RECOVERY_TICKS);
        }

        public void FireRocket()
        {
            // Create a new rocket
            var rocket = new ShipRocket(Window, this); 
            Window.ShipRockets.Add(rocket);

            // Remember the current time (in ticks)
            LastFireTicks = DateTime.Now.Ticks;
        }

        public void BlowUp()
        {
            // Start a new explosion
            var explosion = new Explosion(Window, Center);
            Window.Explosions.Add(explosion);

            // Decrease # of available lives
            Lives--;

            // Reset ship back to starting position
            ResetPosition();

            // Wait to spawn
            WaitToPlay();

        }

        public void WaitToPlay()
        {
            WaitToPlayTicks = DateTime.Now.Ticks + BubblesWindow.WAIT_SPAWN_TICKS;
        }

        public void CheckRespawn()
        {
            if (DateTime.Now.Ticks > WaitToPlayTicks)
            {
                WaitToPlayTicks = 0;
            }
        }

        public void ResetPosition()
        {
            Location = new Point(366, 474);
        }


    }
}
