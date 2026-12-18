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
    /// 沉没
    /// </summary>
    public class B_FVAlice_5_0 : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.spd = -1;
        }

        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            // 效果消失（含自然到期与被净化）时触发，排除死亡与战斗结束清理
            if (BattleSystem.instance == null || BattleSystem.instance.BattleEndBool || this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            BattleChar caster = this.Usestate_F ?? this.BChar;
            this.BChar.BuffAdd("B_FVAlice_0", caster, false, 999);
            this.BChar.BuffAdd("B_FVAlice_1", caster, false, 999);
        }
    }
}
