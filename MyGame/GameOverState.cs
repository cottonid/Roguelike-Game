using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace MyGame
{
    public class GameOverState // Manages the game over screen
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

        public GameOverState(SpriteBatch spriteBatch, ContentManager Content, Game game, Game1 game1, Texture2D cursorTexture)
        {
            this.spriteBatch = spriteBatch;
            this.game = game;
            this.game1 = game1;
            customCursorTexture = cursorTexture;
            LoadContent(Content);
        }

        private void LoadContent(ContentManager Content) // Loads the content for the game over screen
        {
            quitToMenuButtonTexture = Content.Load<Texture2D>("QuitToMenuButton");
            quitButtonTexture = Content.Load<Texture2D>("QuitButton");
            font = Content.Load<SpriteFont>("MenuFont");

            quitToMenuButton = new Button(quitToMenuButtonTexture, font, "Quit To Menu", new Rectangle(400, 200, 200, 50), Color.Black);
            quitButton = new Button(quitButtonTexture, font, "Quit", new Rectangle(400, 270, 200, 50), Color.Black);
        }

        public void Update(MouseState currentMouseState, MouseState previousMouseState) // Updates the game over screen if any buttons are clicked
        {
            cursorPosition = new Vector2(currentMouseState.X, currentMouseState.Y);

            if (quitToMenuButton.IsClicked(currentMouseState, previousMouseState))
            {
                game1.ChangeGameState(GameState.Menu);
                
            }
            if (quitButton.IsClicked(currentMouseState, previousMouseState))
            {
                game.Exit();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, "Game Over", new Vector2(400, 100), Color.White, 0, Vector2.Zero, 2.0f, SpriteEffects.None, 0);
            quitButton.Draw(spriteBatch);
            quitToMenuButton.Draw(spriteBatch);
            spriteBatch.Draw(customCursorTexture, cursorPosition, Color.White);
        }
    }
}