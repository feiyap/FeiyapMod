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
    /// 掉进兔子洞
    /// </summary>
    public class B_FVAlice_7 : Buff
    {
        // 记录当前指向该目标的「掉进兔子洞」吟唱数量，避免多张同时吟唱时互相提前清除
        public int CastCount = 1;

        public override void TurnUpdate()
        {
            base.TurnUpdate();

            if (BattleSystem.instance != null && this.Usestate_F != null && !this.Usestate_F.IsDead)
            {
                Skill tmpSkill = Skill.TempSkill("S_FVAlice_7", this.Usestate_F, this.Usestate_F.MyTeam);
                BattleSystem.instance.AllyTeam.Add(tmpSkill, true);
            }
            this.SelfDestroy();
        }
    }
}
