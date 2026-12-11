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
    /// 破败冰霜之心
    /// 优先攻击未持有“完美冻结”的敌人。
    /// 若目标未持有“完美冻结”，则施加“完美冻结”。
    /// </summary>
    public class S_Boss_Cirno_P2_7 : Skill_Extended, IP_TargetAI
    {
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> alive = BattleSystem.instance.AllyTeam.AliveChars;
            if (alive == null || alive.Count == 0)
            {
                return new List<BattleChar>();
            }

            // 冰封魔印复读时优先尊重其锁定目标（若该目标未冻结）
            if (MyBchar != null && MyBchar.Info.KeyData == "Enemy_Sigil")
            {
                B_Sigil_P sigilBuff = MyBchar.BuffReturn("B_Sigil_P", false) as B_Sigil_P;
                BattleChar locked = sigilBuff != null ? sigilBuff.GetLockedTarget() : null;
                if (locked != null && !locked.IsDead && !locked.BuffFind("B_Boss_Cirno_Freeze", false))
                {
                    return new List<BattleChar> { locked };
                }
            }

            List<BattleChar> unfrozen = alive.Where(bc => !bc.BuffFind("B_Boss_Cirno_Freeze", false)).ToList();
            List<BattleChar> pool = unfrozen.Count > 0 ? unfrozen : alive;
            BattleChar chosen = pool.Random(MyBchar.GetRandomClass().Target);
            return new List<BattleChar> { chosen };
        }

        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            if (hit != null && !hit.IsDead && !hit.BuffFind("B_Boss_Cirno_Freeze", false))
            {
                hit.BuffAdd("B_Boss_Cirno_Freeze", this.BChar, false, 0, false, -1, false);
            }
        }
    }
}
