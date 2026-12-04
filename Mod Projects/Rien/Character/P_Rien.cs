using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Rien
{
    /// <summary>
    /// 由终端所传达的指令：回合开始标记，回合结束结算加护或业，攻击技能获得代行。
    /// </summary>
    public class P_Rien : Passive_Char, IP_BattleStart_Ones, IP_PlayerTurn, IP_TurnEnd, IP_SkillUse_User
    {
        public bool PendingFill;
        public bool MarkedThisTurn;
        public bool UsedMarked;
        public bool HitMarked;

        // 存档用 XmlSerializer，只反射公开字段。Skill 和 BattleChar 会牵出没有无参构造的 GDESkillExtendedData。
        private Skill markedSkill;
        private BattleChar markedEnemy;
        public readonly List<string> UsedKeys = new List<string>();
        public readonly List<string> HermesKeys = new List<string>();

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStart(BattleSystem Ins)
        {
            this.PendingFill = false;
            this.MarkedThisTurn = false;
            this.UsedMarked = false;
            this.HitMarked = false;
            this.markedSkill = null;
            this.markedEnemy = null;
            this.UsedKeys.Clear();
            this.HermesKeys.Clear();
            RienUtil.SyncHermesCap(this.BChar);
            BattleAlly ally = this.BChar as BattleAlly;
            if (ally != null && ally.MyBasicSkill != null && ally.MyBasicSkill.buttonData != null)
            {
                ally.MyBasicSkill.buttonData.BasicOption = true;
            }
        }

        public void Turn()
        {
            this.UsedMarked = false;
            this.HitMarked = false;
            this.MarkedThisTurn = false;
            this.markedSkill = null;
            this.markedEnemy = null;
            this.PendingFill = false;
            if (RienUtil.OwnAttacks(this.BChar).Count > 0)
            {
                this.TryMark();
                return;
            }
            this.BeginFill();
        }

        public void TurnEnd()
        {
            if (!this.PendingFill)
            {
                if (this.UsedMarked)
                {
                    int before = RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Grace);
                    RienUtil.AddGrace(this.BChar, this.HitMarked ? 3 : 1);
                    int after = RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Grace);
                    RienAudio.PlayGrace(before, after);
                }
                else if (this.MarkedThisTurn && RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Grace) < 9)
                {
                    RienUtil.AddFortuna(this.BChar, 1);
                }
            }
            RienUtil.ClearTargets();
            RienUtil.ClearMarks(this.BChar);
            this.PendingFill = false;
            this.UsedMarked = false;
            this.HitMarked = false;
            this.MarkedThisTurn = false;
            this.markedSkill = null;
            this.markedEnemy = null;
        }

        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (!RienUtil.IsOwn(SkillD, this.BChar) || SkillD.MySkill == null)
            {
                return;
            }
            string key = SkillD.MySkill.KeyID;
            if (RienUtil.IsCommon(key) && !this.UsedKeys.Contains(key))
            {
                this.UsedKeys.Add(key);
            }
            RienUtil.GrantHermes(this.BChar, SkillD, this.HermesKeys);
            if (this.MarkedThisTurn && SkillD == this.markedSkill)
            {
                this.UsedMarked = true;
                if (Targets != null && this.markedEnemy != null && Targets.Contains(this.markedEnemy))
                {
                    this.HitMarked = true;
                }
            }
        }

        public void BeginFill()
        {
            if (this.BChar == null || this.BChar.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            int cost = RienUtil.FixedSkillCost(this.BChar);
            if (this.BChar.MyTeam.AP < cost)
            {
                return;
            }
            this.BChar.MyTeam.AP -= cost;
            this.PendingFill = true;
            Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_Rien_0, this.BChar, this.BChar.MyTeam);
            if (skill == null)
            {
                this.PendingFill = false;
                this.BChar.MyTeam.AP += cost;
                return;
            }
            skill.FreeUse = true;
            skill.NotCount = true;
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, this.BChar, false, false, true, null));
        }

        public void TryMark()
        {
            this.ApplyPrescript(null, true);
        }

        /// <summary>
        /// 等选择界面把新牌放进手牌后再标记。回调当时扫手牌会扫空。
        /// </summary>
        public IEnumerator MarkAfterFill(Skill created)
        {
            yield return null;
            if (!this.PendingFill)
            {
                yield break;
            }
            this.PendingFill = false;
            Skill skill = RienUtil.HandCopy(this.BChar, created);
            this.ApplyPrescript(skill, false);
        }

        private void ApplyPrescript(Skill preferred, bool randomAttack)
        {
            this.MarkedThisTurn = false;
            this.markedSkill = null;
            this.markedEnemy = null;
            RienUtil.ClearMarks(this.BChar);
            BattleEnemy picked = this.PickEnemy();
            if (picked == null)
            {
                return;
            }
            Skill skill = preferred;
            if (randomAttack || !RienUtil.CanPrescript(skill, this.BChar))
            {
                List<Skill> attacks = RienUtil.OwnAttacks(this.BChar);
                skill = attacks.Count > 0 ? attacks[Random.Range(0, attacks.Count)] : skill;
            }
            if (!RienUtil.CanPrescript(skill, this.BChar))
            {
                return;
            }
            picked.BuffAdd(ModItemKeys.Buff_B_Rien_Target, this.BChar, false, 0, false, -1, false);
            RienUtil.MarkSkill(skill);
            this.markedEnemy = picked;
            this.markedSkill = skill;
            this.MarkedThisTurn = true;
        }

        private BattleEnemy PickEnemy()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return null;
            }
            List<BattleEnemy> enemies = new List<BattleEnemy>();
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy != null && !enemy.IsDead)
                {
                    enemies.Add(enemy);
                }
            }
            if (enemies.Count == 0)
            {
                return null;
            }
            return enemies[Random.Range(0, enemies.Count)];
        }
    }
}
