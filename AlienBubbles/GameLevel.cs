using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AlienBubbles
{
    public class GameLevel
    {
        public GameWorld World;
        public int LevelNumber;

        // The objects within our level
        public SpriteList<Enemy> Enemies;
        public SpriteList<Explosion> Explosions;
        public SpriteList<AlienBlast> AlienBlasts;
        public SpriteList<Powerup> Powerups;

        public GameLevel(GameWorld world, int levelNumber)
        {
            World = world;
            LevelNumber = levelNumber;

            // Initialize object lists 
            Explosions = new SpriteList<Explosion>(World.TheGame);
            AlienBlasts = new SpriteList<AlienBlast>(World.TheGame);
            Powerups = new SpriteList<Powerup>(World.TheGame);

            // Load all our enemies 
            LoadAllEnemies();
        }

        public void Update(GameTime gameTime)
        {
            Enemies.Update(gameTime);
            AlienBlasts.Update(gameTime);
            Explosions.Update(gameTime);
            Powerups.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw powerups
            Powerups.Draw(spriteBatch);

            // Drawing our aliens and alien blasts
            Enemies.Draw(spriteBatch);

            // Draw alien blasts
            AlienBlasts.Draw(spriteBatch);

            // Drawing explosions
            Explosions.Draw(spriteBatch);
        }

        public void LoadAllEnemies()
        {
            // Create a new list of enemies
            Enemies = new SpriteList<Enemy>(World.TheGame);

            // Add each enemy to the list one at a time
            for (int i = 0; i < LevelNumber + 4; i++)
            {
                AddEnemy();
            }
        }

        public void AddEnemy()
        {
            var boss = Game1.Rand.Next(100) > 95;

            var enemy = new Enemy(World.TheGame, boss);
            Enemies.Add(enemy);
        }
               
        // Count the number of objects left on the level
        public int CountObjects()
        {
            return 
                Enemies.Count() +                
                Explosions.Count() +
                AlienBlasts.Count() +
                Powerups.Count();
        }


    }
}
