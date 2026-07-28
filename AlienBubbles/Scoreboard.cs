using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace AlienBubbles
{
    public class Scoreboard : Sprite
    {
        public Ship MyShip;

        public override int Width
        {
            get { return 200; }
        }

        public override int Height
        {
            get { return 120; }
        }

        public Scoreboard(Game1 theGame, Ship ship) : base(theGame)
        {            
            TheGame = theGame;
            MyShip = ship;

            Vector2 left = new Vector2(0, 0); 
            Vector2 middle = new Vector2((TheGame.Width / 2) - (Width / 2), 0);
            Vector2 right = new Vector2(TheGame.Width - Width, 0); 

            switch (MyShip.Players)
            {
                case 1:
                    Location = left;
                    break;
                case 2:
                    if (MyShip.PlayerNumber == 1) Location = right;
                    else Location = left;
                    break;
                case 3:
                    if (MyShip.PlayerNumber == 1) Location = right;
                    else if (MyShip.PlayerNumber == 2) Location = middle;
                    else Location = left;
                    break;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Draw current level
            string level = "LEVEL " + TheGame.World.CurrentLevel.LevelNumber.ToString();
            var levelLocation = new Vector2(Location.X, Location.Y);
            spriteBatch.DrawString(TheGame.sfLevel, level, levelLocation, Color.Yellow);
            
            // Draw score
            string score = MyShip.Score.ToString("n0");
            var scoreLocation = new Vector2(
                Location.X, Location.Y + TheGame.sfLevel.MeasureString(level).Y
            );
            spriteBatch.DrawString(TheGame.sfScore,
                score, scoreLocation, Color.White);

            // Draw extra lives
            var livesLocationY = scoreLocation.Y + TheGame.sfScore.MeasureString(score).Y;
            for (int i = 0; i < MyShip.ExtraLives; i++)
            {
                spriteBatch.Draw(MyShip.Tex,
                    new Rectangle(X + (i * 23), Y + Convert.ToInt32(livesLocationY), 20, 20),
                    Color.White);
            }

            // Draw shields
            var shieldsLocationY = livesLocationY + 20;
            // Draw background 
            spriteBatch.Draw(TheGame.txShieldBg,
                new Vector2(Location.X, shieldsLocationY), Color.White);
            // Draw the portion of our shields texture 
            spriteBatch.Draw(TheGame.txShields,
                new Vector2(Location.X + 4, shieldsLocationY + 4),
                new Rectangle(0, 0, Convert.ToInt32(TheGame.txShields.Width * MyShip.Shields), TheGame.txShields.Height),
                Color.White);
          

        }


    }
}
