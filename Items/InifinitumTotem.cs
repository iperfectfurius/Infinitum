using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.ID;

namespace Infinitum.Items
{
    internal class InfinitumTotem : ModItem
    {
        private static string currentDifficultyText = string.Empty;

        public override void SetStaticDefaults()
        {
            UpdateDifficultyText();
        }
        public override void SetDefaults()
        {
            Item.maxStack = 1;
            Item.width = 25;
            Item.height = 25;
            Item.rare = ItemRarityID.Purple;
            Item.consumable = false;
            Item.UseSound = SoundID.Item3;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.autoReuse = false;
            Item.useTime = 120;
            Item.useAnimation = 8;
            Item.useTurn = false;

        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            foreach (TooltipLine line in tooltips)
            {
                if (line.Text.Contains("Setted Difficulty", StringComparison.Ordinal))
                {
                    line.Text = this.GetLocalization("Tooltip").Format(currentDifficultyText).Split('\n')[1];
                    break;
                }
            }
        }

        internal static void UpdateDifficultyText()
        {
            currentDifficultyText = Infinitum.instance.Difficulty?.DifficultySetted.ToString();
        }

        public override bool? CanAutoReuseItem(Player player)
        {
            return false;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.Server || Main.netMode == NetmodeID.SinglePlayer)
                Main.ExecuteCommand("/difficulty increase", new InifnitumCommandCaller());

            UpdateDifficultyText();
            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.Register();

            base.AddRecipes();
        }

        public class InifnitumCommandCaller : CommandCaller
        {
            public CommandType CommandType => CommandType.World;

            public Player Player => Main.LocalPlayer;

            public void Reply(string text, Color color = default)
            {
                //throw new NotImplementedException();
            }
        }
    }
}
