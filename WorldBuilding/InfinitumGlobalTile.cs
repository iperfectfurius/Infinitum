using Infinitum.Items;
using Infinitum.WorldBuilding.Tiles;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;

namespace Infinitum.WorldBuilding
{
    internal class InfinitumGlobalTile : GlobalTile
    {
        private static readonly Mod myMod = ModLoader.GetMod("Infinitum");
        private readonly float BaseXP = 0.5f;
        private float AccumulatedXP = 0;
        private bool HaveXPAccumulated = false;
        private Task timer;
        private bool notUnloadedTiles = true;
        private readonly int[] BlockCountedAsORe = new int[] { 63, 64, 65, 66, 67, 68, 262, 263, 264, 265, 266, 267, 408 };
        internal static readonly HashSet<Point16> BannedTiles = new();
        private ModPacket myPacket;

        internal static bool AddBannedTile(int i, int j)
        {
            return BannedTiles.Add(new Point16(i, j));
        }

        public override void Drop(int i, int j, int type)
        {

            float xp = 0;
            Point16 pos = new(i, j);

            if (BannedTiles.Contains(pos))
            {
                BannedTiles.Remove(pos);
                return;
            }
            //Mod content
            var tile = TileLoader.GetTile(type);
            if (tile != null)
            {
                //provisional, calamity dont register ores to main.
                if (!TileID.Sets.Ore[type] && !Main.tileSpelunker[type])
                {
                    if (Main.rand.NextBool(MultiplierStarNoItem.ChanceFromBlocks))
                        Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<MultiplierStarNoItem>());
                    if (Main.rand.NextBool(ExpStar.ChanceFromBlocks))
                        Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<ExpStar>());

                    return;
                }

                xp = (tile.MinPick * BaseXP);

                xp = xp == 0 ? 1 : xp;

                if (tile.GetType().Name == SanjacobosMineralTile.TileName)
                {
                    SanjacobosMineralTile.GetDrops(i, j);
                    xp += 35f;
                }


                //if tile is more big than 1 tile better to sendAccumulated XP for less traffic
                if (Main.netMode != NetmodeID.Server)
                {
                    Main.CurrentPlayer.GetModPlayer<Character_Data>().AddXp(xp, MessageType.XPFromOtherSources);
                }
                else if (Main.netMode == NetmodeID.Server)
                {
                    SendXPToPlayers(xp);
                }

