using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;

namespace VillageAlice
{
    /// <summary>
    /// 美梦
    /// 攻击时有&a%概率(60%-干扰抵抗率)攻击自己。
    /// 进入[梦境]时，受到&b(50%+1攻击力)的混乱伤害，然后减少一层。
    /// </summary>
    public class B_FVAlice_1 : Buff, IP_ChangeReality, IP_SkillUse_User
    {
        public void ChangeReality(bool istrue)
        {
            if (istrue && this.BChar != null && !this.BChar.IsDead && this.Usestate_F != null)
            {
                this.BChar.ChaosDamage(this.Usestate_F, (int)(this.Usestate_F.GetStat.atk * 0.5f + 1), false);
                this.SelfStackDestroy();
            }
        }

        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            // 仅对攻击/伤害类技能触发自伤判定，且移除 TargetSelect 重复补丁以保证真实概率为 60%-干扰抵抗率
            if (SkillD == null || !SkillD.IsDamage || Targets == null || this.BChar == null)
            {
                return;
            }

            int chance = Mathf.Clamp((int)(60 - this.BChar.GetStat.RES_CC), 0, 100);
            if (chance > 0 && RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, chance))
            {
                Targets.Clear();
                Targets.Add(this.BChar);
            }
        }

        public override string DescExtended()
        {
            int chance = this.BChar != null ? Mathf.Clamp((int)(60 - this.BChar.GetStat.RES_CC), 0, 100) : 60;
            int dmg = this.Usestate_F != null ? (int)(this.Usestate_F.GetStat.atk * 0.5f + 1) : 0;
            return base.DescExtended()
                .Replace("&a", chance.ToString())
                .Replace("&b", dmg.ToString());
        }
    }
}
