using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria.UI;

namespace Infinitum.UI
{
    class UIXPBar : UIElement
    {
        private Asset<Texture2D> backgroundTexture;
        private Asset<Texture2D> fillTexture;
        private Texture2D greenFillTexture;

        public float Progress { get; set; }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();
            if (dimensions.Width <= 0f || dimensions.Height <= 0f)
                return;

            Rectangle bounds = dimensions.ToRectangle();
            bounds.Width = Math.Max(1, (int)Math.Round(dimensions.Width));
            bounds.Height = Math.Max(1, (int)Math.Round(dimensions.Height));

            backgroundTexture ??= Main.Assets.Request<Texture2D>("Images/UI/PlayerResourceSets/HorizontalBars/MP_Fill");
            fillTexture ??= Main.Assets.Request<Texture2D>("Images/UI/PlayerResourceSets/HorizontalBars/HP_Fill");

            spriteBatch.Draw(backgroundTexture.Value, bounds, Color.White);

            float progress = Math.Max(0f, Math.Min(Progress, 1f));
            if (progress <= 0f)
                return;

            Texture2D texture = GetGreenFillTexture();
            int fillWidth = Math.Max(1, (int)Math.Round(bounds.Width * progress));
            int sourceWidth = Math.Max(1, (int)Math.Ceiling(texture.Width * progress));
            Rectangle source = new Rectangle(0, 0, Math.Min(sourceWidth, texture.Width), texture.Height);
            Rectangle fillBounds = bounds;
            fillBounds.Width = fillWidth;
            spriteBatch.Draw(texture, fillBounds, source, Color.White);
        }

        private Texture2D GetGreenFillTexture()
        {
            if (greenFillTexture != null)
                return greenFillTexture;

            Texture2D source = fillTexture.Value;
            Color[] pixels = new Color[source.Width * source.Height];
            source.GetData(pixels);

            for (int i = 0; i < pixels.Length; i++)
            {
                Color pixel = pixels[i];
                byte brightness = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B));
                pixels[i] = new Color((byte)(brightness * 57 / 255), brightness, (byte)(brightness * 20 / 255), pixel.A);
            }

            greenFillTexture = new Texture2D(Main.instance.GraphicsDevice, source.Width, source.Height);
            greenFillTexture.SetData(pixels);
            return greenFillTexture;
        }

    }
}
