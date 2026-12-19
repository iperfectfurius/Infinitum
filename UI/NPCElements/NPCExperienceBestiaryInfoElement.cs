using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Infinitum.UI.NPCElements
{
    internal class NPCExperienceBestiaryInfoElement(float xp) : IBestiaryInfoElement, ICategorizedBestiaryInfoElement, IBestiaryPrioritizedElement
    {
        private static readonly Character_Data InfinitumPlayer = Main.LocalPlayer.GetModPlayer<Character_Data>();
        private readonly float _xp = xp;

        public UIBestiaryEntryInfoPage.BestiaryInfoCategory ElementCategory => UIBestiaryEntryInfoPage.BestiaryInfoCategory.Stats;
        public float OrderPriority => -1f;

        public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
                return null;

            double xp = InfinitumPlayer.CalcXPFromStats(_xp, MessageType.XPFromNPCs);

            UIPanel panel = new(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Stat_Panel"), null, customBarSize: 7)
            {
                IgnoresMouseInteraction = false,
                Width = StyleDimension.FromPixelsAndPercent(-11f, 0.68f),
                Height = StyleDimension.FromPixels(30f),
                BackgroundColor = new Color(43, 56, 101),
                BorderColor = Color.Transparent,
                Left = StyleDimension.FromPixels(3f),
            };
            panel.OnUpdate += ShowXpTooltip;
            panel.SetPadding(0f);
            panel.Append(new UIText($"XP ")
            {
                HAlign = 0.1f,
                VAlign = 0.5f,
                TextColor = Color.Blue

            });

            panel.Append(new UIText($"{xp:n1}")
            {
                HAlign = 1f,
                VAlign = 0.5f
            });

            return panel;
        }

        private void ShowXpTooltip(UIElement element)
        {
            if (element.IsMouseHovering)
            {
                const int offsetX = 100;
                Main.instance.MouseText(
                    InfinitumPlayer.GetCalcXPDescription(_xp, MessageType.XPFromNPCs),
                    0,
                    0,
                    Main.mouseX + 4 + offsetX,
                    Main.mouseY + 4,
                    Main.screenWidth,
                    Main.screenHeight);
            }
        }
    }
}
