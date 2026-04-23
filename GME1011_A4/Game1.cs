using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;

namespace GME1011_A4
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private int windowWidth;
        private int windowHeight;

        private SpriteFont font;

        private GoldManager stats;

        //List to hold all pigeon production types
        private List<PigeonProduction> pigeonList;
        private AutoPigeon autoPigeon;

        private Texture2D pigeonTexture;
        private Texture2D buttonUpTexture;
        private Texture2D buttonDownTexture;
        private int buttonScale;

        private bool buttonPressed;
        private bool goldAdded;
        private bool purchasePressed;

        private Texture2D purchaseTexture;
        private Texture2D rectTexture;
        private List<PigeonButton> purchaseButtons;

        private int cost;

        private int autoGoldTimer;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            windowWidth = 1200;
            windowHeight = 800;
            _graphics.PreferredBackBufferWidth = windowWidth;
            _graphics.PreferredBackBufferHeight = windowHeight;

            _graphics.ApplyChanges();

            buttonPressed = false;
            buttonScale = 4;

            goldAdded = false;

            stats = new GoldManager();
            pigeonList = new List<PigeonProduction>();

            cost = 30;

            autoGoldTimer = 60;

            base.Initialize(); 
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            buttonUpTexture = Content.Load<Texture2D>("buttonGreenUp");
            buttonDownTexture = Content.Load<Texture2D>("buttonGreenDown");

            font = Content.Load<SpriteFont>("FontMain");

            purchaseTexture = Content.Load<Texture2D>("Pxiel Art UI borders");
            // 1x1 texture used to draw solid rectangles (background for purchase button)
            rectTexture = new Texture2D(GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });

            // setup multiple purchase buttons
            purchaseButtons = new List<PigeonButton>();
            int purchaseScaleX = 3;
            int baseX = windowWidth - purchaseTexture.Width * purchaseScaleX - 50;
            int baseY = purchaseTexture.Height + 50;
            // AutoPigeon button
            purchaseButtons.Add(new PigeonButton
            {
                Texture = purchaseTexture,
                Background = rectTexture,
                Area = new Rectangle(baseX, baseY, purchaseTexture.Width * purchaseScaleX, purchaseTexture.Height),
                ScaleX = purchaseScaleX,
                Label = "Auto Pigeon",
                CostFunc = (existing) => new AutoPigeon().GetCostForCount(existing),
                Factory = () => new AutoPigeon(),
                IsMatch = (p) => p is AutoPigeon
            });

            // CarrierPigeon button
            purchaseButtons.Add(new PigeonButton
            {
                Texture = purchaseTexture,
                Background = rectTexture,
                Area = new Rectangle(baseX, baseY + (purchaseTexture.Height + 10), purchaseTexture.Width * purchaseScaleX, purchaseTexture.Height),
                ScaleX = purchaseScaleX,
                Label = "Carrier Pigeon",
                CostFunc = (existing) => new CarrierPigeon().GetCostForCount(existing),
                Factory = () => new CarrierPigeon(),
                IsMatch = (p) => p is CarrierPigeon
            });
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // accumulate gold from all pigeon types based on per-type production per second
            float deltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (deltaSeconds > 0)
            {
                foreach (var pb in purchaseButtons)
                {
                    int existing = pigeonList.Count(pb.IsMatch);
                    if (existing <= 0) continue;
                    var sample = pb.Factory();
                    float goldPerSecond = (float)sample.GetGoldPerSecond(existing);
                    if (goldPerSecond > 0)
                    {
                        stats.AddGold(goldPerSecond * deltaSeconds);
                    }
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

         
            //draw gold count
            string goldCount = $"Gold: {stats.GetGold().ToString()}";
            _spriteBatch.DrawString(font, goldCount, new Vector2(windowWidth - font.MeasureString(goldCount).X - 10, 10), Color.Black);


            //button texture
            Texture2D currentButton;
            //button toggle states
            if (buttonPressed)
            {
                currentButton = buttonDownTexture;
            }
            else
            {
                currentButton = buttonUpTexture;
            }

            //button hitbox & interaction
            Rectangle hover = new Rectangle(windowWidth / 2 - currentButton.Width / 2 * buttonScale, windowHeight - windowHeight / 4, currentButton.Width * buttonScale, currentButton.Height * buttonScale);
            Point mousePosition = Mouse.GetState().Position;
            if (hover.Contains(mousePosition))
            {
                if (Mouse.GetState().LeftButton == ButtonState.Pressed)
                {
                    buttonPressed = true;
                    if (!goldAdded) { stats.AddGold(1); }
                    goldAdded = true;
                }
                else
                {
                    goldAdded = false;
                    buttonPressed = false;
                }
            }
            else
            {
                goldAdded = false;
                buttonPressed = false;
            }

            //draw button
            _spriteBatch.Draw(currentButton, new Vector2(windowWidth / 2 - currentButton.Width / 2 * buttonScale, windowHeight - windowHeight / 4), null, Color.White, 0, Vector2.Zero, new Vector2(buttonScale, buttonScale), SpriteEffects.None, 0);
            
            string buttonText = "+1 Gold";
            Vector2 bTextSize = font.MeasureString(buttonText);
            _spriteBatch.DrawString(font, buttonText, new Vector2(windowWidth / 2 - bTextSize.X / 2, windowHeight - windowHeight / 4 + currentButton.Height * buttonScale + 5), Color.Black);

           
            base.Draw(gameTime);

            //===============================
            //PIGEON PRODUCTION DISPLAY
            //===============================
            for (int i = 0; i < purchaseButtons.Count; i++)
            {
                var pb = purchaseButtons[i];
                var area = new Rectangle(pb.Area.X, pb.Area.Y + i * (pb.Area.Height + 10), pb.Area.Width, pb.Area.Height);

                // draw background and texture
                _spriteBatch.Draw(pb.Background, area, Color.White);
                _spriteBatch.Draw(pb.Texture, new Vector2(area.X, area.Y), null, Color.White, 0, Vector2.Zero, new Vector2(pb.ScaleX, 1), SpriteEffects.None, 0);

                int existingCount = pigeonList.Count(pb.IsMatch);
                int buttonCost = pb.CostFunc(existingCount);
                double buttonGoldPerSecond = pb.Factory().GetGoldPerSecond(existingCount);
                string txt = $"{pb.Label}\nCost: {buttonCost}\n+{buttonGoldPerSecond:F1} g/s";
                Vector2 txtSize = font.MeasureString(txt);
                Vector2 txtPos = new Vector2(area.X + area.Width / 2f - txtSize.X / 2f, area.Y + area.Height / 2f - txtSize.Y / 2f);
                _spriteBatch.DrawString(font, txt, txtPos, Color.Black);

                if (area.Contains(mousePosition))
                {
                    var mouse = Mouse.GetState();
                    if (mouse.LeftButton == ButtonState.Pressed)
                    {
                        if (!pb.Pressed)
                        {
                            if (stats.GetGold() >= buttonCost)
                            {
                                stats.RemoveGold(buttonCost);
                                pigeonList.Add(pb.Factory());
                            }
                        }
                        pb.Pressed = true;
                    }
                    else
                    {
                        pb.Pressed = false;
                    }
                }
                else
                {
                    pb.Pressed = false;
                }
            }

            //================================
            //DISPLAY PIGEONS
            //================================
            for (var i = 0; i < pigeonList.Count; i++)
            {
                var pigeon = pigeonList[i];
                string pigeonInfo = pigeon.GetPigeonInfo();
                _spriteBatch.DrawString(font, pigeonInfo, new Vector2(10, 10 + font.MeasureString(pigeonInfo).Y + 80 * i), Color.Black);
            }

            _spriteBatch.End();
        }
    }
}
