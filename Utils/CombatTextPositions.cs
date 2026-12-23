using Microsoft.Xna.Framework;
using Terraria.ModLoader.IO;

namespace Infinitum.Utils
{
    public class CombatTextPositions
    {
        public Point ExperienceText { get; set; } = new(0, 155);
        public Point LevelText { get; set; } = new(0, 190);
        public Point CurrentLevel { get; set; } = new(0, 50);
        public Point SkillReset { get; set; } = new(0, 100);
        public Point ResetText { get; set; } = new(0, 300);
        public Point LevelUp { get; set; } = Point.Zero;

        public TagCompound SaveToTag()
        {
            TagCompound tag = new();
            AddPosition(tag, nameof(ExperienceText), ExperienceText);
            AddPosition(tag, nameof(LevelText), LevelText);
            AddPosition(tag, nameof(CurrentLevel), CurrentLevel);
            AddPosition(tag, nameof(SkillReset), SkillReset);
            AddPosition(tag, nameof(ResetText), ResetText);
            AddPosition(tag, nameof(LevelUp), LevelUp);
            return tag;
        }

        public void LoadFromTag(TagCompound tag)
        {
            ExperienceText = ReadPosition(tag, nameof(ExperienceText), ExperienceText);
            LevelText = ReadPosition(tag, nameof(LevelText), LevelText);
            CurrentLevel = ReadPosition(tag, nameof(CurrentLevel), CurrentLevel);
            SkillReset = ReadPosition(tag, nameof(SkillReset), SkillReset);
            ResetText = ReadPosition(tag, nameof(ResetText), ResetText);
            LevelUp = ReadPosition(tag, nameof(LevelUp), LevelUp);
        }

        private static void AddPosition(TagCompound tag, string key, Point position)
        {
            tag.Add($"{key}X", position.X);
            tag.Add($"{key}Y", position.Y);
        }

        private static Point ReadPosition(TagCompound tag, string key, Point fallback)
        {
            if (!tag.TryGet($"{key}X", out int x) || !tag.TryGet($"{key}Y", out int y))
                return fallback;

            return new Point(x, y);
        }
    }
}
