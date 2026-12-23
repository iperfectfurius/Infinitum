using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinitum.Skills
{
    internal class GlobalCriticalChance : Skill
    {
        public GlobalCriticalChance(int level) : base(level)
        {
        }

        public override void ApplyStatToPlayer()
        {
            Player.GetCritChance(DamageClass.Melee) = Player.GetCritChance(DamageClass.Melee) + (float)EffectBuff;
            Player.GetCritChance(DamageClass.Magic) = Player.GetCritChance(DamageClass.Magic) + (float)EffectBuff;
            Player.GetCritChance(DamageClass.Ranged) = Player.GetCritChance(DamageClass.Ranged) + (float)EffectBuff;
            //add for mods?
        }

        public override void OnInitialize()
        {

            Name = "GlobalCriticalChance";
            DisplayName = "Critical Chance";
            StatName = "GetCritChance";
            Cost = 250;
            EffectBuff = 0;
            MultiplierEffect = 1;
            Type = SkillEnums.Type.PostUpdateEquips;
        }
        public override string GetStatText()
        {
            return $"{PreText} {EffectBuff}%";
        }
    }

}
