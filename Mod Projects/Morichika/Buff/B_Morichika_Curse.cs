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
    /// 友军安全版诅咒增益基类（用于“再利用 - 诅咒解除卷轴”）
    /// </summary>
    public abstract class B_Morichika_CurseBase : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP += 60;
            this.PlusStat.RES_CC += 15f;
            this.PlusStat.RES_DEBUFF += 15f;
            this.PlusStat.RES_DOT += 15f;
        }
    }

    /// <summary>
    /// 诅咒：凶残的
    /// </summary>
    public class B_Morichika_Curse_0 : B_Morichika_CurseBase
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage += 25;
            this.PlusStat.cri += 15f;
        }
    }

    /// <summary>
    /// 诅咒：巨大的
    /// </summary>
    public class B_Morichika_Curse_1 : B_Morichika_CurseBase
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP += 60;
            this.PlusStat.HEALTaken += 20f;
        }
    }

    /// <summary>
    /// 诅咒：坚固的
    /// </summary>
    public class B_Morichika_Curse_2 : B_Morichika_CurseBase, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def += 20f;
        }

        public void Turn()
        {
            if (this.BChar != null && !this.BChar.IsDead)
            {
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, this.BChar);
            }
        }
    }

    /// <summary>
    /// 诅咒：恐怖的
    /// </summary>
    public class B_Morichika_Curse_3 : B_Morichika_CurseBase, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.PlusCriDmg += 30f;
        }

        public void Turn()
        {
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.AllyTeam.AP++;
            }
        }
    }

    /// <summary>
    /// 诅咒：刽子手
    /// </summary>
    public class B_Morichika_Curse_4 : B_Morichika_CurseBase, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage += 20;
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (Target != null && Target.GetStat.maxhp > 0 && Target.HP * 100 < Target.GetStat.maxhp * 25)
            {
                return (int)(Damage * 1.3f);
            }
            return Damage;
        }
    }

    /// <summary>
    /// 诅咒：无法停止的
    /// </summary>
    public class B_Morichika_Curse_5 : B_Morichika_CurseBase, IP_PlayerTurn
    {
        public void Turn()
        {
            if (this.BChar != null && !this.BChar.IsDead)
            {
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Blockdebuff, this.BChar);
            }
        }
    }
}
