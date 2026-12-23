using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Infinitum.UI
{
    internal class DragableUIPanel : UIPanel
    {
        private Vector2 offset;
        public bool dragging;
        public bool continueStuff = false;

        public override void OnInitialize()
        {
            base.OnInitialize();
            SetPadding(0);

            OnLeftMouseDown += (e, i) => DragStart(e);
            OnLeftMouseUp += (e, i) => DragEnd(e);
        }

        private void DragStart(UIMouseEvent evt)
        {
            if (evt.Target is UINumericTextField)
                return;

            CalculatedStyle dimensions = GetDimensions();
            offset = new Vector2(evt.MousePosition.X - dimensions.X, evt.MousePosition.Y - dimensions.Y);
            dragging = true;
        }
        private void DragEnd(UIMouseEvent evt)
        {
            if (!dragging)
                return;

            Vector2 end = evt.MousePosition;
            dragging = false;

            CalculatedStyle parentDimensions = Parent.GetInnerDimensions();
            Left.Set(end.X - offset.X - parentDimensions.X, 0f);
            Top.Set(end.Y - offset.Y - parentDimensions.Y, 0f);

            Recalculate();
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if ((ContainsPoint(Main.MouseScreen) && !continueStuff) || dragging)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            if (dragging)
            {
                CalculatedStyle parentDimensions = Parent.GetInnerDimensions();
                Left.Set(Main.mouseX - offset.X - parentDimensions.X, 0f);
                Top.Set(Main.mouseY - offset.Y - parentDimensions.Y, 0f);
                Recalculate();
            }


            var parentSpace = Parent.GetDimensions().ToRectangle();
            if (!GetDimensions().ToRectangle().Intersects(parentSpace))
            {
                Left.Pixels = Terraria.Utils.Clamp(Left.Pixels, 0, parentSpace.Right - Width.Pixels);
                Top.Pixels = Terraria.Utils.Clamp(Top.Pixels, 0, parentSpace.Bottom - Height.Pixels);
                Recalculate();
            }
        }

    }
}
