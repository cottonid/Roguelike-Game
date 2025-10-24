using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MySql.Data.MySqlClient;

namespace MyGame
{
    public class Items
    {
        public int ItemID { get; private set; }
        public string ItemName { get; private set; }
        public string ItemType { get; private set; }
        public int AttackPower { get; private set; }
        public int DefencePower { get; private set; }
        public Texture2D Texture { get; private set; }
        public Vector2 Position;

        public Items(int itemID, string itemName, string itemType, int attackPower, int defencePower, Texture2D texture, Vector2 position)
        {
            ItemID = itemID;
            ItemName = itemName;
            ItemType = itemType;
            AttackPower = attackPower;
            DefencePower = defencePower;
            Texture = texture;
            Position = position;
        }

        public static List<Items> LoadItemsFromDatabase(Game1 game)
        {
            List<Items> items = new List<Items>();
            string query = "SELECT * FROM items";

            using (var connection = new MySqlConnection(Database.connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int itemID = reader.GetInt32("item_id");
                            string itemName = reader.GetString("item_name");
                            string itemType = reader.GetString("item_type");
                            int attackPower = reader.GetInt32("attack_power");
                            int defencePower = reader.GetInt32("defence_power");
                            Texture2D texture = LoadTexture(game, itemName);
                            Vector2 position = new Vector2(1400, 850);

                            Items item = new Items(itemID, itemName, itemType, attackPower, defencePower, texture, position);
                            items.Add(item);
                        }
                    }
                }
            }

            return items;
        }

        private static Texture2D LoadTexture(Game1 game, string itemName)
        {
            if (itemName == "apple")
            {
                return game.appleTexture;
            }
            else
            {
                return null;
            }
        }

        public void Draw(SpriteBatch spriteBatch, float scale)
        {
            spriteBatch.Draw(Texture, Position, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}