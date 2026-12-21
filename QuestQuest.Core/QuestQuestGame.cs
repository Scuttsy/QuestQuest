using ECS.Core;
using ECS.Components;
using ECS.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using QuestQuest.Core.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using ECS;
using System.Diagnostics.Metrics;
using QuestQuest.Input;
using QuestQuest.Core.Player;
using System.ComponentModel;
using QuestQuest.Core.Movement;
using QuestQuest.Core.AI;
using QuestQuest.Core.Control;

namespace QuestQuest.Core
{
    /// <summary>
    /// The main class for the game, responsible for managing game components, settings, 
    /// and platform-specific configurations.
    /// </summary>
    public class QuestQuestGame : Game
    {

        public static readonly int WINDOW_WIDTH = 800;
        public static readonly int WINDOW_HEIGHT = 600;

        // Resources for drawing.
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Coordinator _coordinator = Coordinator.Instance;
        private FrameCounter _frameCounter = new();
        private SpriteFont fpsFont;

        /// <summary>
        /// Indicates if the game is running on a mobile platform.
        /// </summary>
        public readonly static bool IsMobile = OperatingSystem.IsAndroid() || OperatingSystem.IsIOS();

        /// <summary>
        /// Indicates if the game is running on a desktop platform.
        /// </summary>
        public readonly static bool IsDesktop = OperatingSystem.IsMacOS() || OperatingSystem.IsLinux() || OperatingSystem.IsWindows();

        #region Player

        #endregion


        /// <summary>
        /// Initializes a new instance of the game. Configures platform-specific settings, 
        /// initializes services like settings and leaderboard managers, and sets up the 
        /// screen manager for screen transitions.
        /// </summary>
        public QuestQuestGame()
        {
         
            _graphics = new(this)
            {
                PreferredBackBufferWidth = WINDOW_WIDTH,
                PreferredBackBufferHeight = WINDOW_HEIGHT,
                IsFullScreen = false,
            };

        
            // Share GraphicsDeviceManager as a service.
            Services.AddService<GraphicsDeviceManager>(_graphics);

            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Configure screen orientations.
            _graphics.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;

            IsFixedTimeStep = false;
            _graphics.SynchronizeWithVerticalRetrace = false;
            _graphics.ApplyChanges();
        }

        /// <summary>
        /// Initializes the game, including setting up localization and adding the 
        /// initial screens to the ScreenManager.
        /// </summary>
        protected override void Initialize()
        {
            base.Initialize();

            #region ECS

            //register systems

            _coordinator.RegisterSystem<InputDeviceSamplingSystem>(SystemPhase.Input);
            _coordinator.RegisterSystem<InputBeginFrameSystem>(SystemPhase.Input);
            _coordinator.RegisterSystem<LocalPlayerInputSystem>(SystemPhase.Input);
            _coordinator.RegisterSystem<AIInputSystem>(SystemPhase.Input);

            _coordinator.RegisterSystem<CharacterMoveSystem>(SystemPhase.Simulation);
            _coordinator.RegisterSystem<PhysicsSystem>(SystemPhase.Simulation);
            _coordinator.RegisterSystem<SpawnSystem>(SystemPhase.Simulation);

            _coordinator.RegisterSystem<SpriteSystem>();

            //register components
            _coordinator.RegisterComponent<TransformData>(ComponentMask.Transform);
            _coordinator.RegisterComponent<RigidBodyData>(ComponentMask.RigidBody);
            _coordinator.RegisterComponent<SpriteData>(ComponentMask.Sprite);
            _coordinator.RegisterComponent<MovementStats>(ComponentMask.MovementStats);
            _coordinator.RegisterComponent<AIControl>(ComponentMask.AIControl);
            _coordinator.RegisterComponent<InputCommand>(ComponentMask.InputCommand);
            _coordinator.RegisterComponent<LocalPlayerControl>(ComponentMask.LocalPlayerControl);

            #endregion


            // Load supported languages and set the default language.
            List<CultureInfo> cultures = LocalizationManager.GetSupportedCultures();
            var languages = new List<CultureInfo>();
            for (int i = 0; i < cultures.Count; i++)
            {
                languages.Add(cultures[i]);
            }

            
            // TODO You should load this from a settings file or similar,
            // based on what the user or operating system selected.
            var selectedLanguage = LocalizationManager.DEFAULT_CULTURE_CODE;
            LocalizationManager.SetCulture(selectedLanguage);
        }

        Entity _player;
        /// <summary>
        /// Loads game content, such as textures and particle systems.
        /// </summary>
        protected override void LoadContent()
        {
            base.LoadContent();
            _spriteBatch = new (GraphicsDevice);

            fpsFont = Content.Load<SpriteFont>("Fonts/text");
            // Load a test texture for demonstration purposes.
            Texture2D testTexture = Content.Load<Texture2D>("Textures/Character");

            int GameplayMapId = 0;

            LocalPlayers players = new();

            players.Slots = [
                 new LocalPlayerSlot
                {
                    Active = true,
                    DeviceType = InputDevices.Keyboard | InputDevices.Mouse,
                    Profile = DefaultProfiles.KeyboardMouse,
                    EnabledMaps = 1u << GameplayMapId,
                }

            ];

            _coordinator.SetResource(players);
            _coordinator.SetResource(new InputDeviceState());

            Vector2 spawnPoint = new Vector2(WINDOW_WIDTH / 2, WINDOW_HEIGHT / 2);
            Texture2D texture = testTexture;
            MovementStats stats = new()
            {
                MaxSpeed = 350f,
                Acceleration = 6.1e3f,
                Deceleration = 5e3f,
                DashSpeed = 2000f
            };

            _player = CharacterFactory.CreateLocalPlayer(0, spawnPoint, texture, stats);

        }

        /// <summary>
        /// Updates the game's logic, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for game updates.
        /// </param>
        protected override void Update(GameTime gameTime)
        {
            #region Hardcoded exit logic
            // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            #endregion

            _coordinator.Update(deltaTime); //Updates all of ECS

            base.Update(gameTime);
        }

        /// <summary>
        /// Draws the game's graphics, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for rendering.
        /// </param>
        protected override void Draw(GameTime gameTime)
        {
            // Clears the screen with the MonoGame orange color before drawing.
            GraphicsDevice.Clear(Color.MonoGameOrange);

            // TODO: Add your drawing code here

            _spriteBatch.Begin(SpriteSortMode.FrontToBack,
                BlendState.NonPremultiplied,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone);

            _coordinator.Render(_spriteBatch);

            float frameTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _frameCounter.Update(frameTime);
            _spriteBatch.DrawString(fpsFont, _frameCounter.CurrentFramesPerSecond.ToString("00.00"), Vector2.One, Color.Black, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.5f);

            Console.Write(_frameCounter.CurrentFramesPerSecond.ToString("00.00"));

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}