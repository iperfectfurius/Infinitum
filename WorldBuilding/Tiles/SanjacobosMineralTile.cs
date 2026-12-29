
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infinitum.Items;
using Infinitum.Items.Ores;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ObjectData;

namespace Infinitum.WorldBuilding.Tiles
{
    internal class SanjacobosMineralTile : ModTile
    {
        private const int MultiplierStarChance = 100;
        private const int ExpStarChance = 2000;
        private static bool isExcavating;
        private static HashSet<Point16> connectedTilesToDestroy = [];
        public const string TileName = "SanjacobosMineralTile";


        public override void SetStaticDefaults()
        {
            this.MinPick = 35;
            this.MineResist = 1f;
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 100;
            AddMapEntry(new Color(200, 200, 200), this.GetLocalization("SanjacobosTile"));
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<SanjacobosOre>(), -1);
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);

            if (Main.netMode == NetmodeID.MultiplayerClient || connectedTilesToDestroy.Any(e => e == new Point16(i, j)) || fail || effectOnly)
                return;

            List<Point16> vein = FindConnectedTiles(i, j);
            if (vein.Count <= 1)
                return;

            connectedTilesToDestroy = [.. connectedTilesToDestroy.Concat(vein)];

            if (!isExcavating)
                DestroyNeighborVeins(i, j, noItem);
        }

        private List<Point16> FindConnectedTiles(int startX, int startY)
        {
            var connectedTiles = new List<Point16>();
            var pendingTiles = new Queue<Point16>();
            var visitedTiles = new HashSet<Point16>();
            Point16 start = new(startX, startY);

            pendingTiles.Enqueue(start);
            visitedTiles.Add(start);

            while (pendingTiles.Count > 0)
            {
                Point16 current = pendingTiles.Dequeue();
                connectedTiles.Add(current);

                for (int xOffset = -1; xOffset <= 1; xOffset++)
                {
                    for (int yOffset = -1; yOffset <= 1; yOffset++)
                    {
                        if (xOffset == 0 && yOffset == 0)
                            continue;

                        int neighborX = current.X + xOffset;
                        int neighborY = current.Y + yOffset;
                        if (neighborX < 0 || neighborX >= Main.maxTilesX || neighborY < 0 || neighborY >= Main.maxTilesY)
                            continue;

                        Point16 neighbor = new(neighborX, neighborY);
                        if (!visitedTiles.Add(neighbor))
                            continue;

                        Tile tile = Main.tile[neighborX, neighborY];
                        if (tile.HasTile && tile.TileType == Type)
                            pendingTiles.Enqueue(neighbor);
                    }
                }
            }

            return connectedTiles;
        }
        private void DestroyNeighborVeins(int i, int j, bool noItem)
        {
            isExcavating = true;

            while (connectedTilesToDestroy.Count > 0)
            {

                Point16 position = connectedTilesToDestroy.FirstOrDefault();
                if (position == default)
                    break;
                //if (position.X == i && position.Y == j)
                //    continue;

                Tile tile = Main.tile[position.X, position.Y];
                if (!tile.HasTile || tile.TileType != Type)
                {
                    connectedTilesToDestroy.Remove(position);
                    continue;
                }
                    
                connectedTilesToDestroy.Remove(position);
                WorldGen.KillTile(position.X, position.Y, noItem: noItem);
                if (Main.netMode == NetmodeID.Server && !Main.tile[position.X, position.Y].HasTile)
                {
                    int action = noItem ? 4 : 0;
                    NetMessage.SendData(MessageID.TileManipulation, number: action, number2: position.X, number3: position.Y);
                }

                Task.Delay(25).ContinueWith(_ => Main.QueueMainThreadAction(() => DestroyNeighborVeins(i, j, noItem)));
                return;
            }

            isExcavating = false;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            base.KillMultiTile(i, j, frameX, frameY);
        }
        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced)//TODO prevent replace
        {
            return base.CanReplace(i, j, tileTypeBeingPlaced);
        }
        public static void GetDrops(int i, int j)
        {
            if (Main.rand.NextBool(MultiplierStarChance))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<MultiplierStarNoItem>());
            if (Main.rand.NextBool(ExpStarChance))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<ExpStar>());
        }
        //public override bool Drop(int i, int j)
        //{       

        //    return base.Drop(i, j);
        //}
    }
}
