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
	/// 快速谈判
	/// 只能指向体力值百分比低于自身（当前为：&a%）的敌人。
	/// </summary>
    public class S_Morichika_4:Skill_Extended
    {
        public override bool TargetSelectExcept(BattleChar ExceptTarget)
        {
            if (!(ExceptTarget is BattleEnemy enemy))
            {
                return false;
            }
            if (this.BChar == null)
            {
                return true;
            }
            int enemyMax = enemy.GetStat.maxhp;
            int selfMax = this.BChar.GetStat.maxhp;
            if (enemyMax <= 0 || selfMax <= 0)
            {
                return true;
            }
            // 仅允许指向体力值百分比严格低于自身的敌人；返回 true 表示排除不可选
            return (long)enemy.HP * selfMax >= (long)this.BChar.HP * enemyMax;
        }

        public override string DescExtended(string desc)
        {
            int selfPercent = 0;
            if (this.BChar != null && this.BChar.GetStat.maxhp > 0)
            {
                selfPercent = (int)((long)this.BChar.HP * 100 / this.BChar.GetStat.maxhp);
            }
            return base.DescExtended(desc).Replace("&a", selfPercent.ToString());
        }
    }
}