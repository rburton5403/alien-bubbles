using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace BubblesGame
{
    public class AlienBlast
    {
        public BubblesWindow Window;
        public Enemy FromEnemy;
        public bool Done = false;
        public Point Location;
        public Bitmap Image;

        public AlienBlast(BubblesWindow window, Enemy fromEnemy)
        {
            Window = window;
            FromEnemy = fromEnemy;
            Image = Images.alienblast;

            // Middle of alien
            int middleX = (FromEnemy.Width / 2) + FromEnemy.Location.X;

            Location = new Point(
                middleX - (Width / 2),
                FromEnemy.Location.Y + Height + 3);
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

        public void Draw(Graphics gfx)
        {
            gfx.DrawImage(Image, Rect);
        }

        public void Fly()
        {
            if (Location.Y < Window.ClientRectangle.Height)
            {
                Location = new Point(Location.X,
                    Location.Y + BubblesWindow.BLAST_MOVESPEED);

                // Check for collision
                CheckCollision();
            }
            else
            {
                Done = true;
            }

        }

        public void CheckCollision()
        {
            foreach (var ship in Window.Ships)
            {
                if (Rect.IntersectsWith(ship.Rect) && ship.WaitToPlayTicks == 0)
                {
                    // Flag the alien blast as done 
                    Done = true;

                    // Blow up the ship
                    ship.BlowUp();
                }
            }
        }


    }
}
