using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace BubblesGame
{
    public class ShipRocket
    {
        public BubblesWindow Window;
        public Point Location;
        public Bitmap Image;
        public Ship FiredBy;
        public bool Destroyed = false;

        public ShipRocket(BubblesWindow window, Ship firedBy)
        {
            Window = window;
            Image = Images.shiprocketsmall;
            FiredBy = firedBy;

            // Middle of ship
            int middleX = (FiredBy.Width / 2) + FiredBy.Location.X;

            Location = new Point(
                middleX - (Width / 2),
                FiredBy.Location.Y - Height - 10);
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
            if (Location.Y + Height > 0)
            {
                Location = new Point(Location.X,
                    Location.Y - BubblesWindow.ROCKET_MOVESPEED);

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
            foreach (var enemy in Window.Enemies)
            {
                if (Rect.IntersectsWith(enemy.Rect))
                {
                    // Flag the rocket as destroyed
                    Destroyed = true;            

                    // Blow up the enemy
                    enemy.BlowUp();
                }
            }
        }



        
    }
}
