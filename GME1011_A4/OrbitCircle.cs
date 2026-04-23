using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GME1011_A4
{
    using Microsoft.Xna.Framework;
    using Microsoft.Xna.Framework.Graphics;
    using System;
    using System.Collections.Generic;


    //THIS CLASS WAS MADE WITH AI BECAUSE CIRCLES SUCK
    //Here is my prompt:
    //"in c# for monogame, create a transparent circle that will take a list of Texture2D and draw them rotating around the circle,
    //the number of textures is dependent on the list length"

    //I also used Claude instead of ChatGPT because the ai built into VS makes more mistakes than I care to deal with
    //This class also makes no difference functionally, it just looks cool



    // Draws a list of Texture2D icons evenly spaced and rotating around a transparent circle
    // The number of orbit slots is driven by the list length
    // change the list and everything reflows
    internal class OrbitCircle
    {

        //Radius of the orbit path in pixels
        public float OrbitRadius { get; set; } = 120f;

        //Size each texture is drawn at (square)
        public float IconSize { get; set; } = 48f;

        // Rotations per second (positive = clockwise,
        // negative = counter-clockwise).
        // </summary>
        public float RotationSpeed { get; set; } = 0.3f;

        // Tint / alpha applied to every icon
        public Color IconTint { get; set; } = Color.White;

        //Ring to show orbit path

        // Draw a faint ring to visualise the orbit path
        public bool ShowRing { get; set; } = true;

        // Colour of the ring
        public Color RingColor { get; set; } = new Color(255, 255, 255, 60);

        // Thickness of the ring in pixels
        public float RingThickness { get; set; } = 2f;

        private readonly List<Texture2D> _textures;
        private float _angle; // current leading angle in radians
        private Texture2D _pixel; // 1×1 white pixel for ring segments

        //Constructor

        /// <param name="textures">
        ///  Textures to orbit. The list is referenced, not copied —
        ///   you can add/remove entries at runtime and they will reflow
        ///   on the next draw.
        /// </param>
        /// <param name="graphicsDevice">
        ///   Required only when <see cref="ShowRing"/> is <c>true</c>.
        /// </param>
        public OrbitCircle(List<Texture2D> textures, GraphicsDevice graphicsDevice = null)
        {
            _textures = textures ?? throw new ArgumentNullException(nameof(textures));

            if (graphicsDevice != null)
                CreatePixel(graphicsDevice);
        }

        // Call once per frame from your Game.Update();
        public void Update(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _angle += RotationSpeed * MathHelper.TwoPi * delta;

            // Keep the angle in [0, 2π) to avoid float drift over long sessions.
            if (_angle > MathHelper.TwoPi) _angle -= MathHelper.TwoPi;
            if (_angle < 0f) _angle += MathHelper.TwoPi;
        }

        // Call from your Game.Draw() inside an active SpriteBatch.Begin/End block.
        /// <param name="spriteBatch">Active SpriteBatch.</param>
        /// <param name="center">Centre of the orbit circle in screen space.</param>
        public void Draw(SpriteBatch spriteBatch, Vector2 center)
        {
            int count = _textures.Count;
            if (count == 0) return;

            // ── Optional ring ─────────────────────────────────────────────
            if (ShowRing && _pixel != null)
                DrawRing(spriteBatch, center);

            // ── Icons ─────────────────────────────────────────────────────
            float angleStep = MathHelper.TwoPi / count;
            float halfIcon = IconSize * 0.5f;

            for (int i = 0; i < count; i++)
            {
                if (_textures[i] == null) continue;

                float itemAngle = _angle + angleStep * i;

                // Position on the orbit circle
                Vector2 pos = new Vector2(
                    center.X + MathF.Cos(itemAngle) * OrbitRadius,
                    center.Y + MathF.Sin(itemAngle) * OrbitRadius
                );

                // Scale texture to IconSize × IconSize
                float scaleX = IconSize / _textures[i].Width;
                float scaleY = IconSize / _textures[i].Height;

                spriteBatch.Draw(
                    texture: _textures[i],
                    position: pos,
                    sourceRectangle: null,
                    color: IconTint,
                    rotation: 0f,              // icons stay upright
                    origin: new Vector2(_textures[i].Width * 0.5f,
                                                  _textures[i].Height * 0.5f),
                    scale: new Vector2(scaleX, scaleY),
                    effects: SpriteEffects.None,
                    layerDepth: 0f
                );
            }
        }

        //Helper methods

        /// <summary>
        /// Creates the internal 1×1 pixel texture used for ring drawing.
        /// Call this if you pass null for graphicsDevice in the constructor
        /// but later decide you want ShowRing = true.
        /// </summary>
        public void CreatePixel(GraphicsDevice graphicsDevice)
        {
            _pixel = new Texture2D(graphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        /// Approximate the ring with many thin line segments.
        private void DrawRing(SpriteBatch spriteBatch, Vector2 center)
        {
            const int segments = 64;
            float step = MathHelper.TwoPi / segments;

            for (int s = 0; s < segments; s++)
            {
                float a0 = step * s;
                float a1 = step * (s + 1);

                Vector2 p0 = new Vector2(
                    center.X + MathF.Cos(a0) * OrbitRadius,
                    center.Y + MathF.Sin(a0) * OrbitRadius);

                Vector2 p1 = new Vector2(
                    center.X + MathF.Cos(a1) * OrbitRadius,
                    center.Y + MathF.Sin(a1) * OrbitRadius);

                DrawLine(spriteBatch, p0, p1, RingColor, RingThickness);
            }
        }

        /// Draws a line between two points using the 1×1 pixel texture.
        private void DrawLine(SpriteBatch sb, Vector2 from, Vector2 to,
                              Color color, float thickness)
        {
            Vector2 diff = to - from;
            float length = diff.Length();
            float rotation = MathF.Atan2(diff.Y, diff.X);

            sb.Draw(
                texture: _pixel,
                position: from,
                sourceRectangle: null,
                color: color,
                rotation: rotation,
                origin: new Vector2(0f, 0.5f),
                scale: new Vector2(length, thickness),
                effects: SpriteEffects.None,
                layerDepth: 0f
            );
        }
    }
}
