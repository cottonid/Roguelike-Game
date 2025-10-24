using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MyGame
{
    public enum GameState
    {
        Menu,
        Settings,
        Start,
        Quit,
        GameOver,
        Win
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Vector2 cursorPosition;
        public List<object> allItemsAndGuns = new List<object>();
        public GameState currentGameState = GameState.Menu;
        private Player player;
        public Weapon sword;
        public Gun revolver;
        public Gun m92Pistol;
        public Gun lugerPistol;
        public Gun ak47Rifle;
        public Gun m15Rifle;
        public Gun mp5Smg;
        public Gun m24Sniper;
        public Gun shotgun;
        public Items apple;
        private List<Vector2> enemySpawnLocations = new List<Vector2>();
        public Texture2D appleTexture;
        private Texture2D startButtonTexture;
        private Texture2D controlsButtonTexture;
        private Texture2D quitButtonTexture;
        private Texture2D controlsScreenButtonsTexture;
        private Texture2D backgroundTexture;
        private Texture2D playerIdleTexture;
        private Texture2D playerRunTexture;
        private Texture2D customCursorTexture;
        public Texture2D swordTexture;
        public Texture2D revolverTexture;
        public Texture2D m92PistolTexture;
        public Texture2D lugerPistolTexture;
        public Texture2D ak47RifleTexture;
        public Texture2D m15RifleTexture;
        public Texture2D mp5SmgTexture;
        public Texture2D m24SniperTexture;
        public Texture2D shotgunTexture;
        private Texture2D bulletTexture;
        private Texture2D slashEffectTexture;
        private Texture2D mapTexture1;
        private Texture2D mapTexture2;
        private Texture2D mapTexture3;
        private Texture2D mapTexture;
        private Texture2D heartTexture;
        private Texture2D slimeIdleTexture;
        private Texture2D slimeRunTexture;
        private Texture2D goblinIdleTexture;
        private Texture2D goblinRunTexture;
        private Texture2D flyingCreatureRunTexture;
        private Texture2D bossIdleTexture;
        private Texture2D bossRunTexture;
        private Texture2D bossAttackTexture;
        public Texture2D greenOrbTexture;
        private Texture2D chestTexture;
        public Texture2D chestOpenTexture;
        public Animation chestAnimation;
        private Animation playerIdleAnimation;
        private Animation playerRunAnimation;
        private Animation slashEffectAnimation;
        private SpriteFont menuFont;
        private MenuState menuState;
        private SettingsState settingsState;
        private StartState startState;
        private GameOverState gameOverState;
        private WinState winState;
        private MouseState previousMouseState;
        private Dictionary<Vector2, int> foreground;
        private Dictionary<Vector2, int> background;
        private Dictionary<Vector2, int> middleground;
        private Dictionary<Vector2, int> collisions;
        private List<Vector2> slimeSpawnLocations = new List<Vector2>();
        private List<Vector2> goblinSpawnLocations = new List<Vector2>();
        private List<Vector2> flyingCreatureSpawnLocations = new List<Vector2>();
        public List<Vector2> chestLocations = new List<Vector2>();
        private Vector2 mapSize;
        private Vector2 screenSize;
        private Vector2 playerSpawnLocation = new Vector2(300, 300);
        private List<Enemy> enemies = new List<Enemy>(); // Initialize list to avoid null references
        private Enemy flyingCreature_enemy;
        private Enemy goblin_enemy;
        private Enemy slime_enemy;
        private Enemy boss_enemy;
        private int mapWidth;
        private int mapHeight;
        public int level = 1;
        private int tilesPerRow;
        public bool resetPlayer;
        private FollowCamera camera;
        private Animation heartAnimation;
        private Queue<Enemy> enemySpawnQueue = new Queue<Enemy>();
        private const int HeartSize = 500;

        public Game1() // Initialising game windows, map size and camera
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
            _graphics.IsFullScreen = true;
            
            int tileSize = 32;
            mapWidth = 45;
            mapHeight = 30;

            ChangeLevel(level);

            mapSize = new Vector2(mapWidth * tileSize, mapHeight * tileSize);
            screenSize = new Vector2(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);

            camera = new FollowCamera(Vector2.Zero, mapSize, screenSize);
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        public void ChangeGameState(GameState newState) // Manages changing conditions when changing game states 
        {
            currentGameState = newState;

            if (currentGameState == GameState.Menu)
            {
                player.Reset(new Vector2(300, 300), collisions);
                ChangeLevel(1);
                
                menuState = new MenuState(startButtonTexture, controlsButtonTexture, quitButtonTexture, menuFont);
                camera.ResetPosition(Vector2.Zero);
            } 

            if (currentGameState == GameState.Start)
            {
                enemies = LoadEnemies(1);
                enemies.AddRange(LoadEnemies(2));
                enemies.AddRange(LoadEnemies(3));

                startState.isChestOpened = false;  
            }

            if (currentGameState == GameState.GameOver)
            {
                resetPlayer = true;
            }

        }

        private List<string> GetMapSets(string directory) // Gets the map sets from the directory passed as a parameter e.g "Content/Dungeons"
        {
            var files = Directory.GetFiles(directory, "*.csv");
            var mapSets = new List<string>();
            foreach (var file in files)
            {
                var mapSet = Path.GetFileNameWithoutExtension(file).Split('_')[0];
                if (!mapSets.Contains(mapSet))
                {
                    mapSets.Add(mapSet);
                }
            }
            return mapSets;
        }

        public void ChangeLevel(int Level) // Level loading
        {
            switch (Level)
            {
                case 1:

                    if (resetPlayer == true)
                    {
                        enemies.Clear();

                        goblinSpawnLocations.Clear();
                        slimeSpawnLocations.Clear();
                        flyingCreatureSpawnLocations.Clear(); 
                    }

                    level = 1;
                    tilesPerRow = 12;
                    background = LoadMap("Content/Overworld/level1_background.csv", "background");
                    foreground = LoadMap("Content/Overworld/level1_foreground.csv", "foreground");
                    middleground = LoadMap("Content/Overworld/level1_middleground.csv", "middleground");
                    collisions = LoadMap("Content/Overworld/level1_collisions.csv", "collisions");
                    mapTexture = mapTexture1;

                    if (resetPlayer == true)
                    {
                        player = new Player(playerIdleAnimation, playerRunAnimation, playerSpawnLocation, sword, collisions, slashEffectAnimation, menuFont, this);
                        player.Reset(playerSpawnLocation, collisions);
                        player.SetCurrentWeapon(m92Pistol);
                        revolver.ResetAmmo();
                        
                        enemies = LoadEnemies(1);
                        enemies = LoadEnemies(2);
                        enemies.AddRange(LoadEnemies(3));
                        resetPlayer = false;
                    
                    }
                    
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 1);
                    break;
                
                case 2:
                    player.SavePlayerData(1);
                    
                    enemies.Clear();
                    chestLocations.Clear();
                    goblinSpawnLocations.Clear();
                    slimeSpawnLocations.Clear();
                    flyingCreatureSpawnLocations.Clear();   

                    startState.hasPickedUpItemOrGun = false;           
                    
                    level = 2;
                    tilesPerRow = 9;

                    var dungeonMapSets = GetMapSets("Content/Dungeons");
                    var randomDungeonMapSet = dungeonMapSets[new Random().Next(dungeonMapSets.Count)];

                    background = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_background.csv", "background");
                    foreground = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_foreground.csv", "foreground");
                    middleground = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_middleground.csv", "middleground");
                    collisions = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_collisions.csv", "collisions");
                    mapTexture = mapTexture2;

                    enemies = LoadEnemies(1);
                    enemies.AddRange(LoadEnemies(3)); 
                    
                    player.Reset(playerSpawnLocation, collisions);
                    camera.ResetPosition(Vector2.Zero);

                    player.LoadPlayerData(1);
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 2);
                    break;
                
                case 3:
                    player.SavePlayerData(1);

                    enemies.Clear();
                    chestLocations.Clear();
                    goblinSpawnLocations.Clear();
                    slimeSpawnLocations.Clear();
                    flyingCreatureSpawnLocations.Clear();

                    startState.hasPickedUpItemOrGun = false;  

                    level = 3;
                    tilesPerRow = 9;

                    dungeonMapSets = GetMapSets("Content/Dungeons");
                    randomDungeonMapSet = dungeonMapSets[new Random().Next(dungeonMapSets.Count)];

                    background = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_background.csv", "background");
                    foreground = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_foreground.csv", "foreground");
                    middleground = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_middleground.csv", "middleground");
                    collisions = LoadMap($"Content/Dungeons/{randomDungeonMapSet}_collisions.csv", "collisions");

                    enemies = LoadEnemies(1);  
                    enemies.AddRange(LoadEnemies(2));   
                    enemies.AddRange(LoadEnemies(3)); 

                    mapTexture = mapTexture2;

                    player.Reset(playerSpawnLocation, collisions);
                    camera.ResetPosition(Vector2.Zero);

                    player.LoadPlayerData(1);
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 3);
                    break;
                
                case 4:
                    player.SavePlayerData(1);

                    enemies.Clear();
                    chestLocations.Clear();
                    goblinSpawnLocations.Clear();
                    slimeSpawnLocations.Clear();
                    flyingCreatureSpawnLocations.Clear();

                    startState.hasPickedUpItemOrGun = false;  

                    level = 4;
                    tilesPerRow = 18;

                    dungeonMapSets = GetMapSets("Content/Dungeons2");
                    randomDungeonMapSet = dungeonMapSets[new Random().Next(dungeonMapSets.Count)];

                    background = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_background.csv", "background");
                    foreground = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_foreground.csv", "foreground");
                    middleground = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_middleground.csv", "middleground");
                    collisions = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_collisions.csv", "collisions");
                    mapTexture = mapTexture3;

                    enemies = LoadEnemies(1);  
                    enemies.AddRange(LoadEnemies(2));   
                    enemies.AddRange(LoadEnemies(3)); 

                    player.Reset(playerSpawnLocation, collisions);
                    camera.ResetPosition(Vector2.Zero);

                    player.LoadPlayerData(1);
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 4);
                    break;

                case 5:
                    player.SavePlayerData(1);

                    enemies.Clear();
                    chestLocations.Clear();
                    goblinSpawnLocations.Clear();
                    slimeSpawnLocations.Clear();
                    flyingCreatureSpawnLocations.Clear();

                    startState.hasPickedUpItemOrGun = false;  

                    level = 5;
                    tilesPerRow = 18;

                    dungeonMapSets = GetMapSets("Content/Dungeons2");
                    randomDungeonMapSet = dungeonMapSets[new Random().Next(dungeonMapSets.Count)];

                    background = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_background.csv", "background");
                    foreground = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_foreground.csv", "foreground");
                    middleground = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_middleground.csv", "middleground");
                    collisions = LoadMap($"Content/Dungeons2/{randomDungeonMapSet}_collisions.csv", "collisions");
                    mapTexture = mapTexture3;

                    enemies = LoadEnemies(1);  
                    enemies.AddRange(LoadEnemies(2));   
                    enemies.AddRange(LoadEnemies(3)); 

                    player.Reset(playerSpawnLocation, collisions);
                    camera.ResetPosition(Vector2.Zero);

                    player.LoadPlayerData(1);
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 5);
                    break;
                
                case 6:
                    player.SavePlayerData(1);

                    enemies.Clear();
                    chestLocations.Clear();
                    goblinSpawnLocations.Clear();
                    slimeSpawnLocations.Clear();
                    flyingCreatureSpawnLocations.Clear();

                    startState.hasPickedUpItemOrGun = false;  
                    level = 6;
                    tilesPerRow = 18;

                    dungeonMapSets = GetMapSets("Content/Dungeons3");
                    randomDungeonMapSet = dungeonMapSets[new Random().Next(dungeonMapSets.Count)];

                    background = LoadMap($"Content/Dungeons3/{randomDungeonMapSet}_background.csv", "background");
                    foreground = LoadMap($"Content/Dungeons3/{randomDungeonMapSet}_foreground.csv", "foreground");
                    middleground = LoadMap($"Content/Dungeons3/{randomDungeonMapSet}_middleground.csv", "middleground");
                    collisions = LoadMap($"Content/Dungeons3/{randomDungeonMapSet}_collisions.csv", "collisions");
                    mapTexture = mapTexture3;

                    enemies = LoadEnemies(4);

                    player.Reset(playerSpawnLocation, collisions);
                    camera.ResetPosition(Vector2.Zero);

                    player.LoadPlayerData(1);
                    startState = new StartState(player, this, m92PistolTexture, startButtonTexture, menuFont, enemies, mapTexture, heartAnimation, foreground, background, middleground, collisions, 6);
                    break;


                default:
                    throw new ArgumentException("Invalid level");
            }
        }

        private Dictionary<Vector2, int> LoadMap(string filepath, string layer) // Takes the map as a csv file, using the path to where the csv is located, where the numbers represent different tile textures in a tilesheet. Splits each into their number, position and passes them to the StartState.cs
        {
            Dictionary<Vector2, int> result = new();

            using StreamReader reader = new(filepath);
            int y = 0;
            string line;
            while ((line = reader.ReadLine()) != null) 
            {
                string[] items = line.Split(',');

                for (int x = 0; x < items.Length; x++)
                {
                    if (int.TryParse(items[x], out int value) && value > -1)
                    {
                        result[new Vector2(x, y)] = value;

                        if (layer == "collisions")
                        {
                            switch (value)
                            {
                                case 5:
                                    slimeSpawnLocations.Add(new Vector2((x * 32) + 32, (y * 32) + 32));
                                    break;
                                case 7:
                                    goblinSpawnLocations.Add(new Vector2((x * 32) + 32, (y * 32) + 32));
                                    break;
                                case 8:
                                    flyingCreatureSpawnLocations.Add(new Vector2((x * 32) + 32, (y * 32) + 32));
                                    break;
                                case 119:
                                    chestLocations.Add(new Vector2(x * 32, y * 32));
                                    break;
                                case 131:
                                    playerSpawnLocation = new Vector2(x * 32, y * 32);
                                    break;
                            }
                        }
                    }
                }
                y++;
            }
            return result;
        }

        private List<Enemy> LoadEnemies(int enemyID) // Loads enemies from the database and creates instances of their animation and the enemies themselves before enqueuing them to the enemySpawnQueue
        {
            List<Enemy> enemies = new List<Enemy>();
            string query = "SELECT * FROM enemies WHERE enemy_id = @enemy_id";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@enemy_id", enemyID);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EnemyData data = new EnemyData
                            {
                                Id = reader.GetInt32("enemy_id"),
                                Name = reader.GetString("enemy_name"),
                                HP = reader.GetInt32("enemy_hp"),
                                Damage = reader.GetInt32("enemy_attack"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 1.0f : reader.GetFloat("speed"),
                            };

                            if (data.Id == 3)
                            {
                                foreach (var spawnLocation in flyingCreatureSpawnLocations)
                                {
                                    // Create new Animation objects for each enemy
                                    Animation flyingCreatureRunAnimation = new Animation(flyingCreatureRunTexture, 16, 16, 4, 0.1f);

                                    flyingCreature_enemy = new Enemy(flyingCreatureRunAnimation, flyingCreatureRunAnimation, null, spawnLocation, data);
                                    enemySpawnQueue.Enqueue(flyingCreature_enemy);
                                }
                            }

                            if (data.Id == 4)
                            {
                                Animation bossIdleAnimation = new Animation(bossIdleTexture, 32, 32, 4, 0.3f);
                                Animation bossRunAnimation = new Animation(bossRunTexture, 32, 32, 4, 0.3f);
                                Animation bossAttackAnimation = new Animation(bossAttackTexture, 32, 32, 4, 0.5f);
                                Vector2 spawnLocation = new Vector2(1000, 500);

                                boss_enemy = new Enemy(bossIdleAnimation, bossRunAnimation, bossAttackAnimation, spawnLocation, data, true);
                                enemySpawnQueue.Enqueue(boss_enemy);
                            }

                            if (data.Id == 2)
                            {
                                foreach (var spawnLocation in goblinSpawnLocations)
                                {
                                    Animation goblinIdleAnimation = new Animation(goblinIdleTexture, 16, 16, 6, 0.1f);
                                    Animation goblinRunAnimation = new Animation(goblinRunTexture, 16, 16, 6, 0.1f);

                                    goblin_enemy = new Enemy(goblinIdleAnimation, goblinRunAnimation, null, spawnLocation, data);
                                    enemySpawnQueue.Enqueue(goblin_enemy);
                                }
                            }

                            if (data.Id == 3)
                            {
                                foreach (var spawnLocation in slimeSpawnLocations)
                                {
                                    Animation slimeIdleAnimation = new Animation(slimeIdleTexture, 16, 16, 6, 0.1f);
                                    Animation slimeRunAnimation = new Animation(slimeRunTexture, 16, 16, 6, 0.1f);

                                    slime_enemy =  new Enemy(slimeIdleAnimation, slimeRunAnimation, null, spawnLocation, data);
                                    enemySpawnQueue.Enqueue(slime_enemy);
                                }
                            }
                        }
                        
                    }
                }
            }

            return enemies;
        }

        protected override void LoadContent() // Loads all the content for the game and initialises objects
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            try
            {
                startButtonTexture = Content.Load<Texture2D>("StartButton");
                controlsButtonTexture = Content.Load<Texture2D>("ControlsButton");
                quitButtonTexture = Content.Load<Texture2D>("QuitButton");
                controlsScreenButtonsTexture = Content.Load<Texture2D>("ControlsScreenButtons");
                backgroundTexture = Content.Load<Texture2D>("Background");
                customCursorTexture = Content.Load<Texture2D>("CustomCursor");
                menuFont = Content.Load<SpriteFont>("MenuFont");
                chestTexture = Content.Load<Texture2D>("Chest");
                chestOpenTexture = Content.Load<Texture2D>("ChestOpen");
                appleTexture = Content.Load<Texture2D>("Apple");

                swordTexture = Content.Load<Texture2D>("Sword");
                revolverTexture = Content.Load<Texture2D>("Revolver");
                m92PistolTexture = Content.Load<Texture2D>("M92Pistol");
                lugerPistolTexture = Content.Load<Texture2D>("LugerPistol");
                ak47RifleTexture = Content.Load<Texture2D>("AK47Rifle");
                m15RifleTexture = Content.Load<Texture2D>("M15Rifle");
                mp5SmgTexture = Content.Load<Texture2D>("MP5SMG");
                m24SniperTexture = Content.Load<Texture2D>("M24Sniper");
                shotgunTexture = Content.Load<Texture2D>("Shotgun");
                bulletTexture = Content.Load<Texture2D>("Bullet");

                slashEffectTexture = Content.Load<Texture2D>("SlashEffect");
                heartTexture = Content.Load<Texture2D>("Heart");

                playerIdleTexture = Content.Load<Texture2D>("PlayerIdle");
                playerRunTexture = Content.Load<Texture2D>("PlayerRun");
                
                slimeIdleTexture = Content.Load<Texture2D>("SlimeIdle");
                slimeRunTexture = Content.Load<Texture2D>("SlimeRun");

                goblinIdleTexture = Content.Load<Texture2D>("GoblinIdle");
                goblinRunTexture = Content.Load<Texture2D>("GoblinRun");

                bossIdleTexture = Content.Load<Texture2D>("BossIdle");
                bossRunTexture = Content.Load<Texture2D>("BossRun");
                bossAttackTexture = Content.Load<Texture2D>("BossAttack");
                greenOrbTexture = Content.Load<Texture2D>("GreenOrb");

                flyingCreatureRunTexture = Content.Load<Texture2D>("FlyingCreature");

                chestAnimation = new Animation(chestTexture, 16, 16, 8, 0.18f);

                playerIdleAnimation = new Animation(playerIdleTexture, 16, 16, 6, 0.4f);
                playerRunAnimation = new Animation(playerRunTexture, 16, 16, 6, 0.4f);

                slashEffectAnimation = new Animation(slashEffectTexture, 16, 16, 3, 0.15f);
                heartAnimation = new Animation(heartTexture, HeartSize, HeartSize, 3, 0.8f);

                sword = new Sword(swordTexture, new Vector2(4, -10));
                m92Pistol = new Gun(m92PistolTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.M92Pistol);
                revolver = new Gun(revolverTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.Revolver);
                lugerPistol = new Gun(lugerPistolTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.LugerPistol);
                ak47Rifle = new Gun(ak47RifleTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.AK47Rifle);
                m15Rifle = new Gun(m15RifleTexture, new Vector2(4,8), bulletTexture, camera, this, GunType.M15Rifle);
                mp5Smg = new Gun(mp5SmgTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.MP5SMG);
                m24Sniper = new Gun(m24SniperTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.M24Sniper);
                shotgun = new Gun(shotgunTexture, new Vector2(4, 8), bulletTexture, camera, this, GunType.Shotgun);

                List<Items> items = Items.LoadItemsFromDatabase(this);

                foreach (var item in items)
                {
                    if (item.ItemID == 1)
                    {
                        apple = item;
                        break;
                    }
                }

                revolver.LoadGunData(1);
                m92Pistol.LoadGunData(2);
                lugerPistol.LoadGunData(3);
                ak47Rifle.LoadGunData(4);
                m15Rifle.LoadGunData(5);
                mp5Smg.LoadGunData(6);
                m24Sniper.LoadGunData(7);
                shotgun.LoadGunData(8);

                allItemsAndGuns.Add(apple);
                allItemsAndGuns.Add(revolver);
                allItemsAndGuns.Add(m92Pistol);
                allItemsAndGuns.Add(lugerPistol);
                allItemsAndGuns.Add(ak47Rifle);
                allItemsAndGuns.Add(m15Rifle);
                allItemsAndGuns.Add(mp5Smg);
                allItemsAndGuns.Add(m24Sniper);
                allItemsAndGuns.Add(shotgun);
                
                player = new Player(playerIdleAnimation, playerRunAnimation, playerSpawnLocation, sword, collisions, slashEffectAnimation, menuFont, this);
                player.LoadPlayerData(1);
                player.LoadCurrentWeapon(1);
                player.SetCurrentWeapon(m92Pistol);

                player.HP = 6;
                player.SavePlayerData(1);

                enemies = LoadEnemies(2); // Load enemies from database
                enemies.AddRange(LoadEnemies(3));

                mapTexture1 = Content.Load<Texture2D>("Tiles");
                mapTexture2 = Content.Load<Texture2D>("DungeonTiles");
                mapTexture3 = Content.Load<Texture2D>("FairyDungeonTiles");

                menuState = new MenuState(startButtonTexture, controlsButtonTexture, quitButtonTexture, menuFont);
                settingsState = new SettingsState(controlsScreenButtonsTexture, quitButtonTexture, menuFont);

                ChangeLevel(level);

                gameOverState = new GameOverState(_spriteBatch, Content, this, this, customCursorTexture);

                winState = new WinState(_spriteBatch, Content, this, this, customCursorTexture);

                Console.WriteLine("Content loaded successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading content: {ex.Message}");
            }
        }

        public List<Enemy> GetEnemies()
        {
            return enemies;
        }

        public Dictionary<Vector2, int> GetCollisions()
        {
            return collisions;
        }

        private bool IsEnemyDead(Enemy enemy)
        {
            return !enemy.isAlive;
        }

        public void RemoveDeadEnemies()
        {
            enemies.RemoveAll(IsEnemyDead);
        }

        protected override void Update(GameTime gameTime) // Used to check things that can change in real time multiple times every second such as if any keys are pressed
        {   
            KeyboardState currentKeyboardState = Keyboard.GetState(); // Exit key
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.Escape))
                Exit();

            MouseState mouseState = Mouse.GetState(); // Left click shooting
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                if (player.weapon is Gun gun)
                {
                    gun.Shoot(player.Position);
                }
                else
                {
                    player.Slash();
                }
            }

            if (enemySpawnQueue.Count > 0)
            {
                enemies.Add(enemySpawnQueue.Dequeue());
            }

            if (Keyboard.GetState().IsKeyDown(Keys.R)) // Reloading key
            {
                if (player.weapon is Gun gun)
                {
                    gun.StartReload();
                }
            }
            revolver.Update(gameTime);

            heartAnimation.Update(gameTime);

            switch (currentGameState) // Changes game state based on the current game state and runs code in the specified state file such as StartState.cs
            {
                case GameState.Menu:
                    MouseState currentMouseState = Mouse.GetState();
                    currentGameState = menuState.Update(currentMouseState); // Updates the game state based on the mouse state
                    break;

                case GameState.Start:
                    startState.Update(gameTime);
                    camera.Follow(player.Bounds);
                    player.Update(gameTime);
                    RemoveDeadEnemies();
                    break;

                case GameState.Settings:
                    IsMouseVisible = true;
                    currentGameState = settingsState.Update(previousMouseState);
                    previousMouseState = mouseState;
                    break;
                
                case GameState.GameOver:
                    IsMouseVisible = true;
                    gameOverState.Update(mouseState, previousMouseState);
                    previousMouseState = mouseState;
                    break;
                
                case GameState.Win:
                    IsMouseVisible = true;
                    winState.Update(mouseState, previousMouseState);
                    previousMouseState = mouseState;
                    break;
            }
            
            cursorPosition = new Vector2(mouseState.X, mouseState.Y); // Player cursor position updating

            previousMouseState = mouseState;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) // Calls the draw method in the specified state file 
        {   
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: camera.GetTransformMatrix()); 
            _spriteBatch.Draw(backgroundTexture, GraphicsDevice.Viewport.Bounds, Color.White);


            switch (currentGameState) // Draws the game state based on the current game state
            {
                case GameState.Menu:
                    menuState.Draw(_spriteBatch);
                    break;

                case GameState.Start:
                    startState.Draw(_spriteBatch, tilesPerRow);
                    break;

                case GameState.Settings:
                    settingsState.Draw(_spriteBatch);
                    break;

                case GameState.GameOver:
                    camera.ResetPosition(Vector2.Zero);
                    _spriteBatch.Draw(backgroundTexture, GraphicsDevice.Viewport.Bounds, Color.White);
                    gameOverState.Draw(_spriteBatch);
                    break;
                
                case GameState.Win:
                    camera.ResetPosition(Vector2.Zero);
                    _spriteBatch.Draw(backgroundTexture, GraphicsDevice.Viewport.Bounds, Color.White);
                    winState.Draw(_spriteBatch);
                    break;

                case GameState.Quit:
                    Exit();
                    break;
            }

            _spriteBatch.End();

            _spriteBatch.Begin();
            _spriteBatch.Draw(customCursorTexture, cursorPosition, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}