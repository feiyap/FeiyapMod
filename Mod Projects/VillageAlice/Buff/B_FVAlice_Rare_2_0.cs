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
    /// 梦境弄臣
    /// 梦境回合结束时，若该单位被击杀，则再额外进行一次梦境回合，随机选取一名目标成为「梦境弄臣」的目标。
    /// </summary>
    public class B_FVAlice_Rare_2_0 : Buff, IP_Dead
    {
        // 释放当回合内不可被选中；进入梦境回合后解除
        public bool UntargetableThisTurn = true;

        public override void Init()
        {
            base.Init();
            // 若是在梦境回合内通过连动重新赋予的目标，则直接可选中
            this.UntargetableThisTurn = !MyTurn_Plugin.IsDreamTurn;
        }

        public void Dead()
        {
            // 仅在梦境回合内击杀被标记目标时才连动续接下一个梦境回合
            if (!MyTurn_Plugin.IsDreamTurn || BattleSystem.instance == null || BattleSystem.instance.BattleEndBool)
            {
                return;
            }
            if (this.Usestate_F == null || this.Usestate_F.IsDead)
            {
                return;
            }

            List<BattleEnemy> candidates = BattleSystem.instance.EnemyList
                .Where(e => e != null && e != this.BChar && !e.IsDead)
                .ToList();

            if (candidates.Count > 0)
            {
                this.Usestate_F.BuffAdd("B_FVAlice_Rare_2", this.Usestate_F);
                BattleEnemy nextTarget = candidates.Random(this.Usestate_F.GetRandomClass().Main);
                Buff added = nextTarget.BuffAdd("B_FVAlice_Rare_2_0", this.Usestate_F);
                B_FVAlice_Rare_2_0 nextMark = added as B_FVAlice_Rare_2_0;
                if (nextMark != null)
                {
                    nextMark.UntargetableThisTurn = false;
                }
            }
        }
    }
}
