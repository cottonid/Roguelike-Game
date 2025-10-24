using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MyGame
{
    public class Player : GameObject
    {
        public int HP { get; set; }
        public int MaxHP { get; set; } = 6;
        public int Attack { get; set; }
        public int Defence { get; set; }
        public int Currency { get; set; }
        private Rectangle collisionBox = new Rectangle(1000, 150, 16, 16);
        private Rectangle collisionBoxItems = new Rectangle(1000, 150, 16, 16);
        private Animation idleAnimation;
        private Animation runAnimation;
        private Animation currentAnimation;
        private Animation slashEffectAnimation;
        public Weapon weapon;
        private Gun gun;
        private Sword sword;
        private Game1 game1;
        private Vector2 previousPosition;
        private bool isSlashing;
        private bool hasSlashed;
        private float slashDuration = 0.5f;
        private float slashTimer = 0f;
        private float slashCooldown = 0.75f;
        private float lastDamageTime = 2.5f;
        private const float damageCooldown = 2.5f;
        private SpriteFont font; // Font for rendering text
        private SpriteEffects spriteEffects;
        private Dictionary<Vector2, int> collisions;

        public Player(Animation idleAnimation, Animation runAnimation, Vector2 position, Weapon weapon, Dictionary<Vector2, int> collisions, Animation slashEffectAnimation, SpriteFont font, Game1 game1)
            : base(idleAnimation.Texture)
        {
            this.idleAnimation = idleAnimation;
            this.runAnimation = runAnimation;
            currentAnimation = idleAnimation;

            Position = position;
            previousPosition = position;

            Enabled = true;
            Visible = true;
            Scale = 2f;

            this.weapon = weapon;
            spriteEffects = SpriteEffects.None;
            this.collisions = collisions;

            this.slashEffectAnimation = slashEffectAnimation;
            isSlashing = false;
            hasSlashed = false;
            slashTimer = 0;

            this.font = font; // Initialize the font for health counter
            this.game1 = game1; // Set the Game1 instance

            SetCurrentWeapon(weapon);
        }

        public void LoadCurrentWeapon(int playerID)
        {
            string query = "SELECT current_weapon FROM player WHERE player_id = @player_id";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@player_id", playerID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string weaponType = reader.GetString("current_weapon"); // Get the weapon type from the database under the current_weapon column
                            switch (weaponType)
                            {
                                case "Sword":
                                    SetCurrentWeapon(game1.sword);
                                    break;
                                case "Revolver":
                                    SetCurrentWeapon(game1.revolver);
                                    break;
                                case "LugerPistol":
                                    SetCurrentWeapon(game1.lugerPistol);
                                    break;
                                case "M92Pistol":
                                    SetCurrentWeapon(game1.m92Pistol);
                                    break;
                                case "AK47Rifle":
                                    SetCurrentWeapon(game1.ak47Rifle);
                                    break;
                                case "M15Rifle":
                                    SetCurrentWeapon(game1.m15Rifle);
                                    break;
                                case "MP5SMG":
                                    SetCurrentWeapon(game1.mp5Smg);
                                    break;
                                case "M24Sniper":
                                    SetCurrentWeapon(game1.m24Sniper);
                                    break;
                                case "Shotgun":
                                    SetCurrentWeapon(game1.shotgun);
                                    break;
                            }
                            
                        }
                    }
                }
            }
        }

        public void TakeDamage(int damage)
        {
            if (lastDamageTime >= damageCooldown)
            {
                HP -= damage;
                if (HP < 0) HP = 0;

                if (HP == 0)
                {
                    game1.ChangeGameState(GameState.GameOver);
                }

                lastDamageTime = 0f;
            }
        }

        public void Reset(Vector2 startPosition, Dictionary<Vector2, int> collisions)
        {
            HP = 6;
            Attack = 5;
            Defence = 5;
            Currency = 0;
            Position = startPosition;
            this.collisions = collisions;
        }

        public void UseItem(Items item)
        {
            if (item.ItemType == "consumable")
            {
                if (item.DefencePower > 0)
                {
                    HP += item.DefencePower;
                    if (HP > MaxHP)
                    {
                        HP = MaxHP;
                    }
                }

                if (item.AttackPower > 0)
                {
                    Attack += item.AttackPower;
                }
            }
        }

        public void Slash()
        {
            if (!isSlashing && slashTimer >= slashCooldown)
            {
                isSlashing = true;
                hasSlashed = false;
                slashTimer = 0;
            }
        }

        public void SetCurrentWeapon(Weapon weapon)
        {
            this.weapon = weapon;
            if (weapon is Gun)
            {
                gun = (Gun)weapon;
            }
            else if (weapon is Sword)
            {
                sword = (Sword)weapon;
            }
        }

        // Defines inherrent properties of the player object, => is used to override the properties of the GameObject class and define the properties of the player object
        public override Rectangle Bounds => new Rectangle((int)(Position.X - (currentAnimation.FrameWidth * Scale * 1.5f - currentAnimation.FrameWidth * Scale) / 2), (int)(Position.Y - (currentAnimation.FrameHeight * Scale * 1.5f - currentAnimation.FrameHeight * Scale) / 2), (int)(currentAnimation.FrameWidth * Scale * 1.5f), (int)(currentAnimation.FrameHeight * Scale * 1.5f));
        public override Vector2 Origin => new Vector2(currentAnimation.FrameWidth / 2, currentAnimation.FrameHeight / 2);
        public override Texture2D Texture => currentAnimation.Texture;

        public void SavePlayerData(int playerID) // Saving
        {
            string query = @"REPLACE INTO player (player_id, player_hp, attack, defence, currency, current_weapon) VALUES (@player_id, @player_hp, @attack, @defence, @currency, @current_weapon)";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@player_id", playerID);
                    command.Parameters.AddWithValue("@player_hp", HP);
                    command.Parameters.AddWithValue("@attack", Attack);
                    command.Parameters.AddWithValue("@defence", Defence);
                    command.Parameters.AddWithValue("@currency", Currency);
                    command.Parameters.AddWithValue("@current_weapon", GetCurrentWeaponType());
                    command.ExecuteNonQuery();
                }
            }
        }
        private string GetCurrentWeaponType()
        {
            if (weapon is Sword)
            {
                return "Sword";
            }
            else if (weapon is Gun gun)
            {
                switch (gun.Type)
                {
                    case GunType.Revolver:
                        return "Revolver";
                    case GunType.LugerPistol:
                        return "LugerPistol";
                    case GunType.M92Pistol:
                        return "M92Pistol";
                    case GunType.AK47Rifle:
                        return "AK47Rifle";
                    case GunType.M15Rifle:
                        return "M15Rifle";
                    case GunType.MP5SMG:
                        return "MP5SMG";
                    case GunType.M24Sniper:
                        return "M24Sniper";
                    case GunType.Shotgun:
                        return "Shotgun";
                }
            }
            return "None";
        }

        public void LoadPlayerData(int playerID) // Loading player data from the database
        {
            string query = "SELECT player_hp, attack, defence, currency FROM player WHERE player_id = @player_id";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@player_id", playerID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            HP = reader.GetInt32("player_hp");
                            Attack = reader.GetInt32("attack");
                            Defence = reader.GetInt32("defence");
                            Currency = reader.GetInt32("currency");
                        }
                    }
                }
            }

            LoadCurrentWeapon(playerID);
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();
            float speed = 100f * (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 movement = Vector2.Zero; // Player movement vector

            if (keyboardState.IsKeyDown(Keys.W)) movement.Y -= speed;
            if (keyboardState.IsKeyDown(Keys.S)) movement.Y += speed;
            if (keyboardState.IsKeyDown(Keys.A)) movement.X -= speed;
            if (keyboardState.IsKeyDown(Keys.D)) movement.X += speed;

            if (movement.LengthSquared() > 0)
            {
                movement.Normalize();
            }

            lastDamageTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
            slashTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (isSlashing)
            {
                if (slashTimer >= slashDuration)
                {
                    isSlashing = false;
                    slashTimer = 0;
                    hasSlashed = true; // Mark that the slash has completed
                }

                IsSwordCollidingWithEnemies();
            }

            

            if (gun != null)
            {
                gun.Update(gameTime);

                if (Keyboard.GetState().IsKeyDown(Keys.Space))
                {
                    gun.Shoot(Position);
                }
            }

            if (isSlashing)
            {
                slashEffectAnimation.Update(gameTime);
            }
            else
            {
                currentAnimation.Update(gameTime);
            }

            movement *= speed;

            Vector2 oldPosition = Position;
            Vector2 newPosition;

            // Check horizontal collisions first
            newPosition = Position + new Vector2(movement.X, 0);
            if (!IsCollidingWithTile(newPosition) && !IsCollidingWithEnemy(newPosition) && !IsCollidingWithChest(newPosition))
            {
                Position = newPosition;
            }

            // Check vertical collisions next
            newPosition = Position + new Vector2(0, movement.Y);
            if (!IsCollidingWithTile(newPosition) && !IsCollidingWithEnemy(newPosition) && !IsCollidingWithChest(newPosition))
            {
                Position = newPosition;
            }

            if (Position != oldPosition)
            {
                currentAnimation = runAnimation;

                if (movement.X < 0)
                {
                    spriteEffects = SpriteEffects.FlipHorizontally;
                }
                else if (movement.X > 0)
                {
                    spriteEffects = SpriteEffects.None;
                }
            }
            else
            {
                currentAnimation = idleAnimation;
            }

            currentAnimation.Update(gameTime);
        }

        private void IsSwordCollidingWithEnemies() // Check if the sword is colliding with an enemy and call the TakeDamage method on the enemy
        {
            if (weapon == null || !hasSlashed) return;

            Rectangle swordBounds = weapon.GetCollisionBox(Position, Scale, spriteEffects);

            foreach (var enemy in game1.GetEnemies())
            {
                if (swordBounds.Intersects(enemy.Bounds))
                {
                    enemy.TakeDamage(Attack);
                }
            }
            
        }

        private bool IsCollidingWithEnemy(Vector2 position) // Check if the player is colliding with an enemy
        {
            Rectangle playerBounds = new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)(currentAnimation.FrameWidth * Scale),
                (int)(currentAnimation.FrameHeight * Scale)
            );

            foreach (var enemy in game1.GetEnemies())
            {
                if (playerBounds.Intersects(enemy.Bounds))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsCollidingWithChest(Vector2 position)
        {
            Rectangle playerBounds = new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)(currentAnimation.FrameWidth * Scale),
                (int)(currentAnimation.FrameHeight * Scale)
            );

            foreach (var chestPos in game1.chestLocations)
            {
                Rectangle chestBounds = new Rectangle(
                    (int)chestPos.X + 24 - 3,
                    (int)chestPos.Y + 24,
                    8,
                    8
                );

                if (playerBounds.Intersects(chestBounds))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsCollidingWithTile(Vector2 position)
        {
            int tileSize = 32; // The size of each tile after scaling up
            int collisionBoxSize = 8; 
            Rectangle playerBounds = new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)(currentAnimation.FrameWidth * Scale),
                (int)(currentAnimation.FrameHeight * Scale)
            );

            foreach (var entry in collisions)
            {
                Vector2 tilePos = entry.Key * tileSize;
                int tileID = entry.Value;

                if (tileID == 93 || tileID == 105 || tileID == 0 || tileID == 6) // Specified tiles are those that player collides with using their IDs
                {
                    Rectangle tileBounds = new Rectangle(
                        (int)tilePos.X + tileSize - collisionBoxSize,
                        (int)tilePos.Y + tileSize - collisionBoxSize,
                        collisionBoxSize,
                        collisionBoxSize
                    );

                    if (playerBounds.Intersects(tileBounds))
                    {
                        if (tileID == 105)
                        {
                            collisions.Clear();

                            switch (game1.level) 
                            {
                                case 1:
                                    game1.ChangeLevel(6);
                                    break;
                                case 2:
                                    game1.ChangeLevel(3);
                                    break;
                                case 3:
                                    game1.ChangeLevel(4);
                                    break;
                                case 4:
                                    game1.ChangeLevel(5);
                                    break;
                                case 5:
                                    game1.ChangeLevel(6);
                                    
                                    foreach (var enemy in game1.GetEnemies())
                                    {
                                        enemy.isBoss = true;
                                    }
                                    break;  
                            }
                        }

                        if (tileID == 6)
                        {
                            game1.Exit();
                        }

                        return true;
                    }

                }
            }

            return false;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            MouseState mouseState = Mouse.GetState();
            Vector2 cursorPosition = new Vector2(mouseState.X, mouseState.Y); 
            Vector2 weaponPosition = Position + weapon.offset * Scale;
            float angle = (float)Math.Atan2(cursorPosition.Y - weaponPosition.Y, cursorPosition.X - weaponPosition.X);

            bool isMovingLeft = Position.X < previousPosition.X;
            bool isMovingRight = Position.X > previousPosition.X;
            bool shouldFlipGun = angle > Math.PI / 2 || angle < -Math.PI / 2;

            if (isMovingLeft)
            {
                spriteEffects = SpriteEffects.FlipHorizontally;
            }
            else if (isMovingRight)
            {
                spriteEffects = SpriteEffects.None;
            }
            else if (shouldFlipGun)
            {
                spriteEffects = SpriteEffects.FlipHorizontally;
            }

            currentAnimation.Draw(spriteBatch, Position, Scale, Rotation, Origin, spriteEffects);

            if (isSlashing)
            {
                Vector2 slashPosition = Position;

                if (spriteEffects == SpriteEffects.None)
                {
                    slashPosition += new Vector2(32, -5);
                }
                else if (spriteEffects == SpriteEffects.FlipHorizontally)
                {
                    slashPosition += new Vector2(-32, -5);
                }

                slashEffectAnimation.Draw(spriteBatch, slashPosition, Scale, Rotation, Origin, spriteEffects);
            }

            if (gun != null)
            {
                gun.Draw(spriteBatch, Position, Scale, spriteEffects);
            }

            if (!isSlashing && weapon != null)
            {
                weapon.Draw(spriteBatch, Position, Scale, spriteEffects);
            }

            previousPosition = Position;
        }
    }
}
