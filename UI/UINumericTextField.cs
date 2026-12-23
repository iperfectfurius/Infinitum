using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.UI;

namespace Infinitum.UI
{
    internal class UINumericTextField(string initialValue, Action<int> valueChanged) : UIElement
    {
        private string text = initialValue;
        private readonly Action<int> onValueChanged = valueChanged;
        private bool focused;
        private int textBlinkerCount;

        public void SetValue(int value)
        {
            text = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            Main.clrInput();
            focused = true;
        }

        public override void Update(GameTime gameTime)
        {
            if (focused && Main.mouseLeft && !ContainsPoint(new Vector2(Main.mouseX, Main.mouseY)))
                focused = false;

            base.Update(gameTime);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();
            Rectangle bounds = dimensions.ToRectangle();
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, bounds, focused ? new Color(35, 45, 70) : new Color(20, 28, 48));

            if (focused)
            {
                PlayerInput.WritingText = true;
                Main.instance.HandleIME();
                string updatedText = FilterInteger(Main.GetInputText(text));
                if (updatedText != text)
                {
                    text = updatedText;
                    if (int.TryParse(text, out int value))
                        onValueChanged(value);
                }
            }

            string displayText = text;
            if (focused && ++textBlinkerCount / 20 % 2 == 0)
                displayText += "|";

            Terraria.Utils.DrawBorderString(spriteBatch, displayText, new Vector2(bounds.X + 5, bounds.Y + 4), Color.White, .8f);
        }

        private static string FilterInteger(string input)
        {
            if (input.Length > 11)
                input = input.Substring(0, 11);

            System.Text.StringBuilder filtered = new(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char character = input[i];
                if (character >= '0' && character <= '9' || character == '-' && i == 0)
                    filtered.Append(character);
            }

            return filtered.ToString();
        }
    }
}
