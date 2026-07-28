using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AlienBubbles
{
    public class GameWorld
    {
        public Game1 TheGame;
        public Background BackgroundSprite;
        public GameLevel CurrentLevel;
        public int Players;

        // Game objects
        public SpriteList<Ship> Ships;
        public SpriteList<ShipRocket> ShipRockets;

        public GameWorld(Game1 theGame, int players)
        {
            TheGame = theGame;
            Players = players;

            BackgroundSprite = new Background(TheGame);
            ShipRockets = new SpriteList<ShipRocket>(TheGame);

            // Initialize our ships
            Ships = new SpriteList<Ship>(TheGame);
            for (int i = 0; i < players; i++)
            {
                var player = new Ship(TheGame, Ships.Count + 1, Players);
                player.ResetPosition(players);
                Ships.Add(player);
            }

            // Initialize level
            StartLevel(1);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            BackgroundSprite.Draw(spriteBatch);

            // Drawing players
            Ships.Draw(spriteBatch);

            // Draw ship rockets
            ShipRockets.Draw(spriteBatch);

            // Draw level
            CurrentLevel.Draw(spriteBatch);
        }

        public void Update(GameTime gameTime)
        {
            // Allows the game to exit
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                TheGame.ShowMenu();
                return;
            }

            //if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
            //    TheGame.Exit();

            // Update background
            BackgroundSprite.Update(gameTime);
            
            // Update level
            CurrentLevel.Update(gameTime);

            // Check if advance to next level
            CheckAdvanceLevel();

            // Update ships
            Ships.Update(gameTime);

            // Update ship rockets
            ShipRockets.Update(gameTime);
        }

        public void StartLevel(int level)
        {
            CurrentLevel = new GameLevel(this, level);
        }

        public void CheckAdvanceLevel()
        {
            if (CurrentLevel.CountObjects() == 0)
            {
                StartLevel(CurrentLevel.LevelNumber + 1);
            }
        }

    }
}
