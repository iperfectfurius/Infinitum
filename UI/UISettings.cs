using Infinitum.Utils;
using Microsoft.Xna.Framework;
using Terraria.ModLoader.IO;

namespace Infinitum.UI
{
    internal class UISettings
    {
        private bool expBarPosIsRelative;
        public Vector2 ExpBarPos { get; set; } = new (ExpBarUI.DefaultPos.X, ExpBarUI.DefaultPos.Y);
        public CombatTextPositions TextsPositions = new();
        public void SetSettings()
        {
            SetLastPostExpBar();
        }
        private bool SetLastPostExpBar()
        {
            if (expBarPosIsRelative)
                ExpBarUI.Instance.ChangeOwnRelativePos(ExpBarPos);
            else
                ExpBarUI.Instance.ChangeOwnPos(ExpBarPos);
            return true;
        }
        public void LoadMyData(TagCompound UI)
        {//check for empty
            TagCompound expBar = UI.GetCompound("ExpBar");
            if (expBar.Count == 0) return;

            Vector2 lastExpBarPos = new Vector2(expBar.GetFloat("X"), expBar.GetFloat("Y"));

            ExpBarPos = lastExpBarPos;
            expBar.TryGet("Relative", out expBarPosIsRelative);

            if (UI.TryGet("CombatTextPositions", out TagCompound textPositions))
            {
                TextsPositions.LoadFromTag(textPositions);
            }

        }
        public TagCompound SaveMyData()
        {
            TagCompound UI = new();
            TagCompound expBar = new();
            
            Vector2 expBarPos = ExpBarUI.Instance.GetCurrentRelativePos();

            expBar.Add("X", expBarPos.X);
            expBar.Add("Y", expBarPos.Y);
            expBar.Add("Relative", true);

            if (Main.LocalPlayer.TryGetModPlayer(out CharacterData characterData))
            {
                UI.Add("CombatTextPositions", TextsPositions.SaveToTag());
            }

            UI.Add("ExpBar", expBar);

            return UI;
        }
    }
}
