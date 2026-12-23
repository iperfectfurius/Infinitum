using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinitum.Skills
{
    internal class MovementSpeed : Skill
    {
        public MovementSpeed(int level) : base(level)
        {
        }

        public override void ApplyStatToPlayer()
        {
            Player.accRunSpeed = Player.accRunSpeed + (float)EffectBuff;
            Player.moveSpeed = Player.moveSpeed + (float)EffectBuff;
            Player.maxRunSpeed = Player.maxRunSpeed + (float)EffectBuff;
        }

        public override void OnInitialize()
        {
            Name = "MovementSpeed";
            DisplayName = "Movement Speed";
            StatName = "moveSpeed";
            Cost = 185;
            EffectBuff = 0;
            MultiplierEffect = 0.01f;
            Type = SkillEnums.Type.PostUpdateEquips;
        }
    }
}