                if (Main.rand.NextBool(MultiplierStarNoItem.ChanceFromOres))
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<MultiplierStarNoItem>());
                if (Main.rand.NextBool(ExpStar.ChanceFromOres))
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<ExpStar>());
                return;

            }

            if (!IsOre(type))
            {
                int multiplierStarChance = MultiplierStarNoItem.ChanceFromBlocks;
                int expStarChance = ExpStar.ChanceFromBlocks;

                //Special and global Tiles.
                switch (type)
                {

                    case (int)TileIDEnum.PineTree:
                    case (int)TileIDEnum.PalmTree:
                    case (int)TileIDEnum.Trees:
                        SendAccumulatedXPFromTile(1.5f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeAmethyst:
                        SendAccumulatedXPFromTile(35.0f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeTopaz:
                        SendAccumulatedXPFromTile(37.5f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeSapphire:
                        SendAccumulatedXPFromTile(38.5f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeEmerald:
                        SendAccumulatedXPFromTile(40.0f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeRuby:
                        SendAccumulatedXPFromTile(42.5f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeAmber:
                        SendAccumulatedXPFromTile(50.0f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.TreeDiamond:
                        SendAccumulatedXPFromTile(50.0f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                        expStarChance = ExpStar.ChanceFromTrees;
                        break;
                    case TileID.Heart:
                    case TileID.LifeFruit:
                        SendAccumulatedXPFromTile(500f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromHearts;
                        expStarChance = ExpStar.ChanceFromHearts;
                        break;
                    case TileID.DemonAltar:
                        SendAccumulatedXPFromTile(500f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromAltars;
                        expStarChance = ExpStar.ChanceFromAltars;
                        break;
                    case TileID.ShadowOrbs:
                        SendAccumulatedXPFromTile(250f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromOrbs;
                        expStarChance = ExpStar.ChanceFromOrbs;
                        break;
                    case TileID.Pots:
                        SendAccumulatedXPFromTile(7.5f);
                        multiplierStarChance = MultiplierStarNoItem.ChanceFromPots;
                        expStarChance = ExpStar.ChanceFromPots;
                        break;
                    default:
                        if (TileID.Sets.IsATreeTrunk[type])
                        {
                            SendAccumulatedXPFromTile(0.5f);
                            multiplierStarChance = MultiplierStarNoItem.ChanceFromTrees;
                            expStarChance = ExpStar.ChanceFromTrees;
                        }
                        break;
                }

                if (Main.rand.NextBool(multiplierStarChance))
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<MultiplierStarNoItem>());
                if (Main.rand.NextBool(expStarChance))
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<ExpStar>());
                return;

            }

            switch (type)
            {
                case (int)TileIDEnum.Copper:
                    xp = 12.5f;
                    break;
                case (int)TileIDEnum.Tin:
                    xp = 12.5f;
                    break;
                case (int)TileIDEnum.Lead:
                    xp = 15f;
                    break;
                case (int)TileIDEnum.Iron:
                    xp = 15f;
                    break;
                case (int)TileIDEnum.Silver:
                    xp = 17.5f;
                    break;
                case (int)TileIDEnum.Tungsten:
                    xp = 20f;
                    break;
                case (int)TileIDEnum.Gold:
                    xp = 22.5f;
                    break;
                case (int)TileIDEnum.Platinum:
                    xp = 25f;
                    break;
                case (int)TileIDEnum.Meteorite:
                    xp = 27.5f;
                    break;
                case (int)TileIDEnum.Demonite:
                    xp = 30f;
                    break;
                case (int)TileIDEnum.Crimtane:
                    xp = 32.5f;
                    break;
                case (int)TileIDEnum.Hellstone:
                    xp = 35f;
                    break;
                case (int)TileIDEnum.Cobalt:
                    xp = 37.5f;
                    break;
                case (int)TileIDEnum.Palladium:
                    xp = 37.5f;
                    break;
                case (int)TileIDEnum.Mythril:
                    xp = 42.5f;
                    break;
                case (int)TileIDEnum.Orichalcum:
                    xp = 42.5f;
                    break;
                case (int)TileIDEnum.Adamantite:
                    xp = 47.5f;
                    break;
                case (int)TileIDEnum.Titanium:
                    xp = 47.5f;
                    break;
                case (int)TileIDEnum.Chlorophyte:
                    xp = 52.5f;
                    break;
                case (int)TileID.LunarOre:
                    xp = 55.0f;
                    break;
                case (int)TileIDEnum.AmethystGemspark:
                case (int)TileIDEnum.Amethyst:
                    xp = 100f;
                    break;
                case (int)TileIDEnum.TopazGemspark:
                case (int)TileIDEnum.Topaz:
                    xp = 105f;
                    break;
                case (int)TileIDEnum.SapphireGemspark:
                case (int)TileIDEnum.Sapphire:
                    xp = 110f;
                    break;
                case (int)TileIDEnum.EmeraldGemspark:
                case (int)TileIDEnum.Emerald:
                    xp = 115f;
                    break;
                case (int)TileIDEnum.RubyGemspark:
                case (int)TileIDEnum.Ruby:
                    xp = 120;
                    break;
                case (int)TileIDEnum.DiamondGemspark:
                case (int)TileIDEnum.Diamond:
                    xp = 130f;
                    break;
                default:
                    break;
            }

            if (Main.netMode != NetmodeID.Server)
            {
                Main.CurrentPlayer.GetModPlayer<Character_Data>().AddXp(xp, MessageType.XPFromOtherSources);
            }

            else if (Main.netMode == NetmodeID.Server)//too much traffic?
            {
                SendXPToPlayers(xp);
            }

            if (Main.rand.NextBool(MultiplierStarNoItem.ChanceFromOres))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<MultiplierStarNoItem>());
            if (Main.rand.NextBool(ExpStar.ChanceFromOres))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<ExpStar>());

            return;

        }
        private bool IsOre(int type)
        {
            if (TileID.Sets.Ore[type] || BlockCountedAsORe.Contains(type) || TileLoader.GetTile(type) != null)
                return true;
            return false;

        }

        public override void PlaceInWorld(int i, int j, int type, Item item)
        {
            base.PlaceInWorld(i, j, type, item);
            //TODO Check for multitile blocks
            if (IsOre(item.createTile))
            {
                bool added = AddBannedTile(i, j);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    myPacket = myMod.GetPacket();
                    myPacket.Write((byte)MessageType.PlacedTile);
                    myPacket.Write(i);
                    myPacket.Write(j);
                    myPacket.Send();
                }
                else if (Main.netMode == NetmodeID.Server && added)
                {
                    myPacket = myMod.GetPacket();
                    myPacket.Write((byte)MessageType.PlacedTile);
                    myPacket.Write(i);
                    myPacket.Write(j);
                    myPacket.Send();
                }
            }

        }
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            base.KillTile(i, j, type, ref fail, ref effectOnly, ref noItem);
        }

        public override void Unload()
        {
            //save actual banned tiles?
            BannedTiles.Clear();
            base.Unload();
        }
        private void SendXPToPlayers(float xp)
        {
            myPacket = myMod.GetPacket();
            myPacket.Write((byte)MessageType.XPFromOtherSources);
            myPacket.Write(xp);
            myPacket.Send();
        }
        private void SendAccumulatedXPFromTile(float xp)
        {
            //This method is only for prevent a lot of traffic at the same time
            AccumulatedXP += xp;

            if (!HaveXPAccumulated)
            {
                HaveXPAccumulated = true;
                timer = Task.Delay(100).ContinueWith((e) =>
                {

                    if (Main.netMode == NetmodeID.SinglePlayer)
                    {
                        Main.CurrentPlayer.GetModPlayer<Character_Data>().AddXp(AccumulatedXP, MessageType.XPFromOtherSources);
                    }

                    else if (Main.netMode == NetmodeID.Server)
                    {
                        SendXPToPlayers(AccumulatedXP);
                    }
                    HaveXPAccumulated = false;
                    AccumulatedXP = 0;
                });
            }
        }

    }

}

