using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;


namespace MyGame
{
    public class Button
    {
        private Texture2D texture;
        private Rectangle rectangle;
        private SpriteFont font;
        private Color color;
        private string text;
        private Vector2 textPosition;
        public string Text => text; 

        public Button(Texture2D texture, SpriteFont font, string text, Rectangle rectangle, Color color) // Constructor for the buttons in the game
        {
            this.texture = texture;
            this.rectangle = rectangle;
            this.font = font;
            this.text = text;
            this.color = color;
            Vector2 textSize = font.MeasureString(text);
            textPosition = new Vector2(rectangle.X + (rectangle.Width - textSize.X) / 2, rectangle.Y + (rectangle.Height - textSize.Y) / 2);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, rectangle, Color.White);
            spriteBatch.DrawString(font, text, textPosition, color);
        }

        public bool IsClicked(MouseState currentMouseState, MouseState previousMouseState)
        {
            return currentMouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released && rectangle.Contains(currentMouseState.Position);
        }
    }
}
