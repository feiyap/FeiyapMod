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
    /// 德洛丽丝摇篮曲
    /// 进入或离开[梦境]时，法力值消耗减少1。
    /// 【童话】：触发一次目标拥有的“噩梦”和“美梦”效果，不减少层数。
    /// </summary>
    public class S_FVAlice_6 : Skill_Extended, IP_ChangeReality
    {
        public override void HandInit()
        {
            base.HandInit();
            // 每次进手/重新抽到时重置费用变化（打出或离手后重置）
            this.APChange = 0;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill != null && this.MySkill.ExtendedFind_DataName("SkillExtended_Fairytale") != null
                && Targets != null && Targets.Count > 0 && Targets[0] != null && this.BChar != null)
            {
                if (Targets[0].BuffFind("B_FVAlice_0", false))
                {
                    // 与噩梦(B_FVAlice_0)统一为 125% 攻击力混乱伤害
                    Targets[0].ChaosDamage(this.BChar, (int)(this.BChar.GetStat.atk * 1.25f), false);
                }
                if (Targets[0].BuffFind("B_FVAlice_1", false))
                {
                    Targets[0].ChaosDamage(this.BChar, (int)(this.BChar.GetStat.atk * 0.5f + 1), false);
                }
            }
        }

        public void ChangeReality(bool istrue)
        {
            this.APChange -= 1;
        }
    }
}
