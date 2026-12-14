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

namespace Morichika
{
    /// <summary>
    /// 协同：攻击技能
    /// 自身每持有 1 个增益，额外造成10%伤害（最多40%）。
    /// </summary>
    public class SE_Morichika_C_1 : Skill_Extended
    {
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill != null && MainSkill.IsDamage;
        }

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.UpdateDamageBonus();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.UpdateDamageBonus();
        }

        private void UpdateDamageBonus()
        {
            if (this.BChar == null || this.BChar.Buffs == null)
            {
                this.PlusSkillPerFinal.Damage = 0;
                return;
            }

            int buffCount = 0;
            foreach (Buff b in this.BChar.Buffs)
            {
                if (b != null && b.BuffData != null && !b.BuffData.Hide && !b.BuffData.Debuff)
                {
                    buffCount++;
                }
            }

            this.PlusSkillPerFinal.Damage = Math.Min(buffCount, 4) * 10;
        }
    }
}
