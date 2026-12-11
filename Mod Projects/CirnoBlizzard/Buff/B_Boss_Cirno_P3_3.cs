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

namespace CirnoBlizzard
{
    /// <summary>
    /// 疯狂之冬
    /// 受到伤害量+1000%，受到伤害后解除。
    /// </summary>
    public class B_Boss_Cirno_P3_3 : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.DMGTaken = 1000f;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Target == this.BChar && Dmg > 0)
            {
                this.SelfDestroy();
            }
        }
    }
}
