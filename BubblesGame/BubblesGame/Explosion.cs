using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Media;
using IrrKlang;

namespace BubblesGame
{
    public class Explosion
    {
        public BubblesWindow Window;
        public Point Location;
        public bool Done = false;
        public int CurrentFrame = 0;
        public Bitmap Image;
        public Enemy BlowingUp;
        public int Width;
        public int Height;

        public Explosion(BubblesWindow window, Point centerLocation)
        {
            Window = window;
            Image = Images.explosion;
            Width = Image.Width / 4;
            Height = Image.Height / 4;
            Location = new Point(
                centerLocation.X - (Width / 2),
                centerLocation.Y - (Height / 2));

            PlayExplosion();
        }

        public void Draw(Graphics gfx)
        {
            int x = CurrentFrame % 4; 
            int y = CurrentFrame / 4;

            gfx.DrawImage(Image,
                new Rectangle(Location.X, Location.Y, Width, Height),
                new Rectangle(x * 64, y * 64, 64, 64),
                GraphicsUnit.Pixel);                
        }

        public void NextFrame()
        {
            CurrentFrame++;
            if (CurrentFrame > 15)
            {
                Done = true;
            }
        }

        public void PlayExplosion()
        {
            int explosion = 0;
            while (explosion < 1 || explosion > 5)
            {
                explosion = BubblesWindow.Rand.Next(5);
            }
                        
            switch (explosion)
            {
                case 1:
                    Window.SoundEngine.Play2D("exp1");
                    break;
                case 2:
                    Window.SoundEngine.Play2D("exp2");
                    break;
                case 3:
                    Window.SoundEngine.Play2D("exp3");
                    break;
                case 4:
                    Window.SoundEngine.Play2D("exp4");
                    break;
                case 5:
                    Window.SoundEngine.Play2D("exp5");
                    break;
            }
        }


    }
}
