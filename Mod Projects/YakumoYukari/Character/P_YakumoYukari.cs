using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫被动：操纵境界程度的能力
    /// - 维护表界 / 里界（冻结）与越界（获得通用 Buff「境界」）
    /// - 承载 A/B/C 三大天赋树在开战、回合初、出牌、伤害、承伤与营地篝火时的全部回调。
    /// </summary>
    public class P_YakumoYukari : Passive_Char,
        IP_BattleStart_Ones,
        IP_PlayerTurn,
        IP_CampFire,
        IP_SkillUseHand_Team,
        IP_DamageChange,
        IP_DamageTakeChange,
        IP_Hit,
        IP_BattleEnd
    {
        private static bool _sharingDamageGuard;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            ApplyStaticTalentStats();
        }

        private void ApplyStaticTalentStats()
        {
            this.PlusStat.atk = 0;
            this.PlusStat.cri = 0f;
            this.PlusStat.PlusCriDmg = 0f;
            this.PlusStat.def = 0f;
            this.PlusStat.HEALTaken = 0f;
            this.PlusPerStat.MaxHP = 0;

            if (YukariTalentTree.Has("B1"))
            {
                this.PlusStat.atk += 2;
                this.PlusStat.cri += 8f;
            }
            if (YukariTalentTree.Has("B7"))
            {
                this.PlusStat.PlusCriDmg += 30f;
            }
            if (YukariTalentTree.Has("C1"))
            {
                this.PlusPerStat.MaxHP += 20;
                this.PlusStat.def += 12f;
                this.PlusStat.HEALTaken += 15f;
            }
        }

        public void BattleStart(BattleSystem Ins)
        {
            BoundaryManager.ResetBattle();
            ApplyStaticTalentStats();

            if (this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            // C1 开战后同步补满提升后的最大体力
            if (YukariTalentTree.Has("C1"))
            {
                int bonusHp = Mathf.RoundToInt(this.BChar.GetStat.maxhp * 0.2f);
                this.BChar.HP = Math.Min(this.BChar.GetStat.maxhp, this.BChar.HP + bonusHp);
            }

            // 挂载常驻被动状态图标
            this.BChar.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_P, this.BChar, false, 0, false, -1, false);

            // 根节点初始 1 层「境界」，A1 额外 +1 层与队伍 +1 等待次数
            int initBoundary = YukariTalentTree.Has("A1") ? 2 : 1;
            BoundaryManager.AddBoundaryStack(this.BChar, initBoundary);
            if (YukariTalentTree.Has("A1") && BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
            {
                BattleSystem.instance.AllyTeam.WaitCount += 1;
            }
        }

        public void Turn()
        {
            BoundaryManager.ResetTurn();
            ApplyStaticTalentStats();

            if (this.BChar == null || this.BChar.IsDead || BattleSystem.instance == null)
            {
                return;
            }

            // 刷新八云紫固定能力可用状态（本回合最多使用 2 次，B2 为 3 次）
            BattleAlly allySelf = this.BChar as BattleAlly;
            if (allySelf != null && allySelf.MyBasicSkill != null)
            {
                allySelf.MyBasicSkill.InActive = false;
                allySelf.MyBasicSkill.ThisSkillUse = false;
            }

            List<CastingSkill> innerSkills = BoundaryManager.GetAllAllyCastSkills()
                .Where(BoundaryManager.IsInInner)
                .ToList();

            // A8：回合开始时，处于【里界】中倒计时最长的 1 个我方非稀有技能自动向外投影释放 1 次（50% 威力，不离开里界）
            if (YukariTalentTree.Has("A8") && innerSkills.Count > 0)
            {
                CastingSkill longestNonRare = innerSkills
                    .Where(c => c.skill != null && c.skill.MySkill != null && !c.skill.MySkill.Rare)
                    .OrderByDescending(c => c.CastSpeed)
                    .FirstOrDefault();
                if (longestNonRare != null)
                {
                    Skill proj = longestNonRare.skill.CloneSkill(true, null, null, false);
                    proj.Counting = -99;
                    proj.FreeUse = true;
                    proj.PlusHit = true;
                    if (proj.MySkill != null && proj.MySkill.Effect_Target != null)
                    {
                        proj.MySkill.Effect_Target.DMG_Per = Mathf.Max(1, Mathf.RoundToInt(proj.MySkill.Effect_Target.DMG_Per * 0.5f));
                        proj.MySkill.Effect_Target.HEAL_Per = Mathf.RoundToInt(proj.MySkill.Effect_Target.HEAL_Per * 0.5f);
                    }
                    BattleSystem.DelayInput(BattleSystem.instance.ForceAction(proj, longestNonRare.Target, false, false, false, longestNonRare.SkillTarget));
                }
            }

            // C7：回合开始时，倒计时栏中每有 1 个【里界】我方技能，对全体敌人施加 1 种缺失减益（弱化/痛苦/干扰）
            if (YukariTalentTree.Has("C7") && innerSkills.Count > 0 && BattleSystem.instance.EnemyList != null)
            {
                int count = Math.Min(3, innerSkills.Count);
                for (int i = 0; i < count; i++)
                {
                    foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList.ToList())
                    {
                        if (enemy != null && !enemy.IsDead)
                        {
                            BoundaryManager.ApplyMissingDebuffTriad(enemy, this.BChar, false);
                        }
                    }
                }
            }

            // C8：回合开始时，若存在【里界】我方技能，赋予全队保护体力极限与高额护盾
            if (YukariTalentTree.Has("C8") && innerSkills.Count > 0 && BattleSystem.instance.AllyList != null)
            {
                int shield = Mathf.Max(4, Mathf.RoundToInt((this.BChar.GetStat.reg + this.BChar.GetStat.atk) * 0.45f));
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        BoundaryManager.AddBarrier(ally, this.BChar, shield);
                        ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_LifeDeath_Mark, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }

        public void Camp()
        {
            YukariTalentTree.GrantCampfire();
        }

        public void SKillUseHand_Team(Skill skill)
        {
            if (skill == null || BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            // A3：每回合首次触发【越界】后，本回合我方打出的下 1 张「迅速」技能恢复 1 点法力值
            if (BoundaryManager.TurnA3Ready && !BoundaryManager.TurnA3Consumed && skill.NotCount)
            {
                BoundaryManager.TurnA3Ready = false;
                BoundaryManager.TurnA3Consumed = true;
                BattleSystem.instance.AllyTeam.AP += 1;
            }
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD == null || this.BChar == null || this.BChar.IsDead)
            {
                return Damage;
            }
            bool isAllyCountingSkill = SkillD.Master != null && SkillD.Master.Info != null && SkillD.Master.Info.Ally
                && (SkillD.IsNowCasting || SkillD.MySkill != null && SkillD.MySkill.Counting > 0);
            int finalDmg = Damage;

            // 通用 Buff「境界」：每层提升我方倒计时技能伤害 +5%
            int bStacks = BoundaryManager.GetBoundaryStacks(this.BChar);
            if (isAllyCountingSkill && bStacks > 0)
            {
                finalDmg = Mathf.RoundToInt(finalDmg * (1f + bStacks * 0.05f));
            }

            // A2：里界每驻留 1 回合，释放伤害 +15%（最多 3 层）
            int stayPct = BoundaryManager.GetInnerStayBonusPercent(SkillD);
            if (stayPct > 0)
            {
                finalDmg = Mathf.RoundToInt(finalDmg * (1f + stayPct * 0.01f));
            }

            // B8：八云紫自己的攻击从里界拿出时额外 +境界层数*8%，且持有 >=10 层境界时所有攻击与弹幕必暴
            if (SkillD.Master == this.BChar)
            {
                if (BoundaryManager.HasB8Boost(SkillD) && bStacks > 0)
                {
                    finalDmg = Mathf.RoundToInt(finalDmg * (1f + bStacks * 0.08f));
                    if (!View)
                    {
                        BoundaryManager.ConsumeB8Boost(SkillD);
                    }
                }
                if (YukariTalentTree.Has("B8") && bStacks >= 10)
                {
                    Cri = true;
                }
                // B3：八云紫倒计时攻击结算时无视目标 25% 防御（通过补偿减防比例近似等效）
                if (YukariTalentTree.Has("B3") && isAllyCountingSkill && Target != null && Target.GetStat.def > 0f)
                {
                    float ignoreBonus = Mathf.Min(0.4f, Target.GetStat.def * 0.25f * 0.01f);
                    finalDmg = Mathf.RoundToInt(finalDmg * (1f + ignoreBonus));
                }
            }

            return finalDmg;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF, bool NOEFFECT, bool Preview)
        {
            if (Hit == null || !Hit.Info.Ally || Dmg <= 0 || this.BChar == null || this.BChar.IsDead)
            {
                return Dmg;
            }
            int result = Dmg;

            // C8：每名友军每持有 1 种正面增益，受伤 -3%（上限 30%）
            if (YukariTalentTree.Has("C8") && Hit.Buffs != null)
            {
                int posCount = Hit.Buffs.Count(b => b != null && b.BuffData != null && !b.BuffData.Debuff && !b.BuffData.Hide);
                int redPct = Math.Min(30, posCount * 3);
                if (redPct > 0)
                {
                    result = Mathf.Max(1, Mathf.RoundToInt(result * (1f - redPct * 0.01f)));
                }
            }

            // C6：其他友军受击时，非濒死的八云紫替其分担 35% 伤害，并将分担量的 50% 转化为全体保护罩
            if (!Preview && !_sharingDamageGuard && YukariTalentTree.Has("C6")
                && Hit != this.BChar && !NODEF && this.BChar.HP > 1 && result >= 2)
            {
                int shared = Mathf.Max(1, Mathf.RoundToInt(result * 0.35f));
                result = Math.Max(1, result - shared);
                _sharingDamageGuard = true;
                try
                {
                    this.BChar.Damage(User ?? this.BChar, shared, false, true, true, 0, false, false, false);
                    int shield = Mathf.Max(1, Mathf.RoundToInt(shared * 0.5f));
                    if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
                    {
                        foreach (BattleChar ally in BattleSystem.instance.AllyList)
                        {
                            if (ally != null && !ally.IsDead)
                            {
                                BoundaryManager.AddBarrier(ally, this.BChar, shield);
                            }
                        }
                    }
                }
                finally
                {
                    _sharingDamageGuard = false;
                }
            }

            return result;
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (this.BChar == null || this.BChar.IsDead || SP == null || SP.UseStatus == null || SP.UseStatus.Info.Ally)
            {
                return;
            }
            // C8：八云紫持盾受击时，使攻击者下次伤害 -25% 并使八云紫获得 1 层「境界」
            if (YukariTalentTree.Has("C8") && this.BChar.BarrierHP > 0)
            {
                SP.UseStatus.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_C8_Down, this.BChar, false, 0, false, -1, false);
                BoundaryManager.AddBoundaryStack(this.BChar, 1);
            }
        }

        public void BattleEnd()
        {
            BoundaryManager.ResetBattle();
        }
    }
}
