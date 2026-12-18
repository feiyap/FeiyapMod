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
    /// 管家兔
    /// </summary>
    public class B_FVAlice_Rabbit_P : Buff, IP_Dead
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void Dead()
        {
            if (BattleSystem.instance == null)
            {
                return;
            }
            BattleChar caster = this.Usestate_F ?? this.BChar;
            foreach (BattleChar bc in BattleSystem.instance.EnemyList)
            {
                if (bc != null && bc != this.BChar && !bc.IsDead)
                {
                    bc.BuffAdd("B_ProgramMaster_1_Select_T", caster, false, 0, false, 1);
                }
            }
            foreach (BattleChar bc in BattleSystem.instance.AllyList)
            {
                if (bc != null && !bc.IsDead && bc != this.Usestate_F)
                {
                    bc.BuffAdd("B_ProgramMaster_1_Select_T", caster, false, 0, false, 1);
                }
            }
        }

        public override string DescExtended()
        {
            string userName = this.Usestate_F != null && this.Usestate_F.Info != null ? this.Usestate_F.Info.Name : "";
            return base.DescExtended().Replace("&user", userName);
        }
    }
}
