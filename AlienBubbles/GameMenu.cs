using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace AlienBubbles
{
    public class GameMenu
    {
        public Game1 TheGame;
        public int SelectedOption = 1;
        public bool FlashedOn = false;
        public long NextFlashTicks = 0;
        public long MoveTimeOut = 0;

        private Vector2 player1Vector;
        private Vector2 player2Vector;
        private Vector2 player3Vector;
        private Vector2 quitVector;

        public GameMenu(Game1 theGame)
        {
            TheGame = theGame;
            player1Vector = new Vector2(0, 370);
            player2Vector = new Vector2(0, 370 + TheGame.txPlayer1.Height);
            player3Vector = new Vector2(0, 370 + TheGame.txPlayer1.Height * 2);
            quitVector = new Vector2(0, 370 + TheGame.txPlayer1.Height * 3);

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(TheGame.txIntroScreen, new Rectangle(0, 0, TheGame.Width, TheGame.Height), Color.White);

            // Draw the menu options
            if (FlashedOn && SelectedOption == 1)
            {
                spriteBatch.Draw(TheGame.txPlayer1Selected, player1Vector, Color.White);
            }
            else
            {
                spriteBatch.Draw(TheGame.txPlayer1, player1Vector, Color.White);
            }

            if (FlashedOn && SelectedOption == 2)
            {
                spriteBatch.Draw(TheGame.txPlayer2Selected, player2Vector, Color.White);
            }
            else
            {
                spriteBatch.Draw(TheGame.txPlayer2, player2Vector, Color.White);
            }

            if (FlashedOn && SelectedOption == 3)
            {
                spriteBatch.Draw(TheGame.txPlayer3Selected, player3Vector, Color.White);
            }
            else
            {
                spriteBatch.Draw(TheGame.txPlayer3, player3Vector, Color.White);
            }

            if (FlashedOn && SelectedOption == 4)
            {
                spriteBatch.Draw(TheGame.txQuitSelected, quitVector, Color.White);
            }
            else
            {
                spriteBatch.Draw(TheGame.txQuit, quitVector, Color.White);
            }

            // Draw the mouse pointer
            spriteBatch.Draw(TheGame.txRedShip,
                new Vector2(Mouse.GetState().X - (TheGame.txRedShip.Width / 2), Mouse.GetState().Y), Color.White);

        }

        public void Update(GameTime gameTime)
        {
            // See if time to flash
            if (NextFlashTicks == 0 || DateTime.Now.Ticks > NextFlashTicks)
            {
                FlashedOn = !FlashedOn;
                NextFlashTicks = DateTime.Now.Ticks + TimeSpan.TicksPerSecond / 10;
            }

            if (MoveTimeOut == 0 || DateTime.Now.Ticks > MoveTimeOut)
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Up))
                {
                    SelectedOption--;
                    if (SelectedOption < 1) SelectedOption = 1;
                    MoveTimeOut = DateTime.Now.Ticks + TimeSpan.TicksPerSecond / 3;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.Down))
                {
                    SelectedOption++;
                    if (SelectedOption > 4) SelectedOption = 4;
                    MoveTimeOut = DateTime.Now.Ticks + TimeSpan.TicksPerSecond / 3;
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Enter))
            {
                pressedEnter();
            }

            // Check if mouse pointer is over a menu option
            var cursor = new Point(Mouse.GetState().X, Mouse.GetState().Y);
            if ((new Rectangle(Convert.ToInt32(player1Vector.X), Convert.ToInt32(player1Vector.Y), TheGame.txPlayer1.Width, TheGame.txPlayer1.Height)).Contains(cursor))
            {
                SelectedOption = 1;
            }
            if ((new Rectangle(Convert.ToInt32(player2Vector.X), Convert.ToInt32(player2Vector.Y), TheGame.txPlayer2.Width, TheGame.txPlayer2.Height)).Contains(cursor))
            {
                SelectedOption = 2;
            }
            if ((new Rectangle(Convert.ToInt32(player3Vector.X), Convert.ToInt32(player3Vector.Y), TheGame.txPlayer3.Width, TheGame.txPlayer3.Height)).Contains(cursor))
            {
                SelectedOption = 3;
            }
            if ((new Rectangle(Convert.ToInt32(quitVector.X), Convert.ToInt32(quitVector.Y), TheGame.txQuit.Width, TheGame.txQuit.Height)).Contains(cursor))
            {
                SelectedOption = 4;
            }

            // Mouse click
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                pressedEnter();
            }
        }

        private void pressedEnter()
        {
            switch (SelectedOption)
            {
                case 1:
                    TheGame.NewGame(1);
                    break;
                case 2:
                    TheGame.NewGame(2);
                    break;
                case 3:
                    TheGame.NewGame(3);
                    break;
                case 4:
                    TheGame.Exit();
                    break;
            }
        }




    }
}
