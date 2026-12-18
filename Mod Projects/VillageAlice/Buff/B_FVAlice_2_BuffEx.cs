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
    public class B_FVAlice_2_BuffEx : Buff_Ex
    {
        public void TriggerChaosTick()
        {
            if (base.MainBuff == null || base.MainBuff.BChar == null || base.MainBuff.BChar.IsDead)
            {
                return;
            }

            BattleChar caster = base.MainBuff.Usestate_L ?? base.MainBuff.Usestate_F;
            if (caster == null)
            {
                return;
            }

            int stack = Math.Max(1, base.MainBuff.StackNum);
            int perStackDmg = (int)(caster.GetStat.atk * 0.3f) + 1;
            base.MainBuff.BChar.ChaosDamage(caster, perStackDmg * stack, false);
        }
    }
}
