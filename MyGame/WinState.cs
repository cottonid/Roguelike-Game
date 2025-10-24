using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace MyGame
{
    public class WinState // Manages the game over screen
    {
        private Texture2D quitToMenuButtonTexture;
        private Texture2D quitButtonTexture;
        private Texture2D customCursorTexture;
        private SpriteFont font;
        private Button quitButton;
        private Button quitToMenuButton;
        private SpriteBatch spriteBatch;
        private Game game;
        private Game1 game1;
        private Vector2 cursorPosition;

        public WinState(SpriteBatch spriteBatch, ContentManager Content, Game game, Game1 game1, Texture2D cursorTexture)
        {
            this.spriteBatch = spriteBatch;
            this.game = game;
            this.game1 = game1;
            customCursorTexture = cursorTexture;
            LoadContent(Content);
        }

        private void LoadContent(ContentManager Content)
        {
            quitButtonTexture = Content.Load<Texture2D>("QuitButton");
            font = Content.Load<SpriteFont>("MenuFont");

            quitButton = new Button(quitButtonTexture, font, "Quit", new Rectangle(400, 270, 200, 50), Color.Black);
        }

        public void Update(MouseState currentMouseState, MouseState previousMouseState)
        {
            cursorPosition = new Vector2(currentMouseState.X, currentMouseState.Y);

            if (quitButton.IsClicked(currentMouseState, previousMouseState))
            {
                game.Exit();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, "Congratulations, you have beaten the dungeon", new Vector2(00, 100), Color.White, 0, Vector2.Zero, 2.0f, SpriteEffects.None, 0);
            quitButton.Draw(spriteBatch);
            spriteBatch.Draw(customCursorTexture, cursorPosition, Color.White);
        }
    }
}