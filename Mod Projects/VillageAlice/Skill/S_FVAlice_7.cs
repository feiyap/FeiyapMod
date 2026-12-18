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
    /// 这个技能释放后，到目标行动时将一张“掉进兔子洞”加入手牌中。
    /// 释放后的此技能倒计时减少时，给予目标(<sprite=2>85%)1层美梦。
    /// </summary>
    public class S_FVAlice_7 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit
    {
        private bool _isCasting;
        private int _lastActionNum;
        private CastingSkill _castingSkill;

        public override void HandInit()
        {
            base.HandInit();
            this._isCasting = false;
            this._lastActionNum = 0;
            this._castingSkill = null;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (BattleSystem.instance != null && this._isCasting && this._castingSkill != null)
            {
                if (BattleSystem.instance.AllyTeam.TurnActionNum > this._lastActionNum)
                {
                    this._lastActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;

                    BattleChar bc = this._castingSkill.Target;
                    if (bc != null && !bc.IsDead)
                    {
                        bc.BuffAdd("B_FVAlice_1", this.BChar, false, -25);
                    }
                }
            }
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance == null || ThisSkill == null)
            {
                return;
            }
            this._isCasting = true;
            this._lastActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;
            this._castingSkill = ThisSkill;

            BattleChar bc = ThisSkill.Target;
            if (bc != null && !bc.IsDead)
            {
                B_FVAlice_7 existing = bc.BuffReturn("B_FVAlice_7", false) as B_FVAlice_7;
                if (existing != null)
                {
                    existing.CastCount++;
                }
                else
                {
                    Buff added = bc.BuffAdd("B_FVAlice_7", this.BChar);
                    B_FVAlice_7 addedBuff = added as B_FVAlice_7;
                    if (addedBuff != null)
                    {
                        addedBuff.CastCount = 1;
                    }
                }
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            BattleChar bc = ThisSkill != null ? ThisSkill.Target : (this._castingSkill != null ? this._castingSkill.Target : null);
            if (bc != null)
            {
                B_FVAlice_7 buff = bc.BuffReturn("B_FVAlice_7", false) as B_FVAlice_7;
                if (buff != null)
                {
                    buff.CastCount--;
                    if (buff.CastCount <= 0)
                    {
                        buff.SelfDestroy();
                    }
                }
            }

            this._isCasting = false;
            this._castingSkill = null;
        }
    }
}
