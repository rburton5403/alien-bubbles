using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace AlienBubbles
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        #region Properties

        // Graphic device
        public GraphicsDeviceManager graphics;
        public SpriteBatch spriteBatch;
        public Rectangle viewportRect;

        // Game menu
        public GameMenu Menu = null;

        // World
        public GameWorld World = null;

        // Textures
        public Texture2D txRedShip;
        public Texture2D txBlueShip;
        public Texture2D txGreenShip;
        public Texture2D txAlien;
        public Texture2D txAlienBlast;
        public Texture2D txBackground;
        public Texture2D txShipRocket;
        public Texture2D txExplosion;
        public Texture2D txShields;
        public Texture2D txShieldBg;
        public Texture2D txSmoke;
        public Texture2D txMachineRocketPowerup;
        public Texture2D txIntroScreen;
        public Texture2D txPlayer1;
        public Texture2D txPlayer2;
        public Texture2D txPlayer3;
        public Texture2D txQuit;
        public Texture2D txPlayer1Selected;
        public Texture2D txPlayer2Selected;
        public Texture2D txPlayer3Selected;
        public Texture2D txQuitSelected;
        
        // Sound effects
        public SoundEffect seExplosion1;
        public SoundEffect seExplosion2;
        public SoundEffect seExplosion3;
        public SoundEffect seExplosion4;
        public SoundEffect seExplosion5;

        // Fonts
        public SpriteFont sfScore;
        public SpriteFont sfLevel;

        // Misc
        public static Random Rand = new Random();

        #endregion

        #region Initialization

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 1024; 
            graphics.PreferredBackBufferHeight = 768;

            graphics.ToggleFullScreen();

            Content.RootDirectory = "Content";
        }
        
        public int Width
        {
            get { return graphics.PreferredBackBufferWidth; }
        }
        public int Height
        {
            get { return graphics.PreferredBackBufferHeight; }
        }        

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            base.Initialize();

            viewportRect = new Rectangle(0, 0,
                graphics.GraphicsDevice.Viewport.Width,
                graphics.GraphicsDevice.Viewport.Height);

            ShowMenu();
            //NewGame(2);
        }

        #endregion

        #region Load / Unload Content

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);
          
            txRedShip = Content.Load<Texture2D>("Gfx/bubbleshipsmall");
            txBlueShip = Content.Load<Texture2D>("Gfx/bubbleshipblue");
            txGreenShip = Content.Load<Texture2D>("Gfx/bubbleshipgreen");
            txShipRocket = Content.Load<Texture2D>("Gfx/shiprocketsmall");
            txAlien = Content.Load<Texture2D>("Gfx/bubblealiensmall");
            txAlienBlast = Content.Load<Texture2D>("Gfx/alienblast");
            txBackground = Content.Load<Texture2D>("Gfx/starfield");
            txExplosion = Content.Load<Texture2D>("Gfx/explosion");
            txShields = Content.Load<Texture2D>("Gfx/shields");
            txShieldBg = Content.Load<Texture2D>("Gfx/shields_bg");
            txSmoke = Content.Load<Texture2D>("Gfx/smoke");
            txMachineRocketPowerup = Content.Load<Texture2D>("Gfx/machine_gun_powerup");
            txIntroScreen = Content.Load<Texture2D>("Gfx/introscreen");
            txPlayer1 = Content.Load<Texture2D>("Gfx/1player");
            txPlayer2 = Content.Load<Texture2D>("Gfx/2player");
            txPlayer3 = Content.Load<Texture2D>("Gfx/3player");
            txQuit = Content.Load<Texture2D>("Gfx/quit");
            txPlayer1Selected = Content.Load<Texture2D>("Gfx/1player_sel");
            txPlayer2Selected = Content.Load<Texture2D>("Gfx/2player_sel");
            txPlayer3Selected = Content.Load<Texture2D>("Gfx/3player_sel");
            txQuitSelected = Content.Load<Texture2D>("Gfx/quit_sel");

            seExplosion1 = Content.Load<SoundEffect>("Sounds/explosion-01");
            seExplosion2 = Content.Load<SoundEffect>("Sounds/explosion-02");
            seExplosion3 = Content.Load<SoundEffect>("Sounds/explosion-03");
            seExplosion4 = Content.Load<SoundEffect>("Sounds/explosion-04");
            seExplosion5 = Content.Load<SoundEffect>("Sounds/Arcade Explo A");

            sfScore = Content.Load<SpriteFont>("Fonts/ScoreFont");
            sfLevel = Content.Load<SpriteFont>("Fonts/LevelFont");
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here

        }

        #endregion

        #region Game menu

        public void ShowMenu()
        {
            if (World != null) World = null; // Unload game world 
            Menu = new GameMenu(this);
        }

        #endregion

        #region Start / Stop Game

        public void NewGame(int players)
        {
            // Start new world
            if (Menu != null) Menu = null; // Unload game menu
            World = new GameWorld(this, players);
        }

        public void StopGame()
        {
            ShowMenu();
        }
                
        #endregion
        
        #region Game Tick

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (Menu != null)
            {
                Menu.Update(gameTime);
            }
            if (World != null)
            {
                World.Update(gameTime);
            }
            base.Update(gameTime); 
        }

        #endregion

        #region Drawing

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin(SpriteBlendMode.AlphaBlend);
            if (Menu != null)
            {
                Menu.Draw(spriteBatch);
            }
            if (World != null)
            {
                World.Draw(spriteBatch);
            }
            spriteBatch.End();

            base.Draw(gameTime);
        }
        
        #endregion

    }
}
