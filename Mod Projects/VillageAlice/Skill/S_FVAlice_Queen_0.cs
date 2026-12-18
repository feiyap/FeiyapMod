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
    public class S_FVAlice_Queen_0 : Skill_Extended, IP_SkillUse_Target
    {
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || hit.IsDead || this.BChar == null)
            {
                return;
            }

            // 按红王后自身攻击力计算混乱伤害，并禁止本次追击再次触发红王后追击
            bool prev = BattleCharExtensions.SuppressQueenFollowup;
            BattleCharExtensions.SuppressQueenFollowup = true;
            try
            {
                hit.ChaosDamage(this.BChar, (int)(this.BChar.GetStat.atk * 2.0f), false);
            }
            finally
            {
                BattleCharExtensions.SuppressQueenFollowup = prev;
            }
        }
    }
}
